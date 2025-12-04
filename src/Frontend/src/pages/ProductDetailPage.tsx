import { useState, useEffect } from 'react'
import { useParams, useNavigate } from 'react-router-dom'
import { apiService } from '../services/api'
import type { ProductResponse } from '../types'
import './ProductDetailPage.css'

export default function ProductDetailPage() {
  const { id } = useParams<{ id: string }>()
  const navigate = useNavigate()
  const [product, setProduct] = useState<ProductResponse | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')
  const [adjustmentQuantity, setAdjustmentQuantity] = useState('')
  const [adjustmentType, setAdjustmentType] = useState<'add' | 'remove'>('add')
  const [updating, setUpdating] = useState(false)

  useEffect(() => {
    if (id) {
      loadProduct()
    }
  }, [id])

  const loadProduct = async () => {
    if (!id) return
    try {
      setLoading(true)
      setError('')
      const data = await apiService.getProductById(id)
      setProduct(data)
    } catch (err: any) {
      setError(err.response?.data?.error || 'Failed to load product')
      if (err.response?.status === 404) {
        navigate('/products')
      }
    } finally {
      setLoading(false)
    }
  }

  const handleAdjustStock = async (e: React.FormEvent) => {
    e.preventDefault()
    if (!id || !adjustmentQuantity) return

    try {
      setUpdating(true)
      setError('')
      const quantity = parseInt(adjustmentQuantity)
      if (adjustmentType === 'add') {
        await apiService.addStock(id, { quantity })
      } else {
        await apiService.removeStock(id, { quantity })
      }
      setAdjustmentQuantity('')
      loadProduct()
    } catch (err: any) {
      setError(err.response?.data?.error || 'Failed to adjust stock')
    } finally {
      setUpdating(false)
    }
  }

  if (loading) {
    return <div className="loading">Loading product...</div>
  }

  if (!product) {
    return <div className="error-message">Product not found</div>
  }

  return (
    <div className="product-detail-page">
      <button className="back-button" onClick={() => navigate('/products')}>
        ← Back to Products
      </button>

      {error && <div className="error-message">{error}</div>}

      <div className="product-info">
        <h2>{product.name}</h2>
        <div className="info-grid">
          <div className="info-item">
            <label>SKU:</label>
            <span>{product.sku}</span>
          </div>
          <div className="info-item">
            <label>Price:</label>
            <span>${product.price.toFixed(2)}</span>
          </div>
          <div className="info-item">
            <label>Current Stock:</label>
            <span className="stock-quantity">{product.currentQuantity}</span>
          </div>
        </div>
      </div>

      <div className="stock-adjustment-section">
        <h3>Adjust Stock</h3>
        <form onSubmit={handleAdjustStock} className="adjustment-form">
          <div className="form-group">
            <label>
              <input
                type="radio"
                value="add"
                checked={adjustmentType === 'add'}
                onChange={(e) => setAdjustmentType(e.target.value as 'add' | 'remove')}
              />
              Add Stock
            </label>
            <label>
              <input
                type="radio"
                value="remove"
                checked={adjustmentType === 'remove'}
                onChange={(e) => setAdjustmentType(e.target.value as 'add' | 'remove')}
              />
              Remove Stock
            </label>
          </div>
          <div className="form-group">
            <input
              type="number"
              min="1"
              value={adjustmentQuantity}
              onChange={(e) => setAdjustmentQuantity(e.target.value)}
              placeholder="Quantity"
              required
              disabled={updating}
            />
          </div>
          <button type="submit" disabled={updating || !adjustmentQuantity}>
            {updating ? 'Processing...' : adjustmentType === 'add' ? 'Add Stock' : 'Remove Stock'}
          </button>
        </form>
      </div>
    </div>
  )
}

