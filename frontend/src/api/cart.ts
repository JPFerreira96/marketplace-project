import api from './client';
import { CheckoutItemPayload } from '../types';

type CheckoutResponse = {
  orderId: number;
  total: number;
};

export async function checkoutCart(items: CheckoutItemPayload[]): Promise<CheckoutResponse> {
  const { data } = await api.post<CheckoutResponse>('/cart/checkout', { items });
  return data;
}
