import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import api from '../api/axios';
import { Plus, ArrowLeft, Trash, Edit, ArrowUp, ArrowDown, Save } from 'lucide-react';

export default function LessonsPage() {
    const { id } = useParams();
    const navigate = useNavigate();
    const [course, setCourse] = useState(null);
    const [lessons, setLessons] = useState([]);
    const [loading, setLoading] = useState(true);

    // Form state
    const [editingId, setEditingId] = useState(null); // null = create mode
    const [formVisible, setFormVisible] = useState(false);
    const [formData, setFormData] = useState({ title: '', order: 0 });

    const fetchData = async () => {
        try {
            const [courseRes, lessonsRes] = await Promise.all([
                api.get(`/courses/${id}`),
                api.get(`/lessons/course/${id}`)
            ]);
            setCourse(courseRes.data);
            setLessons(lessonsRes.data);
        } catch (error) {
            console.error(error);
            alert('Failed to load data');
            navigate('/');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchData();
    }, [id, navigate]);

    const handleDelete = async (lessonId) => {
        if (!window.confirm('Delete this lesson?')) return;
        try {
            await api.delete(`/lessons/${lessonId}`);
            fetchData();
        } catch (error) {
            alert('Failed to delete lesson');
        }
    };

    const handleReorder = async (lessonId, currentOrder, direction) => {
        // direction: -1 for up, 1 for down
        const newOrder = currentOrder + direction;
        if (newOrder < 1) return; // Can't go below 1

        // Optimistic UI? No, safest to wait for API
        try {
            // Find if there is a lesson at newOrder (though logic is shift based)
            // Backend handles insertion at index. 
            // If we want to swap, we might simply swap orders of two items if they are adjacent.
            // But backend `ReorderAsync(id, newOrder)` does re-indexing.
            // So passing standard index (1-based) is fine.

            // Wait, if I have orders 1, 2, 3 and I move 3 to 2.
            // Calling reorder(idOf3, 2).

            await api.patch(`/lessons/${lessonId}/reorder?newOrder=${newOrder}`);
            fetchData();
        } catch (error) {
            alert(error.response?.data?.message || 'Failed to reorder');
        }
    };

    const openForm = (lesson = null) => {
        if (lesson) {
            setEditingId(lesson.id);
            setFormData({ title: lesson.title, order: lesson.order });
        } else {
            setEditingId(null);
            // Default order: max + 1
            const maxOrder = lessons.length > 0 ? Math.max(...lessons.map(l => l.order)) : 0;
            setFormData({ title: '', order: maxOrder + 1 });
        }
        setFormVisible(true);
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        try {
            if (editingId) {
                await api.put(`/lessons/${editingId}`, { title: formData.title });
            } else {
                await api.post('/lessons', {
                    courseId: id,
                    title: formData.title,
                    order: parseInt(formData.order)
                });
            }
            setFormVisible(false);
            fetchData();
        } catch (error) {
            alert(error.response?.data?.message || 'Failed to save lesson');
        }
    };

    if (loading) return <div>Loading...</div>;

    return (
        <div>
            <div style={{ marginBottom: '2rem', display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                <div>
                    <button
                        onClick={() => navigate('/')}
                        className="btn"
                        style={{ paddingLeft: 0, color: 'var(--text-muted)', marginBottom: '0.5rem' }}
                    >
                        <ArrowLeft size={18} />
                        Back to Courses
                    </button>
                    <h1>Lessons: {course?.title}</h1>
                </div>
                {!formVisible && (
                    <button className="btn btn-primary" onClick={() => openForm()}>
                        <Plus size={18} />
                        Add Lesson
                    </button>
                )}
            </div>

            <div style={{ display: 'grid', gridTemplateColumns: formVisible ? '2fr 1fr' : '1fr', gap: '2rem' }}>
                {/* List */}
                <div style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
                    {lessons.length === 0 && !formVisible && (
                        <div className="card" style={{ textAlign: 'center', color: 'var(--text-muted)' }}>
                            No lessons yet. Add one to publish this course.
                        </div>
                    )}

                    {lessons.map((lesson, index) => (
                        <div key={lesson.id} className="card" style={{ display: 'flex', alignItems: 'center', gap: '1rem', padding: '1rem' }}>
                            <div style={{ display: 'flex', flexDirection: 'column', gap: '0.25rem' }}>
                                <button
                                    className="btn"
                                    style={{ padding: '0.25rem', color: index === 0 ? 'var(--text-muted)' : 'var(--text-main)' }}
                                    disabled={index === 0}
                                    onClick={() => handleReorder(lesson.id, lesson.order, -1)}
                                >
                                    <ArrowUp size={16} />
                                </button>
                                <div style={{ textAlign: 'center', fontWeight: 'bold', width: '2rem' }}>{lesson.order}</div>
                                <button
                                    className="btn"
                                    style={{ padding: '0.25rem', color: index === lessons.length - 1 ? 'var(--text-muted)' : 'var(--text-main)' }}
                                    disabled={index === lessons.length - 1}
                                    onClick={() => handleReorder(lesson.id, lesson.order, 1)}
                                >
                                    <ArrowDown size={16} />
                                </button>
                            </div>

                            <div style={{ flex: 1 }}>
                                <h3 style={{ fontSize: '1.1rem' }}>{lesson.title}</h3>
                                <div style={{ fontSize: '0.8rem', color: 'var(--text-muted)' }}>
                                    Created: {new Date(lesson.createdAt).toLocaleDateString()}
                                </div>
                            </div>

                            <div style={{ display: 'flex', gap: '0.5rem' }}>
                                <button className="btn" onClick={() => openForm(lesson)}>
                                    <Edit size={18} />
                                </button>
                                <button className="btn" onClick={() => handleDelete(lesson.id)} style={{ color: 'var(--danger)' }}>
                                    <Trash size={18} />
                                </button>
                            </div>
                        </div>
                    ))}
                </div>

                {/* Form Sidebar */}
                {formVisible && (
                    <div className="card glass" style={{ height: 'fit-content', position: 'sticky', top: '2rem' }}>
                        <h3 style={{ marginBottom: '1rem' }}>{editingId ? 'Edit Lesson' : 'New Lesson'}</h3>
                        <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
                            <div>
                                <label style={{ display: 'block', marginBottom: '0.5rem' }}>Title</label>
                                <input
                                    type="text"
                                    className="input"
                                    value={formData.title}
                                    onChange={(e) => setFormData({ ...formData, title: e.target.value })}
                                    required
                                />
                            </div>

                            {!editingId && (
                                <div>
                                    <label style={{ display: 'block', marginBottom: '0.5rem' }}>Order</label>
                                    <input
                                        type="number"
                                        className="input"
                                        value={formData.order}
                                        onChange={(e) => setFormData({ ...formData, order: e.target.value })}
                                        required
                                        readOnly // Auto-calculated usually, but let's allow edit if needed? 
                                    // Actually logic says "CreateLesson_WithDuplicateOrder_ShouldFail", 
                                    // so user *could* enter duplicate. But UI pre-fills safe value.
                                    />
                                </div>
                            )}

                            <div style={{ display: 'flex', gap: '0.5rem', marginTop: '1rem' }}>
                                <button type="button" className="btn" style={{ flex: 1 }} onClick={() => setFormVisible(false)}>
                                    Cancel
                                </button>
                                <button type="submit" className="btn btn-primary" style={{ flex: 1 }}>
                                    <Save size={18} />
                                    Save
                                </button>
                            </div>
                        </form>
                    </div>
                )}
            </div>
        </div>
    );
}
