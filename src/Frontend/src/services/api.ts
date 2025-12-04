import axios, { AxiosInstance } from 'axios'
import type {
  ProductResponse,
  CreateProductRequest,
  UpdateProductRequest,
  PagedResponse,
  StockAdjustment,
  AdjustStockRequest,
  LoginRequest,
  RegisterRequest,
  AuthResponse,
} from '../types'

class ApiService {
  private client: AxiosInstance

  constructor() {
    this.client = axios.create({
      baseURL: '/api',
      headers: {
        'Content-Type': 'application/json',
      },
    })

    // Add token to requests if available
    this.client.interceptors.request.use((config) => {
      const token = localStorage.getItem('token')
      if (token) {
        config.headers.Authorization = `Bearer ${token}`
      }
      return config
    })

    // Handle 401 responses (unauthorized)
    this.client.interceptors.response.use(
      (response) => response,
      (error) => {
        if (error.response?.status === 401) {
          localStorage.removeItem('token')
          localStorage.removeItem('user')
          window.location.href = '/login'
        }
        return Promise.reject(error)
      }
    )
  }

  // Auth endpoints
  async register(data: RegisterRequest): Promise<AuthResponse> {
    const response = await this.client.post<AuthResponse>('/auth/register', data)
    return response.data
  }

  async login(data: LoginRequest): Promise<AuthResponse> {
    const response = await this.client.post<AuthResponse>('/auth/login', data)
    return response.data
  }

  // Product endpoints
  async getProducts(pageNumber = 1, pageSize = 20): Promise<PagedResponse<ProductResponse>> {
    const response = await this.client.get<PagedResponse<ProductResponse>>('/products', {
      params: { pageNumber, pageSize },
    })
    return response.data
  }

  async getProductById(id: string): Promise<ProductResponse> {
    const response = await this.client.get<ProductResponse>(`/products/${id}`)
    return response.data
  }

  async createProduct(data: CreateProductRequest): Promise<ProductResponse> {
    const response = await this.client.post<ProductResponse>('/products', data)
    return response.data
  }

  async updateProduct(id: string, data: UpdateProductRequest): Promise<void> {
    await this.client.put(`/products/${id}`, data)
  }

  async deleteProduct(id: string): Promise<void> {
    await this.client.delete(`/products/${id}`)
  }

  async addStock(id: string, data: AdjustStockRequest): Promise<StockAdjustment> {
    const response = await this.client.post<StockAdjustment>(`/products/${id}/stock/add`, data)
    return response.data
  }

  async removeStock(id: string, data: AdjustStockRequest): Promise<StockAdjustment> {
    const response = await this.client.post<StockAdjustment>(`/products/${id}/stock/remove`, data)
    return response.data
  }

  async getStockAsOf(id: string, at: Date): Promise<{ productId: string; asOf: string; quantity: number }> {
    const response = await this.client.get(`/products/${id}/stock/as-of`, {
      params: { at: at.toISOString() },
    })
    return response.data
  }
}

export const apiService = new ApiService()

