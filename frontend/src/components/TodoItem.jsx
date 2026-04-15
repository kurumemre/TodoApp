import { useState } from 'react'
import styles from './TodoItem.module.css'

export default function TodoItem({ todo, onToggle, onDelete, onUpdate }) {
  const [editing, setEditing] = useState(false)
  const [title, setTitle] = useState(todo.title)
  const [description, setDescription] = useState(todo.description || '')

  async function handleSave() {
    if (!title.trim()) return
    await onUpdate(todo.id, {
      title: title.trim(),
      description: description.trim() || null,
      isCompleted: todo.isCompleted,
    })
    setEditing(false)
  }

  function handleCancel() {
    setTitle(todo.title)
    setDescription(todo.description || '')
    setEditing(false)
  }

  if (editing) {
    return (
      <div className={styles.item}>
        <input
          className={styles.editInput}
          value={title}
          onChange={(e) => setTitle(e.target.value)}
          autoFocus
        />
        <input
          className={styles.editInput}
          value={description}
          onChange={(e) => setDescription(e.target.value)}
          placeholder="Açıklama"
        />
        <div className={styles.editActions}>
          <button className={styles.btnSave} onClick={handleSave}>Kaydet</button>
          <button className={styles.btnCancel} onClick={handleCancel}>Vazgeç</button>
        </div>
      </div>
    )
  }

  return (
    <div className={`${styles.item} ${todo.isCompleted ? styles.completed : ''}`}>
      <input
        type="checkbox"
        checked={todo.isCompleted}
        onChange={() => onToggle(todo)}
        className={styles.checkbox}
      />
      <div className={styles.body}>
        <span className={styles.title}>{todo.title}</span>
        {todo.description && (
          <span className={styles.desc}>{todo.description}</span>
        )}
      </div>
      <div className={styles.actions}>
        <button className={styles.btnEdit} onClick={() => setEditing(true)}>Düzenle</button>
        <button className={styles.btnDelete} onClick={() => onDelete(todo.id)}>Sil</button>
      </div>
    </div>
  )
}
