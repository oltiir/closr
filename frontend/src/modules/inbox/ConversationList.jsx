import { useState } from 'react'
import Avatar from './Avatar.jsx'
import { accountOf, formatTime, nameOf, reasons, statuses } from './labels.js'

function badgeText(chat) {
  if (chat.status === 'WithAssistant') return `With assistant · ${chat.assistantReplies} of 3`
  if (chat.status === 'Resolved' || !chat.handOffReason) return statuses[chat.status].text
  return `${statuses[chat.status].filter} · ${reasons[chat.handOffReason]}`
}

function ConversationList({ chats, error, selectedId, onSelect }) {
  const [filter, setFilter] = useState('')
  const shown = chats.filter((chat) => !filter || chat.status === filter)
  const filters = [['', 'All'], ...Object.entries(statuses).map(([status, label]) => [status, label.filter])]

  return (
    <section className="chat-list">
      <header>
        <h1>Inbox</h1>
        <span className="muted">Kapitulli manga shop</span>
      </header>

      <div className="chips">
        {filters.map(([status, label]) => (
          <button
            key={label}
            className={`chip ${filter === status ? 'chip-active' : ''}`}
            onClick={() => setFilter(status)}
          >
            {label} {chats.filter((chat) => !status || chat.status === status).length}
          </button>
        ))}
      </div>

      {error && <p className="error">{error.message}</p>}
      {!error && shown.length === 0 && <p className="empty muted">No conversations here.</p>}

      {shown.map((chat) => (
        <button
          key={chat.id}
          className={`chat-row ${chat.id === selectedId ? 'chat-row-active' : ''}`}
          onClick={() => onSelect(chat.id)}
        >
          <Avatar name={nameOf(chat)} />
          <div className="chat-row-text">
            <div className="chat-row-top">
              <strong>{nameOf(chat)}</strong>
              <span className="muted small">{formatTime(chat.lastMessageAt)}</span>
            </div>
            <div className="muted small">{accountOf(chat)}</div>
            <div className="last-message">{chat.lastMessageText}</div>
            <div className="chat-row-badges">
              <span className={`badge ${statuses[chat.status].badge}`}>{badgeText(chat)}</span>
              {chat.customerIsRisky && <span className="badge badge-red">Refused before</span>}
            </div>
          </div>
        </button>
      ))}
    </section>
  )
}

export default ConversationList
