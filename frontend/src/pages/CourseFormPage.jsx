import { useState, useEffect } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import api from '../api/axios';
import { Save, ArrowLeft } from 'lucide-react';

export default function CourseFormPage() {
    const { id } = useParams(); // if id exists, it's edit mode
    const navigate = useNavigate();
    const [title, setTitle] = useState('');
    const [loading, setLoading] = useState(false);
    const [initialLoading, setInitialLoading] = useState(!!id);

    useEffect(() => {
        if (id) {
            const fetchCourse = async () => {
                try {
                    const response = await api.get(`/courses/${id}`);
                    setTitle(response.data.title);
                } catch (error) {
                    alert('Failed to fetch course');
                    navigate('/');
                } finally {
                    setInitialLoading(false);
                }
            };
            fetchCourse();
        }
    }, [id, navigate]);

    const handleSubmit = async (e) => {
        e.preventDefault();
        setLoading(true);
        try {
            if (id) {
                await api.put(`/courses/${id}`, { title });
            } else {
                await api.post('/courses', { title });
            }
            navigate('/');
        } catch (error) {
            alert(error.response?.data?.message || 'Failed to save course');
        } finally {
            setLoading(false);
        }
    };

    if (initialLoading) return <div style={{ textAlign: 'center', padding: '2rem' }}>Loading...</div>;

    return (
        <div>
            <div style={{ marginBottom: '2rem' }}>
                <button
                    onClick={() => navigate('/')}
                    className="btn"
                    style={{ paddingLeft: 0, color: 'var(--text-muted)' }}
                >
                    <ArrowLeft size={18} />
                    Back to Courses
                </button>
                <h1>{id ? 'Edit Course' : 'New Course'}</h1>
            </div>

            <div className="card glass" style={{ maxWidth: '600px' }}>
                <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '1.5rem' }}>
                    <div>
                        <label style={{ display: 'block', marginBottom: '0.5rem' }}>Course Title</label>
                        <input
                            type="text"
                            className="input"
                            value={title}
                            onChange={(e) => setTitle(e.target.value)}
                            required
                            maxLength={200}
                            placeholder="e.g., Advanced .NET Patterns"
                        />
                    </div>

                    <div style={{ display: 'flex', justifyContent: 'flex-end', gap: '1rem' }}>
                        <button type="button" className="btn" onClick={() => navigate('/')}>Cancel</button>
                        <button type="submit" className="btn btn-primary" disabled={loading}>
                            <Save size={18} />
                            {loading ? 'Saving...' : 'Save Course'}
                        </button>
                    </div>
                </form>
            </div>
        </div>
    );
}
