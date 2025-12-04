import { useState, useEffect } from 'react'
import { Link } from 'react-router-dom'
import { apiService } from '../services/api'
import type { ProductResponse } from '../types'
import './ProductsPage.css'

export default function ProductsPage() {
  const [products, setProducts] = useState<ProductResponse[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [pageNumber, setPageNumber] = useState(1)
  const [pageSize] = useState(20)
  const [totalPages, setTotalPages] = useState(1)
  const [totalCount, setTotalCount] = useState(0)
  const [showCreateForm, setShowCreateForm] = useState(false)
  const [createForm, setCreateForm] = useState({
    name: '',
    sku: '',
    price: '',
    initialQuantity: '',
  })

  useEffect(() => {
    loadProducts()
  }, [pageNumber])

  const loadProducts = async () => {
    try {
      setLoading(true)
      setError('')
      const response = await apiService.getProducts(pageNumber, pageSize)
      setProducts(response.items)
      setTotalPages(response.totalPages)
      setTotalCount(response.totalCount)
    } catch (err: any) {
      setError(err.response?.data?.error || 'Failed to load products')
    } finally {
      setLoading(false)
    }
  }

  const handleCreate = async (e: React.FormEvent) => {
    e.preventDefault()
    try {
      await apiService.createProduct({
        name: createForm.name,
        sku: createForm.sku,
        price: parseFloat(createForm.price),
        initialQuantity: parseInt(createForm.initialQuantity),
      })
      setShowCreateForm(false)
      setCreateForm({ name: '', sku: '', price: '', initialQuantity: '' })
      loadProducts()
    } catch (err: any) {
      setError(err.response?.data?.error || 'Failed to create product')
    }
  }

  const handleDelete = async (id: string) => {
    if (!confirm('Are you sure you want to delete this product?')) return
    try {
      await apiService.deleteProduct(id)
      loadProducts()
    } catch (err: any) {
      setError(err.response?.data?.error || 'Failed to delete product')
    }
  }

  return (
    <div className="products-page">
      <div className="page-header">
        <h2>Products</h2>
        <button onClick={() => setShowCreateForm(!showCreateForm)}>
          {showCreateForm ? 'Cancel' : 'Add Product'}
        </button>
      </div>

      {error && <div className="error-message">{error}</div>}

      {showCreateForm && (
        <form className="create-form" onSubmit={handleCreate}>
          <h3>Create New Product</h3>
          <div className="form-row">
            <div className="form-group">
              <label>Name</label>
              <input
                type="text"
                value={createForm.name}
                onChange={(e) => setCreateForm({ ...createForm, name: e.target.value })}
                required
              />
            </div>
            <div className="form-group">
              <label>SKU</label>
              <input
                type="text"
                value={createForm.sku}
                onChange={(e) => setCreateForm({ ...createForm, sku: e.target.value })}
                required
              />
            </div>
          </div>
          <div className="form-row">
            <div className="form-group">
              <label>Price</label>
              <input
                type="number"
                step="0.01"
                value={createForm.price}
                onChange={(e) => setCreateForm({ ...createForm, price: e.target.value })}
                required
              />
            </div>
            <div className="form-group">
              <label>Initial Quantity</label>
              <input
                type="number"
                value={createForm.initialQuantity}
                onChange={(e) => setCreateForm({ ...createForm, initialQuantity: e.target.value })}
                required
              />
            </div>
          </div>
          <button type="submit">Create</button>
        </form>
      )}

      {loading ? (
        <div className="loading">Loading products...</div>
      ) : products.length === 0 ? (
        <div className="empty-state">No products found. Create your first product!</div>
      ) : (
        <>
          <div className="products-grid">
            {products.map((product) => (
              <div key={product.id} className="product-card">
                <Link to={`/products/${product.id}`}>
                  <h3>{product.name}</h3>
                  <p className="sku">SKU: {product.sku}</p>
                  <p className="price">${product.price.toFixed(2)}</p>
                  <p className="quantity">Stock: {product.currentQuantity}</p>
                </Link>
                <button className="delete-btn" onClick={() => handleDelete(product.id)}>
                  Delete
                </button>
              </div>
            ))}
          </div>

          {totalPages > 1 && (
            <div className="pagination">
              <button disabled={pageNumber === 1} onClick={() => setPageNumber(pageNumber - 1)}>
                Previous
              </button>
              <span>
                Page {pageNumber} of {totalPages} (Total: {totalCount})
              </span>
              <button disabled={pageNumber === totalPages} onClick={() => setPageNumber(pageNumber + 1)}>
                Next
              </button>
            </div>
          )}
        </>
      )}
    </div>
  )
}

