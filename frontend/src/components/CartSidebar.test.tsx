import { render, screen } from '@testing-library/react';
import CartSidebar from './CartSidebar';

describe('CartSidebar', () => {
  it('displays item count and total', () => {
    render(
      <CartSidebar
        items={[
          { id: 1, name: 'Mouse', price: 10, quantity: 2 },
          { id: 2, name: 'Keyboard', price: 5, quantity: 1 }
        ]}
        onCheckout={() => {}}
        onClear={() => {}}
      />
    );

    expect(screen.getByText('3 items')).toBeInTheDocument();
    expect(screen.getByText(/R\$ 25\.00/)).toBeInTheDocument();
  });

  it('disables checkout when cart is empty', () => {
    render(<CartSidebar items={[]} onCheckout={() => {}} onClear={() => {}} />);
    expect(screen.getByText('Finalizar')).toBeDisabled();
  });
});
