import axios, { AxiosError } from 'axios';
import type { AxiosInstance, InternalAxiosRequestConfig } from 'axios';
import type { ApiError } from '../shared/types';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5009/api/v1';

// Create axios instance
const api: AxiosInstance = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
  timeout: 30000, // 30 seconds
});

// Request interceptor to add auth token
api.interceptors.request.use(
  (config: InternalAxiosRequestConfig) => {
    const token = localStorage.getItem('accessToken');
    if (token && config.headers) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error: AxiosError) => {
    return Promise.reject(error);
  }
);

// Response interceptor to handle errors and token refresh
api.interceptors.response.use(
  (response) => response,
  async (error: AxiosError) => {
    const originalRequest = error.config as InternalAxiosRequestConfig & { _retry?: boolean };

    // Handle 401 Unauthorized
    if (error.response?.status === 401 && !originalRequest._retry) {
      originalRequest._retry = true;

      try {
        // Try to refresh the token
        const refreshToken = localStorage.getItem('refreshToken');
        if (!refreshToken) {
          throw new Error('No refresh token available');
        }

        const response = await axios.post(`${API_BASE_URL}/auth/refresh`, {
          refreshToken,
        });

        const { accessToken, refreshToken: newRefreshToken } = response.data;

        // Store new tokens
        localStorage.setItem('accessToken', accessToken);
        localStorage.setItem('refreshToken', newRefreshToken);

        // Retry the original request with new token
        if (originalRequest.headers) {
          originalRequest.headers.Authorization = `Bearer ${accessToken}`;
        }
        return api(originalRequest);
      } catch (refreshError) {
        // Refresh failed, clear tokens and redirect to login
        localStorage.removeItem('accessToken');
        localStorage.removeItem('refreshToken');
        localStorage.removeItem('user');
        window.location.href = '/login';
        return Promise.reject(refreshError);
      }
    }

    // Transform error to ApiError format
    const responseData = error.response?.data as any;
    const apiError: ApiError = {
      message: responseData?.message || error.message || 'An unexpected error occurred',
      errors: responseData?.errors,
      statusCode: error.response?.status,
    };

    return Promise.reject(apiError);
  }
);

export default api;

// Helper function to handle API errors in components
export const getErrorMessage = (error: unknown): string => {
  if (typeof error === 'object' && error !== null && 'message' in error) {
    return (error as ApiError).message;
  }
  if (typeof error === 'string') {
    return error;
  }
  return 'An unexpected error occurred';
};

// Helper function to check if user is authenticated
export const isAuthenticated = (): boolean => {
  return !!localStorage.getItem('accessToken');
};

// Category API
import type {
  Category,
  CreateCategoryRequest,
  UpdateCategoryRequest,
  Account,
  CreateAccountRequest,
  UpdateAccountRequest,
  BalanceSnapshot,
} from '../shared/types';

export const categoryApi = {
  getCategories: (householdId: string) =>
    api.get<Category[]>(`/category/household/${householdId}`).then((res) => res.data),

  createCategory: (householdId: string, data: CreateCategoryRequest) =>
    api.post<Category>(`/category/household/${householdId}`, data).then((res) => res.data),

  updateCategory: (id: string, data: UpdateCategoryRequest) =>
    api.put<Category>(`/category/${id}`, data).then((res) => res.data),

  deleteCategory: (id: string) =>
    api.delete(`/category/${id}`).then((res) => res.data),
};

// Account API
export const accountApi = {
  getAccounts: (householdId: string) =>
    api.get<Account[]>(`/account/household/${householdId}`).then((res) => res.data),

  getAccount: (id: string) =>
    api.get<Account>(`/account/${id}`).then((res) => res.data),

  createAccount: (householdId: string, data: CreateAccountRequest) =>
    api.post<Account>(`/account/household/${householdId}`, data).then((res) => res.data),

  updateAccount: (id: string, data: UpdateAccountRequest) =>
    api.put<Account>(`/account/${id}`, data).then((res) => res.data),

  deleteAccount: (id: string) =>
    api.delete(`/account/${id}`).then((res) => res.data),

  getBalanceHistory: (id: string, startDate?: string, endDate?: string) =>
    api
      .get<BalanceSnapshot[]>(`/account/${id}/balance-history`, {
        params: { startDate, endDate },
      })
      .then((res) => res.data),
};

// Transaction API
import type {
  Transaction,
  CreateTransactionRequest,
  UpdateTransactionRequest,
  CreateTransferRequest,
  TransactionFilter,
  PagedResult,
} from '../shared/types';

export const transactionApi = {
  getTransactions: (filters: TransactionFilter) =>
    api.get<PagedResult<Transaction>>('/transaction', { params: filters }).then((res) => res.data),

  getTransaction: (id: string) =>
    api.get<Transaction>(`/transaction/${id}`).then((res) => res.data),

  createTransaction: (data: CreateTransactionRequest) =>
    api.post<Transaction>('/transaction', data).then((res) => res.data),

  createTransfer: (data: CreateTransferRequest) =>
    api
      .post<{ fromTransaction: Transaction; toTransaction: Transaction }>(
        '/transaction/transfer',
        data
      )
      .then((res) => res.data),

  updateTransaction: (id: string, data: UpdateTransactionRequest) =>
    api.put<Transaction>(`/transaction/${id}`, data).then((res) => res.data),

  deleteTransaction: (id: string) =>
    api.delete(`/transaction/${id}`).then((res) => res.data),
};

// Helper function to get stored user
export const getStoredUser = () => {
  const userJson = localStorage.getItem('user');
  return userJson ? JSON.parse(userJson) : null;
};

// Helper function to clear authentication
export const clearAuth = () => {
  localStorage.removeItem('accessToken');
  localStorage.removeItem('refreshToken');
  localStorage.removeItem('user');
};
