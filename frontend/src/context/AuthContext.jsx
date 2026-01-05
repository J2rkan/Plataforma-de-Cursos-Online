import { createContext, useContext, useState, useEffect } from 'react';
import api from '../api/axios';

const AuthContext = createContext(null);

export const AuthProvider = ({ children }) => {
    const [user, setUser] = useState(null);
    const [loading, setLoading] = useState(true);

    useEffect(() => {
        // Initialization Logic:
        // Checks for an existing token in localStorage when the app starts.
        // If found, restores the user session.
        const token = localStorage.getItem('token');
        const storedUser = localStorage.getItem('user');

        if (token && storedUser) {
            setUser(JSON.parse(storedUser));
        }
        setLoading(false);
    }, []);

    const login = async (email, password) => {
        const response = await api.post('/auth/login', { email, password });
        const { token, email: userEmail } = response.data;

        localStorage.setItem('token', token);
        localStorage.setItem('user', JSON.stringify({ email: userEmail }));

        setUser({ email: userEmail });
        return response.data;
    };

    const register = async (email, password) => {
        const response = await api.post('/auth/register', { email, password });
        const { token, email: userEmail } = response.data;

        localStorage.setItem('token', token);
        localStorage.setItem('user', JSON.stringify({ email: userEmail }));

        setUser({ email: userEmail });
        return response.data;
    };

    const logout = () => {
        localStorage.removeItem('token');
        localStorage.removeItem('user');
        setUser(null);
    };

    return (
        <AuthContext.Provider value={{ user, login, register, logout, loading }}>
            {!loading && children}
        </AuthContext.Provider>
    );
};

export const useAuth = () => useContext(AuthContext);
