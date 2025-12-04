import { createContext, useContext, useState, useEffect, ReactNode } from 'react'
import { User } from '../types'
import { apiService } from '../services/api'

interface AuthContextType {
  user: User | null
  login: (emailOrUsername: string, password: string) => Promise<void>
  register: (email: string, username: string, password: string, firstName: string, lastName: string) => Promise<void>
  logout: () => void
  isAuthenticated: boolean
}

const AuthContext = createContext<AuthContextType | undefined>(undefined)

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(null)

  useEffect(() => {
    // Check if user is stored in localStorage
    const storedUser = localStorage.getItem('user')
    const storedToken = localStorage.getItem('token')
    if (storedUser && storedToken) {
      try {
        setUser(JSON.parse(storedUser))
      } catch (error) {
        console.error('Failed to parse stored user:', error)
        localStorage.removeItem('user')
        localStorage.removeItem('token')
      }
    }
  }, [])

  const login = async (emailOrUsername: string, password: string) => {
    const response = await apiService.login({ emailOrUsername, password })
    setUser(response)
    localStorage.setItem('user', JSON.stringify(response))
    localStorage.setItem('token', response.token)
  }

  const register = async (email: string, username: string, password: string, firstName: string, lastName: string) => {
    const response = await apiService.register({ email, username, password, firstName, lastName })
    setUser(response)
    localStorage.setItem('user', JSON.stringify(response))
    localStorage.setItem('token', response.token)
  }

  const logout = () => {
    setUser(null)
    localStorage.removeItem('user')
    localStorage.removeItem('token')
  }

  return (
    <AuthContext.Provider
      value={{
        user,
        login,
        register,
        logout,
        isAuthenticated: !!user,
      }}
    >
      {children}
    </AuthContext.Provider>
  )
}

export function useAuth() {
  const context = useContext(AuthContext)
  if (context === undefined) {
    throw new Error('useAuth must be used within an AuthProvider')
  }
  return context
}

