import { render, screen } from '@testing-library/react';
import App from './App';

test('renders KiTravels branding somewhere on the page', () => {
  render(<App />);
  const occurrences = screen.getAllByText(/KiTravels/i);
  expect(occurrences.length).toBeGreaterThan(0);
});
