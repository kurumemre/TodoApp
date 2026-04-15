import { useState } from 'react'
import styles from './TodoForm.module.css'

export default function TodoForm({ onAdd }) {
  const [title, setTitle] = useState('')
  const [description, setDescription] = useState('')
  const [loading, setLoading] = useState(false)

  async function handleSubmit(e) {
    e.preventDefault()
    if (!title.trim()) return

    setLoading(true)
    try {
      await onAdd({ title: title.trim(), description: description.trim() || null })
      setTitle('')
      setDescription('')
    } finally {
      setLoading(false)
    }
  }

  return (
    <form onSubmit={handleSubmit} className={styles.form}>
      <input
        type="text"
        placeholder="Görev başlığı"
        value={title}
        onChange={(e) => setTitle(e.target.value)}
        className={styles.input}
        maxLength={200}
        required
      />
      <input
        type="text"
        placeholder="Açıklama (isteğe bağlı)"
        value={description}
        onChange={(e) => setDescription(e.target.value)}
        className={styles.input}
      />
      <button type="submit" disabled={loading || !title.trim()} className={styles.btn}>
        {loading ? 'Ekleniyor...' : 'Ekle'}
      </button>
    </form>
  )
}
