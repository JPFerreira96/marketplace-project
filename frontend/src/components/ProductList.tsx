import { Product } from '../types';

type Props = {
  products: Product[];
  onAddToCart: (product: Product) => void;
  onEdit: (product: Product) => void;
  onDelete: (product: Product) => void;
};

export default function ProductList({ products, onAddToCart, onEdit, onDelete }: Props) {
  if (!products.length) {
    return (
      <div className="card empty">
        <p>Nenhum produto cadastrado.</p>
      </div>
    );
  }

  return (
    <div className="card">
      <div className="card-header">
        <h3>Produtos</h3>
        <p className="muted">Gerencie o catálogo e envie para o carrinho</p>
      </div>
      <div className="table">
        <div className="table-head">
          <span>Nome</span>
          <span>Preço</span>
          <span>Estoque</span>
          <span className="actions-col">Ações</span>
        </div>
        {products.map((product) => (
          <div className="table-row" key={product.id}>
            <span className="bold">{product.name}</span>
            <span>R$ {product.price.toFixed(2)}</span>
            <span>{product.stock}</span>
            <span className="row-actions">
              <button onClick={() => onAddToCart(product)} disabled={product.stock === 0}>
                Adicionar
              </button>
              <button className="ghost" onClick={() => onEdit(product)}>
                Editar
              </button>
              <button className="danger ghost" onClick={() => onDelete(product)}>
                Excluir
              </button>
            </span>
          </div>
        ))}
      </div>
    </div>
  );
}
