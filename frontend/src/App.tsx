import { useEffect, useMemo, useState } from 'react';
import { checkoutCart } from './api/cart';
import { createProduct, deleteProduct, listProducts, updateProduct } from './api/products';
import CartSidebar from './components/CartSidebar';
import ProductFormModal from './components/ProductFormModal';
import ProductList from './components/ProductList';
import { calculateTotals } from './utils/cart';
import { CartItem, Product, ProductInput } from './types';

type Banner = { message: string; tone: 'success' | 'error' };

export default function App() {
  const [products, setProducts] = useState<Product[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [modalOpen, setModalOpen] = useState(false);
  const [editingProduct, setEditingProduct] = useState<Product | null>(null);
  const [cartItems, setCartItems] = useState<CartItem[]>([]);
  const [checkoutLoading, setCheckoutLoading] = useState(false);
  const [savingProduct, setSavingProduct] = useState(false);
  const [banner, setBanner] = useState<Banner | null>(null);

  const totals = useMemo(() => calculateTotals(cartItems), [cartItems]);

  useEffect(() => {
    loadProducts();
  }, []);

  async function loadProducts(): Promise<void> {
    try {
      setLoading(true);
      const data = await listProducts();
      setProducts(data);
      setError('');
    } catch (err) {
      setError('Falha ao carregar produtos. Verifique a API.');
    } finally {
      setLoading(false);
    }
  }

  function addToCart(product: Product): void {
    setCartItems((prev) => {
      const existing = prev.find((item) => item.id === product.id);
      if (existing) {
        if (existing.quantity >= product.stock) {
          showBanner('Estoque insuficiente para este produto', 'error');
          return prev;
        }
        return prev.map((item) =>
          item.id === product.id ? { ...item, quantity: item.quantity + 1 } : item
        );
      }
      if (product.stock <= 0) {
        showBanner('Produto sem estoque', 'error');
        return prev;
      }
      return [...prev, { id: product.id, name: product.name, price: product.price, quantity: 1 }];
    });
  }

  function removeCart(): void {
    setCartItems([]);
  }

  async function handleCheckout(): Promise<void> {
    try {
      setCheckoutLoading(true);
      const payload = cartItems.map((item) => ({ productId: item.id, quantity: item.quantity }));
      await checkoutCart(payload);
      setCartItems([]);
      showBanner('Pedido concluído!', 'success');
      await loadProducts();
    } catch (err: any) {
      showBanner('Falha no checkout. ' + (err?.response?.data?.message || 'Tente novamente'), 'error');
    } finally {
      setCheckoutLoading(false);
    }
  }

  function openNewProduct(): void {
    setEditingProduct(null);
    setModalOpen(true);
  }

  async function handleSaveProduct(payload: ProductInput): Promise<void> {
    try {
      setSavingProduct(true);
      if (editingProduct) {
        const updated = await updateProduct(editingProduct.id, payload);
        setProducts((prev) => prev.map((p) => (p.id === updated.id ? updated : p)));
        showBanner('Produto atualizado', 'success');
      } else {
        const created = await createProduct(payload);
        setProducts((prev) => [...prev, created]);
        showBanner('Produto criado', 'success');
      }
      setModalOpen(false);
    } catch (err: any) {
      showBanner(err?.response?.data?.message || 'Não foi possível salvar o produto', 'error');
    } finally {
      setSavingProduct(false);
    }
  }

  async function handleDeleteProduct(product: Product): Promise<void> {
    const confirmed = window.confirm(`Excluir ${product.name}?`);
    if (!confirmed) return;
    try {
      await deleteProduct(product.id);
      setProducts((prev) => prev.filter((p) => p.id !== product.id));
      setCartItems((prev) => prev.filter((item) => item.id !== product.id));
      showBanner('Produto removido', 'success');
    } catch {
      showBanner('Não foi possível excluir o produto', 'error');
    }
  }

  function showBanner(message: string, tone: Banner['tone']): void {
    setBanner({ message, tone });
    setTimeout(() => setBanner(null), 3500);
  }

  return (
    <div className="page">
      <header className="topbar">
        <div>
          <p className="muted">Sistema de Produtos</p>
          <h1>Gestão e Checkout</h1>
        </div>
        <div className="top-actions">
          <button className="primary" onClick={openNewProduct}>
            Adicionar produto
          </button>
          <span className="pill">Total do carrinho: R$ {totals.total.toFixed(2)}</span>
        </div>
      </header>

      {banner && <div className={`banner ${banner.tone}`}>{banner.message}</div>}
      {error && <div className="banner error">{error}</div>}

      <main className="layout">
        <section className="content">
          {loading ? <div className="card">Carregando...</div> : null}
          {!loading && (
            <ProductList
              products={products}
              onAddToCart={addToCart}
              onEdit={(p) => {
                setEditingProduct(p);
                setModalOpen(true);
              }}
              onDelete={handleDeleteProduct}
            />
          )}
        </section>
        <CartSidebar
          items={cartItems}
          onCheckout={handleCheckout}
          onClear={removeCart}
          checkoutLoading={checkoutLoading}
        />
      </main>

      <ProductFormModal
        open={modalOpen}
        onClose={() => setModalOpen(false)}
        onSave={handleSaveProduct}
        initialData={editingProduct}
        saving={savingProduct}
      />
    </div>
  );
}
