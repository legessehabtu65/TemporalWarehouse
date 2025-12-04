export interface User {
  userId: string
  email: string
  username: string
  token: string
}

export interface Product {
  id: string
  name: string
  sku: string
  price: number
  currentQuantity: number
}

export interface ProductResponse extends Product {}

export interface CreateProductRequest {
  name: string
  sku: string
  price: number
  initialQuantity: number
}

export interface UpdateProductRequest {
  name: string
  sku: string
  price: number
}

export interface PagedResponse<T> {
  items: T[]
  totalCount: number
  pageNumber: number
  pageSize: number
  totalPages: number
}

export interface StockAdjustment {
  id: string
  productId: string
  type: 'Add' | 'Remove'
  quantityChanged: number
  newTotal: number
  occurredAt: string
}

export interface AdjustStockRequest {
  quantity: number
  occurredAt?: string
}

export interface LoginRequest {
  emailOrUsername: string
  password: string
}

export interface RegisterRequest {
  email: string
  username: string
  password: string
  firstName: string
  lastName: string
}

export interface AuthResponse {
  userId: string
  email: string
  username: string
  token: string
}

