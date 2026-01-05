import { useState, useEffect } from 'react';
import api from '../api/axios';
import { Plus, Search, Edit, Trash, Eye, Globe, Lock } from 'lucide-react';
import { useNavigate } from 'react-router-dom';

export default function CoursesPage() {
    // State management for courses list and filters
    const [courses, setCourses] = useState([]);
    const [loading, setLoading] = useState(true);
    const [query, setQuery] = useState('');
    const [status, setStatus] = useState('');
    const [page, setPage] = useState(1);
    const [totalPages, setTotalPages] = useState(1);
    const navigate = useNavigate();

    const fetchCourses = async () => {
        setLoading(true);
        try {
            // API Call: Searches courses with dynamic query parameters.
            const response = await api.get('/courses/search', {
                params: {
                    q: query,
                    status: status || undefined,
                    page,
                    pageSize: 10
                }
            });
            setCourses(response.data.items);
            setTotalPages(response.data.totalPages);
        } catch (error) {
            console.error('Error fetching courses:', error);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchCourses();
    }, [page, status]); // specific deps mostly, query handled by enter or button

    const handleSearch = (e) => {
        e.preventDefault();
        setPage(1);
        fetchCourses();
    };

    const handleDelete = async (id) => {
        if (!window.confirm('Are you sure you want to delete this course?')) return;
        try {
            await api.delete(`/courses/${id}`);
            fetchCourses();
        } catch (error) {
            alert('Failed to delete course');
        }
    };

    const handlePublishToggle = async (course) => {
        try {
            if (course.status === 1) { // Published
                await api.patch(`/courses/${course.id}/unpublish`);
            } else {
                await api.patch(`/courses/${course.id}/publish`);
            }
            fetchCourses();
        } catch (error) {
            alert(error.response?.data?.message || 'Failed to update status');
        }
    };

    return (
        <div>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '2rem' }}>
                <h1>Courses</h1>
                <button className="btn btn-primary" onClick={() => navigate('/courses/new')}>
                    <Plus size={18} />
                    New Course
                </button>
            </div>

            <div className="card glass" style={{ marginBottom: '2rem' }}>
                <form onSubmit={handleSearch} style={{ display: 'flex', gap: '1rem', flexWrap: 'wrap' }}>
                    <div style={{ flex: 1, position: 'relative' }}>
                        <Search size={18} style={{ position: 'absolute', left: '1rem', top: '50%', transform: 'translateY(-50%)', color: 'var(--text-muted)' }} />
                        <input
                            type="text"
                            className="input"
                            style={{ paddingLeft: '2.5rem' }}
                            placeholder="Search courses..."
                            value={query}
                            onChange={(e) => setQuery(e.target.value)}
                        />
                    </div>
                    <select
                        className="input"
                        style={{ width: 'auto' }}
                        value={status}
                        onChange={(e) => setStatus(e.target.value)}
                    >
                        <option value="">All Status</option>
                        <option value="0">Draft</option>
                        <option value="1">Published</option>
                    </select>
                    <button type="submit" className="btn btn-primary">Filter</button>
                </form>
            </div>

            {loading ? (
                <div style={{ textAlign: 'center', padding: '2rem' }}>Loading...</div>
            ) : (
                <div style={{ display: 'grid', gap: '1rem' }}>
                    {courses.map(course => (
                        <div key={course.id} className="card" style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                            <div>
                                <h3 style={{ marginBottom: '0.5rem' }}>{course.title}</h3>
                                <div style={{ display: 'flex', gap: '1rem', fontSize: '0.875rem', color: 'var(--text-muted)' }}>
                                    <span className={`badge ${course.status === 1 ? 'badge-published' : 'badge-draft'}`}>
                                        {course.status === 1 ? 'Published' : 'Draft'}
                                    </span>
                                    <span>Updated: {new Date(course.updatedAt).toLocaleDateString()}</span>
                                </div>
                            </div>
                            <div style={{ display: 'flex', gap: '0.5rem' }}>
                                <button
                                    className="btn"
                                    title={course.status === 1 ? "Unpublish" : "Publish"}
                                    onClick={() => handlePublishToggle(course)}
                                    style={{ color: course.status === 1 ? 'var(--warning)' : 'var(--success)' }}
                                >
                                    {course.status === 1 ? <Lock size={18} /> : <Globe size={18} />}
                                </button>
                                <button className="btn" onClick={() => navigate(`/courses/${course.id}/lessons`)} title="Manage Lessons">
                                    <Eye size={18} />
                                </button>
                                <button className="btn" onClick={() => navigate(`/courses/edit/${course.id}`)} title="Edit">
                                    <Edit size={18} />
                                </button>
                                <button className="btn" onClick={() => handleDelete(course.id)} style={{ color: 'var(--danger)' }} title="Delete">
                                    <Trash size={18} />
                                </button>
                            </div>
                        </div>
                    ))}

                    {courses.length === 0 && (
                        <div style={{ textAlign: 'center', padding: '2rem', color: 'var(--text-muted)' }}>
                            No courses found.
                        </div>
                    )}
                </div>
            )}

            {/* Basic Pagination */}
            <div style={{ display: 'flex', justifyContent: 'center', gap: '1rem', marginTop: '2rem' }}>
                <button
                    className="btn"
                    disabled={page <= 1}
                    onClick={() => setPage(page - 1)}
                    style={{ opacity: page <= 1 ? 0.5 : 1 }}
                >
                    Previous
                </button>
                <span style={{ display: 'flex', alignItems: 'center' }}>Page {page} of {totalPages}</span>
                <button
                    className="btn"
                    disabled={page >= totalPages}
                    onClick={() => setPage(page + 1)}
                    style={{ opacity: page >= totalPages ? 0.5 : 1 }}
                >
                    Next
                </button>
            </div>
        </div>
    );
}
