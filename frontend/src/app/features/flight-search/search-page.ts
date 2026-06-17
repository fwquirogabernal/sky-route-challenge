import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { Router } from '@angular/router';
import { SearchStore } from '../../core/application/search.store';
import { SelectionStore } from '../../core/application/selection.store';
import { CompareStore, MAX_COMPARE } from '../../core/application/compare.store';
import { FlightOffer, SearchCriteria } from '../../core/domain/models/flight.models';
import { SortOption } from '../../core/domain/flight-sorting';
import { SearchForm } from './search-form';
import { FlightResults } from './flight-results';
import { CompareBar } from './compare-bar';
import { ComparePanel } from './compare-panel';

@Component({
  selector: 'sky-search-page',
  imports: [SearchForm, FlightResults, CompareBar, ComparePanel],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <section class="hero">
      <p class="hero__eyebrow eyebrow">SkyRoute · flight search</p>
      <h1>Where to next?</h1>
      <p class="hero__sub">Compare fares across airlines in one search.</p>
    </section>

    <sky-search-form
      [airports]="store.airports()"
      [loading]="store.status() === 'loading'"
      (search)="onSearch($event)"
    />

    @switch (store.status()) {
      @case ('loading') {
        <div class="skeletons" aria-hidden="true">
          @for (n of [0, 1, 2, 3]; track n) {
            <div class="sk-card">
              <div class="skeleton sk-avatar"></div>
              <div class="sk-lines">
                <div class="skeleton sk-line"></div>
                <div class="skeleton sk-line sk-line--short"></div>
              </div>
              <div class="skeleton sk-price"></div>
            </div>
          }
        </div>
        <p class="visually-hidden" role="status" aria-live="polite">Searching for flights…</p>
      }
      @case ('error') {
        <div class="state state--error" role="alert">
          <span class="state__icon" aria-hidden="true">⚠</span>
          <p>{{ store.error() }}</p>
          <button class="btn btn-ghost" type="button" (click)="retry()">Try again</button>
        </div>
      }
      @case ('success') {
        @if (store.isEmpty()) {
          <div class="state" role="status">
            <span class="state__icon" aria-hidden="true">🧭</span>
            <p class="state__title">No flights on this route</p>
            <p class="state__hint">Try a different date or a nearby airport.</p>
          </div>
        } @else {
          <p class="compare-hint">Tick <strong>Compare</strong> on up to {{ maxCompare }} flights to see them side by side.</p>
          <sky-flight-results
            [offers]="store.sortedOffers()"
            [sort]="store.sort()"
            [comparedIds]="compare.ids()"
            [compareFull]="compare.isFull()"
            (sortChange)="onSort($event)"
            (select)="onSelect($event)"
            (compareToggle)="compare.toggle($event)"
          />
        }
      }
    }

    @if (compare.count() > 0 && !showCompare()) {
      <sky-compare-bar
        [count]="compare.count()"
        [canCompare]="compare.canCompare()"
        (compare)="showCompare.set(true)"
        (clear)="compare.clear()"
      />
    }

    @if (showCompare() && compare.count() > 0) {
      <sky-compare-panel
        [offers]="compare.offers()"
        (close)="showCompare.set(false)"
        (remove)="onRemoveCompare($event)"
        (select)="onPanelSelect($event)"
      />
    }
  `,
  styleUrl: './search-page.scss',
})
export class SearchPage implements OnInit {
  protected readonly store = inject(SearchStore);
  protected readonly compare = inject(CompareStore);
  private readonly selection = inject(SelectionStore);
  private readonly router = inject(Router);

  protected readonly showCompare = signal(false);
  protected readonly maxCompare = MAX_COMPARE;

  ngOnInit(): void {
    this.store.loadAirports();
  }

  protected onSearch(criteria: SearchCriteria): void {
    this.compare.clear();
    this.showCompare.set(false);
    this.store.search(criteria);
  }

  protected retry(): void {
    const criteria = this.store.criteria();
    if (criteria) this.store.search(criteria);
  }

  protected onSort(option: SortOption): void {
    this.store.setSort(option);
  }

  protected onRemoveCompare(id: string): void {
    this.compare.remove(id);
    if (this.compare.count() === 0) this.showCompare.set(false);
  }

  protected onPanelSelect(flight: FlightOffer): void {
    this.showCompare.set(false);
    this.onSelect(flight);
  }

  protected onSelect(flight: FlightOffer): void {
    this.selection.select({
      flight,
      isInternational: this.store.isInternational(),
      requiredDocument: this.store.requiredDocument(),
    });
    this.router.navigate(['/booking']);
  }
}
