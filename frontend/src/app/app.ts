import { Component } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';

@Component({
  selector: 'sky-root',
  imports: [RouterOutlet, RouterLink],
  template: `
    <a class="skip-link" href="#main">Skip to content</a>
    <header class="app-header">
      <div class="app-header__inner">
        <a routerLink="/" class="brand" aria-label="SkyRoute home">
          <span class="brand__mark" aria-hidden="true">✈</span>
          <span class="brand__name">SkyRoute</span>
        </a>
        <span class="brand__tag">Compare &amp; book flights</span>
      </div>
    </header>
    <main id="main" class="app-main">
      <router-outlet />
    </main>
  `,
  styleUrl: './app.scss',
})
export class App {}
