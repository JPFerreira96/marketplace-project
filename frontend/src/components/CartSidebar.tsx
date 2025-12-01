import { calculateTotals } from '../utils/cart';
import { CartItem } from '../types';

type Props = {
  items: CartItem[];
  onCheckout: () => void;
  onClear: () => void;
  checkoutLoading?: boolean;
};

export default function CartSidebar({ items, onCheckout, onClear, checkoutLoading }: Props) {
  const { count, total } = calculateTotals(items);

  return (
    <aside className="cart">
      <div className="cart-header">
        <div>
          <p className="muted">Carrinho</p>
          <h3>
            {count} item{count === 1 ? '' : 's'}
          </h3>
        </div>
        <button className="ghost" onClick={onClear} disabled={!items.length}>
          Limpar
        </button>
      </div>
      <div className="cart-body">
        {items.length === 0 && <p className="muted">Adicione produtos para iniciar.</p>}
        {items.map((item) => (
          <div key={item.id} className="cart-row">
            <div>
              <p className="bold">{item.name}</p>
              <p className="muted">
                {item.quantity} x R$ {item.price.toFixed(2)}
              </p>
            </div>
            <span className="bold">R$ {(item.quantity * item.price).toFixed(2)}</span>
          </div>
        ))}
      </div>
      <div className="cart-footer">
        <div className="total-line">
          <span>Total</span>
          <strong>R$ {total.toFixed(2)}</strong>
        </div>
        <button className="primary" onClick={onCheckout} disabled={!items.length || checkoutLoading}>
          {checkoutLoading ? 'Processando...' : 'Finalizar'}
        </button>
      </div>
    </aside>
  );
}
