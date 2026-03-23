import React, { useState } from 'react';
import { useAuth } from '../context/AuthContext';

function Login() {
    const { login } = useAuth();
    const [username, setUsername] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState('');
    const [submitting, setSubmitting] = useState(false);

    const handleLogin = async (e) => {
        e.preventDefault();
        setError('');
        setSubmitting(true);
        try {
            await login(username, password);
        } catch {
            setError('Login failed. Check your username and password.');
        } finally {
            setSubmitting(false);
        }
    };

    return (
        <div className="app-shell app-shell--center">
            <div className="auth-card">
                <div className="auth-card__header">
                    <h1 className="auth-card__title">Sign in</h1>
                    <p className="auth-card__subtitle">Use your account to open the dashboard.</p>
                </div>
                <form className="auth-form" onSubmit={handleLogin}>
                    {error ? (
                        <div className="auth-form__error" role="alert">
                            {error}
                        </div>
                    ) : null}
                    <label className="auth-form__label" htmlFor="login-username">
                        Username
                    </label>
                    <input
                        id="login-username"
                        className="auth-form__input"
                        type="text"
                        autoComplete="username"
                        value={username}
                        onChange={(e) => setUsername(e.target.value)}
                        required
                        disabled={submitting}
                    />
                    <label className="auth-form__label" htmlFor="login-password">
                        Password
                    </label>
                    <input
                        id="login-password"
                        className="auth-form__input"
                        type="password"
                        autoComplete="current-password"
                        value={password}
                        onChange={(e) => setPassword(e.target.value)}
                        required
                        disabled={submitting}
                    />
                    <button className="auth-form__submit" type="submit" disabled={submitting}>
                        {submitting ? 'Signing in…' : 'Sign in'}
                    </button>
                </form>
            </div>
        </div>
    );
}

export default Login;
