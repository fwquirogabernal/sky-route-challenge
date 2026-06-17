import { DurationPipe } from './duration.pipe';

describe('DurationPipe', () => {
  const pipe = new DurationPipe();

  it('formats hours and minutes', () => {
    expect(pipe.transform(432)).toBe('7h 12m');
  });

  it('formats sub-hour durations as minutes only', () => {
    expect(pipe.transform(45)).toBe('45m');
  });

  it('handles null/negative as a dash', () => {
    expect(pipe.transform(null)).toBe('—');
    expect(pipe.transform(-5)).toBe('—');
  });
});
