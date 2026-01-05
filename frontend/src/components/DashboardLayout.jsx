import { Outlet, useNavigate, useLocation } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { LayoutDashboard, BookOpen, LogOut, Menu } from 'lucide-react';

export default function DashboardLayout() {
    const { logout, user } = useAuth();
    const navigate = useNavigate();
    const location = useLocation();

    const handleLogout = () => {
        logout();
        navigate('/login');
    };

    return (
        <div style={{ display: 'flex', minHeight: '100vh' }}>
            {/* Sidebar */}
            <aside style={{
                width: '260px',
                background: 'var(--bg-card)',
                borderRight: '1px solid var(--border)',
                display: 'flex',
                flexDirection: 'column',
                position: 'fixed',
                height: '100vh',
                zIndex: 10
            }}>
                <div style={{ padding: '1.5rem', borderBottom: '1px solid var(--border)' }}>
                    <div style={{ display: 'flex', alignItems: 'center', gap: '0.75rem', color: 'var(--primary)', fontWeight: 'bold', fontSize: '1.25rem' }}>
                        <BookOpen />
                        <span>CoursePlatform</span>
                    </div>
                </div>

                <nav style={{ flex: 1, padding: '1.5rem 1rem' }}>
                    <button
                        onClick={() => navigate('/')}
                        className="btn"
                        style={{
                            width: '100%',
                            justifyContent: 'flex-start',
                            background: location.pathname === '/' ? 'rgba(99, 102, 241, 0.1)' : 'transparent',
                            color: location.pathname === '/' ? 'var(--primary)' : 'var(--text-muted)',
                            marginBottom: '0.5rem'
                        }}
                    >
                        <LayoutDashboard size={20} />
                        Courses
                    </button>
                </nav>

                <div style={{ padding: '1rem', borderTop: '1px solid var(--border)' }}>
                    <div style={{ marginBottom: '1rem', padding: '0 0.5rem', fontSize: '0.875rem', color: 'var(--text-main)' }}>
                        {user?.email}
                    </div>
                    <button
                        onClick={handleLogout}
                        className="btn btn-danger"
                        style={{ width: '100%', justifyContent: 'flex-start' }}
                    >
                        <LogOut size={20} />
                        Logout
                    </button>
                </div>
            </aside>

            {/* Main Content */}
            <main style={{ flex: 1, marginLeft: '260px', background: 'var(--bg-dark)' }}>
                <div style={{ padding: '2rem', maxWidth: '1200px', margin: '0 auto' }}>
                    <Outlet />
                </div>
            </main>
        </div>
    );
}
