import { useEffect, useState } from 'react'
import { api } from './api'
import TodoForm from './components/TodoForm'
import TodoItem from './components/TodoItem'
import styles from './App.module.css'

const FILTERS = [
  { key: 'all', label: 'Tümü' },
  { key: 'active', label: 'Aktif' },
  { key: 'completed', label: 'Tamamlanan' },
]

export default function App() {
  const [todos, setTodos] = useState([])
  const [filter, setFilter] = useState('all')
  const [error, setError] = useState(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    api.getAll()
      .then(setTodos)
      .catch(() => setError('API\'ye bağlanılamadı. Backend çalışıyor mu?'))
      .finally(() => setLoading(false))
  }, [])

  async function handleAdd(data) {
    const newTodo = await api.create(data)
    setTodos((prev) => [newTodo, ...prev])
  }

  async function handleToggle(todo) {
    const updated = await api.update(todo.id, {
      title: todo.title,
      description: todo.description,
      isCompleted: !todo.isCompleted,
    })
    setTodos((prev) => prev.map((t) => (t.id === updated.id ? updated : t)))
  }

  async function handleUpdate(id, data) {
    const updated = await api.update(id, data)
    setTodos((prev) => prev.map((t) => (t.id === updated.id ? updated : t)))
  }

  async function handleDelete(id) {
    await api.remove(id)
    setTodos((prev) => prev.filter((t) => t.id !== id))
  }

  const filtered = todos.filter((t) => {
    if (filter === 'active') return !t.isCompleted
    if (filter === 'completed') return t.isCompleted
    return true
  })

  return (
    <div className={styles.container}>
      <h1 className={styles.title}>Görev Yöneticisi</h1>

      <TodoForm onAdd={handleAdd} />

      <div className={styles.filters}>
        {FILTERS.map((f) => (
          <button
            key={f.key}
            onClick={() => setFilter(f.key)}
            className={`${styles.filterBtn} ${filter === f.key ? styles.active : ''}`}
          >
            {f.label}
          </button>
        ))}
      </div>

      {loading && <p className={styles.info}>Yükleniyor...</p>}
      {error && <p className={styles.error}>{error}</p>}

      {!loading && !error && (
        <div className={styles.list}>
          {filtered.length === 0 ? (
            <p className={styles.info}>Görev bulunamadı.</p>
          ) : (
            filtered.map((todo) => (
              <TodoItem
                key={todo.id}
                todo={todo}
                onToggle={handleToggle}
                onDelete={handleDelete}
                onUpdate={handleUpdate}
              />
            ))
          )}
        </div>
      )}
    </div>
  )
}
