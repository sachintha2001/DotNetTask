import axios from 'axios';

const api = axios.create({
    baseURL: '/api',
    withCredentials: true
});

function isPublicPath() {
    const p = window.location.pathname;
    return p === '/login' || p === '/' || p.startsWith('/login');
}

api.interceptors.response.use(
    response => response,
    async error => {
        const originalRequest = error.config;
        if (!error.response) {
            return Promise.reject(error);
        }

        if (error.response.status !== 401 || originalRequest._retry) {
            return Promise.reject(error);
        }

        const url = originalRequest.url || '';
        if (url.includes('/auth/refresh') || url.includes('/auth/login')) {
            return Promise.reject(error);
        }

        originalRequest._retry = true;
        try {
            await axios.post('/api/auth/refresh', {}, { withCredentials: true });
            return api(originalRequest);
        } catch {
            if (!isPublicPath()) {
                window.location.href = '/login';
            }
            return Promise.reject(error);
        }
    }
);

export default api;
