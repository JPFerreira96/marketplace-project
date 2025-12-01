import { FormEvent, useEffect, useState } from 'react';
import { Product, ProductInput } from '../types';

type Props = {
  open: boolean;
  onClose: () => void;
  onSave: (payload: ProductInput) => void;
  initialData?: Product | null;
  saving?: boolean;
};

export default function ProductFormModal({ open, onClose, onSave, initialData, saving }: Props) {
  const [name, setName] = useState('');
  const [price, setPrice] = useState('');
  const [stock, setStock] = useState('');
  const [error, setError] = useState('');

  useEffect(() => {
    if (initialData) {
      setName(initialData.name);
      setPrice(String(initialData.price));
      setStock(String(initialData.stock));
    } else {
      setName('');
      setPrice('');
      setStock('');
    }
    setError('');
  }, [initialData, open]);

  if (!open) return null;

  const handleSubmit = (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    if (!name.trim()) {
      setError('Nome é obrigatório');
      return;
    }
    const priceValue = Number(price);
    const stockValue = Number(stock);
    if (Number.isNaN(priceValue) || priceValue < 0) {
      setError('Preço deve ser zero ou positivo');
      return;
    }
    if (!Number.isInteger(stockValue) || stockValue < 0) {
      setError('Estoque deve ser zero ou mais');
      return;
    }
    onSave({
      name: name.trim(),
      price: priceValue,
      stock: stockValue
    });
  };

  return (
    <div className="modal-backdrop">
      <div className="modal">
        <div className="modal-header">
          <h3>{initialData ? 'Editar produto' : 'Novo produto'}</h3>
          <button className="ghost" onClick={onClose} aria-label="Close modal">
            x
          </button>
        </div>
        <form onSubmit={handleSubmit} className="modal-body">
          <label>
            Nome
            <input value={name} onChange={(e) => setName(e.target.value)} placeholder="Nome do produto" />
          </label>
          <label>
            Preço
            <input
              type="number"
              min="0"
              step="0.01"
              value={price}
              onChange={(e) => setPrice(e.target.value)}
              placeholder="0.00"
            />
          </label>
          <label>
            Estoque
            <input
              type="number"
              min="0"
              step="1"
              value={stock}
              onChange={(e) => setStock(e.target.value)}
              placeholder="0"
            />
          </label>
          {error && <p className="error">{error}</p>}
          <div className="actions">
            <button type="button" className="ghost" onClick={onClose}>
              Cancelar
            </button>
            <button type="submit" className="primary" disabled={saving}>
              {saving ? 'Salvando...' : 'Salvar'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
}
