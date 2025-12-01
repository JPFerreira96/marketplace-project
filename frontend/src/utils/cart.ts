import { CartItem } from '../types';

type Totals = { total: number; count: number };

export function calculateTotals(cartItems: CartItem[]): Totals {
  return cartItems.reduce<Totals>(
    (acc, item) => {
      acc.total += item.price * item.quantity;
      acc.count += item.quantity;
      return acc;
    },
    { total: 0, count: 0 }
  );
}
