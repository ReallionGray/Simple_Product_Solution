import { FormEvent, useMemo, useState } from 'react';

type Product = {
  id: string;
  name: string;
  description?: string;
  colour: string;
  price: number;
  createdAt: string;
};

type AuthResponse = {
  token: string;
  tokenType: string;
};

const API_BASE = (import.meta.env.VITE_API_BASE_URL as string | undefined) ?? '/api';

function App() {
  const [username, setUsername] = useState('admin');
  const [password, setPassword] = useState('P@ssw0rd');
  const [token, setToken] = useState('');
  const [products, setProducts] = useState<Product[]>([]);
  const [idFilter, setIdFilter] = useState('');
  const [nameFilter, setNameFilter] = useState('');
  const [descriptionFilter, setDescriptionFilter] = useState('');
  const [colourFilter, setColourFilter] = useState('');
  const [minPriceFilter, setMinPriceFilter] = useState<string>('');
  const [maxPriceFilter, setMaxPriceFilter] = useState<string>('');
  const [createdAfterFilter, setCreatedAfterFilter] = useState('');
  const [createdBeforeFilter, setCreatedBeforeFilter] = useState('');
  const [name, setName] = useState('');
  const [description, setDescription] = useState('');
  const [colour, setColour] = useState('');
  const [price, setPrice] = useState(0);
  const [status, setStatus] = useState('Ready');
  const [lastRequest, setLastRequest] = useState('');

  const authHeader = useMemo((): string | undefined => {
    if (!token) return undefined;
    return `Bearer ${token}`;
  }, [token]);

  const apiBaseUrl = useMemo(() => {
    if (API_BASE.startsWith('http://') || API_BASE.startsWith('https://')) return API_BASE;
    return new URL(API_BASE, window.location.origin).toString();
  }, []);

  const buildUrl = (path: string, params?: Record<string, string | number | undefined>) => {
    const base = API_BASE.endsWith('/') ? API_BASE.slice(0, -1) : API_BASE;
    const url = base.startsWith('http://') || base.startsWith('https://')
      ? new URL(`${base}${path}`)
      : new URL(`${base}${path}`, window.location.origin);

    if (params) {
      Object.entries(params).forEach(([key, value]) => {
        if (value === undefined) return;
        const stringValue = String(value).trim();
        if (!stringValue) return;
        url.searchParams.set(key, stringValue);
      });
    }

    return url;
  };

  const login = async (event: FormEvent) => {
    event.preventDefault();
    setStatus('Logging in...');

    const url = buildUrl('/auth/login');
    setLastRequest(`POST ${url.toString()}`);
    const response = await fetch(url, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ username, password })
    });

    if (!response.ok) {
      setStatus(`Login failed (HTTP ${response.status})`);
      return;
    }

    const data = (await response.json()) as AuthResponse;
    setToken(data.token);
    setStatus('Authenticated');
  };

  const loadProducts = async () => {
    setStatus('Loading products...');
    const createdAfter = createdAfterFilter ? new Date(createdAfterFilter).toISOString() : undefined;
    const createdBefore = createdBeforeFilter ? new Date(createdBeforeFilter).toISOString() : undefined;
    const url = buildUrl('/products', {
      id: idFilter,
      name: nameFilter,
      description: descriptionFilter,
      colour: colourFilter,
      minPrice: minPriceFilter,
      maxPrice: maxPriceFilter,
      createdAfter,
      createdBefore
    });

    setLastRequest(`GET ${url.toString()}`);
    const response = await fetch(url, {
      headers: authHeader ? { Authorization: authHeader } : undefined
    });

    if (!response.ok) {
      setStatus(`Failed to load products (HTTP ${response.status})`);
      return;
    }

    setProducts((await response.json()) as Product[]);
    setStatus('Products loaded');
  };

  const addProduct = async (event: FormEvent) => {
    event.preventDefault();
    setStatus('Creating product...');

    const url = buildUrl('/products');
    setLastRequest(`POST ${url.toString()}`);
    const response = await fetch(url, {
      method: 'POST',
      headers: authHeader
        ? { 'Content-Type': 'application/json', Authorization: authHeader }
        : { 'Content-Type': 'application/json' },
      body: JSON.stringify({ name, description, colour, price })
    });

    if (!response.ok) {
      setStatus(`Create failed (HTTP ${response.status})`);
      return;
    }

    setStatus('Product created');
    setName('');
    setDescription('');
    setColour('');
    setPrice(0);
    loadProducts();
  };

  return (
    <div className="app-shell">
      <header>
        <h1>Products Dashboard</h1>
      </header>

      <section className="card">
        <h2>Authenticate</h2>
        <form onSubmit={login} className="form-grid">
          <label>
            Username
            <input value={username} onChange={e => setUsername(e.target.value)} />
          </label>
          <label>
            Password
            <input type="password" value={password} onChange={e => setPassword(e.target.value)} />
          </label>
          <button type="submit">Sign In</button>
        </form>
      </section>

      <section className="card">
        <h2>Query products</h2>
        <div className="form-grid form-grid--two">
          <label>
            Id (exact)
            <input value={idFilter} onChange={e => setIdFilter(e.target.value)} placeholder="GUID" />
          </label>
          <label>
            Name contains
            <input value={nameFilter} onChange={e => setNameFilter(e.target.value)} />
          </label>
          <label>
            Description contains
            <input value={descriptionFilter} onChange={e => setDescriptionFilter(e.target.value)} />
          </label>
          <label>
            Colour
            <input value={colourFilter} onChange={e => setColourFilter(e.target.value)} />
          </label>
          <label>
            Min price
            <input inputMode="decimal" value={minPriceFilter} onChange={e => setMinPriceFilter(e.target.value)} placeholder="0.00" />
          </label>
          <label>
            Max price
            <input inputMode="decimal" value={maxPriceFilter} onChange={e => setMaxPriceFilter(e.target.value)} placeholder="999.99" />
          </label>
          <label>
            Created after (local)
            <input type="datetime-local" value={createdAfterFilter} onChange={e => setCreatedAfterFilter(e.target.value)} />
          </label>
          <label>
            Created before (local)
            <input type="datetime-local" value={createdBeforeFilter} onChange={e => setCreatedBeforeFilter(e.target.value)} />
          </label>
          <button type="button" onClick={loadProducts}>Fetch</button>
          <button
            type="button"
            className="button-secondary"
            onClick={() => {
              setIdFilter('');
              setNameFilter('');
              setDescriptionFilter('');
              setColourFilter('');
              setMinPriceFilter('');
              setMaxPriceFilter('');
              setCreatedAfterFilter('');
              setCreatedBeforeFilter('');
            }}
          >
            Clear filters
          </button>
        </div>
      </section>

      <section className="card">
        <h2>Create product</h2>
        <form onSubmit={addProduct} className="form-grid">
          <label>
            Name
            <input value={name} onChange={e => setName(e.target.value)} required />
          </label>
          <label>
            Description
            <input value={description} onChange={e => setDescription(e.target.value)} />
          </label>
          <label>
            Colour
            <input value={colour} onChange={e => setColour(e.target.value)} required />
          </label>
          <label>
            Price
            <input type="number" value={price} onChange={e => setPrice(Number(e.target.value))} required min="0" step="0.01" />
          </label>
          <button type="submit">Create</button>
        </form>
      </section>

      <section className="card">
        <h2>Products</h2>
        <div className="status-row">
          <div className="status-stack">
            <span>{status}</span>
            <span className="muted">API base: {apiBaseUrl}</span>
            <span className="muted">Last request: {lastRequest || 'None'}</span>
          </div>
          <button type="button" onClick={loadProducts}>Refresh</button>
        </div>
        <div className="products-grid">
          {products.map(product => (
            <div key={product.id} className="product-card">
              <h3>{product.name}</h3>
              <p>{product.description}</p>
              <p><strong>Colour:</strong> {product.colour}</p>
              <p><strong>Price:</strong> ${product.price.toFixed(2)}</p>
              <p><em>{new Date(product.createdAt).toLocaleString()}</em></p>
            </div>
          ))}
        </div>
      </section>
    </div>
  );
}

export default App;
