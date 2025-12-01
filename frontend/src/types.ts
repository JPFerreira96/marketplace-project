export type Product = {
  id: number;
  name: string;
  price: number;
  stock: number;
};

export type ProductInput = Omit<Product, 'id'>;

export type CartItem = {
  id: number;
  name: string;
  price: number;
  quantity: number;
};

export type CheckoutItemPayload = {
  productId: number;
  quantity: number;
};
