import { calculateTotals } from './cart';

describe('calculateTotals', () => {
  it('sums quantity and total correctly', () => {
    const cart = [
      { id: 1, name: 'Mouse', price: 10, quantity: 2 },
      { id: 2, name: 'Keyboard', price: 5.5, quantity: 3 }
    ];

    const result = calculateTotals(cart);

    expect(result.count).toBe(5);
    expect(result.total).toBeCloseTo(36.5);
  });

  it('handles empty cart', () => {
    const result = calculateTotals([]);

    expect(result.count).toBe(0);
    expect(result.total).toBe(0);
  });
});
