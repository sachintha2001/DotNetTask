import React, { useState } from 'react';
import api from '../api';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

function Dashboard() {
    const [data, setData] = useState([]);
    const [loading, setLoading] = useState(false);
    const [fetchError, setFetchError] = useState('');
    const navigate = useNavigate();
    const { user, logout } = useAuth();

    const handleLogout = async () => {
        await logout();
        navigate('/login');
    };

    const fetchData = async () => {
        setFetchError('');
        setLoading(true);
        try {
            const response = await api.get('/dashboard/data');
            setData(response.data);
        } catch (error) {
            if (error.response && error.response.status === 401) {
                setFetchError('Session expired. Please sign in again.');
                await handleLogout();
            } else {
                setFetchError('Could not load data. Try again.');
                console.error('Error fetching data:', error);
            }
        } finally {
            setLoading(false);
        }
    };

    return (
        <div className="app-shell">
            <header className="dash-header">
                <div className="dash-header__brand">
                    <span className="dash-header__dot" aria-hidden />
                    <span className="dash-header__title">Dashboard</span>
                </div>
                <div className="dash-header__actions">
                    <span className="dash-header__user">{user?.username}</span>
                    <button type="button" className="btn btn--ghost" onClick={handleLogout}>
                        Sign out
                    </button>
                </div>
            </header>
            <main className="dash-main">
                <section className="dash-panel">
                    <h2 className="dash-panel__heading">Welcome, {user?.username}</h2>
                    <p className="dash-panel__lede">Load secured data from the API.</p>
                    <div className="dash-panel__toolbar">
                        <button
                            type="button"
                            className="btn btn--primary"
                            onClick={fetchData}
                            disabled={loading}
                        >
                            {loading ? 'Loading…' : 'Get secured data'}
                        </button>
                    </div>
                    {fetchError ? (
                        <p className="auth-form__error" role="alert">
                            {fetchError}
                        </p>
                    ) : null}
                    <ul className="dash-list">
                        {data.map((item) => (
                            <li key={item.id} className="dash-list__item">
                                <span className="dash-list__title">{item.title}</span>
                                <span className="dash-list__desc">{item.description}</span>
                            </li>
                        ))}
                    </ul>
                </section>
            </main>
        </div>
    );
}

export default Dashboard;
