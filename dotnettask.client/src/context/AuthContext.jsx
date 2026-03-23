import { createContext, useContext, useState, useEffect, useCallback } from 'react';
import axios from 'axios';
import api from '../api';

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
    const [user, setUser] = useState(null);
    const [loading, setLoading] = useState(true);

    const applyMe = useCallback((data) => {
        const name = data.username ?? data.Username;
        setUser(name ? { username: name } : null);
    }, []);

    useEffect(() => {
        let cancelled = false;

        (async () => {
            try {
                const r = await axios.get('/api/auth/me', { withCredentials: true });
                if (!cancelled) applyMe(r.data);
            } catch {
                try {
                    await axios.post('/api/auth/refresh', {}, { withCredentials: true });
                    const r = await axios.get('/api/auth/me', { withCredentials: true });
                    if (!cancelled) applyMe(r.data);
                } catch {
                    if (!cancelled) setUser(null);
                }
            } finally {
                if (!cancelled) setLoading(false);
            }
        })();

        return () => {
            cancelled = true;
        };
    }, [applyMe]);

    const login = async (username, password) => {
        await api.post('/auth/login', { username, password });
        const r = await axios.get('/api/auth/me', { withCredentials: true });
        applyMe(r.data);
    };

    const logout = async () => {
        try {
            await api.post('/auth/logout');
        } catch {
            /* ignore */
        }
        setUser(null);
    };

    return (
        <AuthContext.Provider value={{ user, loading, login, logout }}>
            {children}
        </AuthContext.Provider>
    );
}

export function useAuth() {
    const ctx = useContext(AuthContext);
    if (!ctx) throw new Error('useAuth must be used within AuthProvider');
    return ctx;
}
