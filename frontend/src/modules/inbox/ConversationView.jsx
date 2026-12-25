import { useEffect, useRef, useState } from 'react'
import { api } from '../../api.js'
import { usePolling } from '../../usePolling.js'
import StatusBanner from './StatusBanner.jsx'
import { accountOf, formatTime, nameOf, statuses } from './labels.js'

const hints = {
  WaitingForAgent: 'Sending a reply takes the conversation.',
  WithAssistant: 'Sending a reply takes the conversation from the assistant.',
  WithAgent: 'The assistant stays quiet while an agent has the conversation.',
}

function ConversationView({ id, onChange }) {
  const { data, error, reload } = usePolling(`/conversations/${id}`)
  const [text, setText] = useState('')
  const [busy, setBusy] = useState(false)
  const [actionError, setActionError] = useState('')
  const bottom = useRef(null)

  // Shko te mesazhi i fundit
  const count = data?.messages.length
  useEffect(() => {
    bottom.current?.scrollIntoView()
  }, [count])

  async function run(action, body) {
    setBusy(true)
    setActionError('')
    try {
      await api(`/conversations/${id}/${action}`, { method: 'POST', body })
      if (action === 'reply') setText('')
    } catch (err) {
      setActionError(err.message)
    }
    await Promise.all([reload(), onChange()])
    setBusy(false)
  }

  function sendReply(event) {
    event.preventDefault()
    if (busy || !text.trim()) return
    run('reply', { text: text.trim() })
  }

  // Enter dergon, Shift+Enter hap rresht te ri
  function handleKeyDown(event) {
    if (event.key === 'Enter' && !event.shiftKey) sendReply(event)
  }

  if (!data) {
    return <section className="chat">{error && <p className="error">{error.message}</p>}</section>
  }

  const { summary: chat, messages } = data
  const canTake = chat.status === 'WaitingForAgent' || chat.status === 'WithAssistant'
  const canResolve = chat.status === 'WaitingForAgent' || chat.status === 'WithAgent'

  return (
    <section className="chat">
      <header>
        <div>
          <h2>{nameOf(chat)}</h2>
          <span className="muted">{accountOf(chat)}</span>
        </div>
        <span className={`badge ${statuses[chat.status].badge}`}>{statuses[chat.status].text}</span>
        {canResolve && (
          <button className="btn" disabled={busy} onClick={() => run('resolve')}>
            Resolve
          </button>
        )}
        {canTake && (
          <button className="btn btn-primary" disabled={busy} onClick={() => run('take')}>
            Take conversation
          </button>
        )}
      </header>

      <StatusBanner chat={chat} />

      <div className="messages">
        {messages.map((message) => (
          <div key={message.id} className={`message message-${message.sender.toLowerCase()}`}>
            <p>{message.text}</p>
            <span className="muted small">
              {message.sender !== 'Customer' && `${message.sender} · `}
              {formatTime(message.sentAt)}
            </span>
          </div>
        ))}
        <div ref={bottom} />
      </div>

      {(actionError || error) && <p className="error">{actionError || error.message}</p>}

      {chat.status === 'Resolved' ? (
        <p className="reply muted">This conversation is resolved. You can still read it.</p>
      ) : (
        <form className="reply" onSubmit={sendReply}>
          <label className="muted small" htmlFor="reply">
            Reply on {chat.channel} as Kapitulli
          </label>
          <textarea
            id="reply"
            rows="2"
            placeholder="Write a reply…"
            value={text}
            onChange={(event) => setText(event.target.value)}
            onKeyDown={handleKeyDown}
          />
          <div className="reply-bottom">
            <span className="muted small">{hints[chat.status]}</span>
            <button className="btn btn-primary" disabled={busy || !text.trim()}>
              Send
            </button>
          </div>
        </form>
      )}
    </section>
  )
}

export default ConversationView
