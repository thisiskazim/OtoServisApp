import axios from 'axios';

// VITE_ değişkenleri herkese açıktır; burada gizli anahtar saklanmamalıdır.
export const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || 'http://localhost:5080/api/v1',
  timeout: 15000,
  headers: { Accept: 'application/json' },
});
