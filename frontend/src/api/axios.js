import axios from 'axios';

const api = axios.create({
  baseURL: 'http://localhost:5165/api', // Port defined in launchSettings or default for .NET 8
  headers: {
    'Content-Type': 'application/json',
  },
});

// Request Interceptor: Automatically attaches the JWT token to every request.
// Retrieves token from localStorage.
api.interceptors.request.use(
  (config) => {
    const token = localStorage.getItem('token');
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => Promise.reject(error)
);

// Response Interceptor: Global Error Handling.
// Redirects to login page if a 401 Unauthorized response is received.
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response && error.response.status === 401) {
      localStorage.removeItem('token');
      localStorage.removeItem('user');
      window.location.href = '/login';
    }
    return Promise.reject(error);
  }
);

export default api;
