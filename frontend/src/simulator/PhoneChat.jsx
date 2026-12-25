import { useEffect, useRef, useState } from 'react'
import { api } from '../api.js'
import { usePolling } from '../usePolling.js'

const quickMessages = [
  { label: 'Ask a price', text: 'Sa kushton Naruto 1?' },
  { label: 'Ask about stock', text: 'A e keni One Piece 3?' },
  { label: "Where's my order?", text: 'Ku është porosia ime?' },
  { label: 'Ask for a person', text: 'Dua të flas me një njeri.' },
  { label: 'Complain', text: 'Kam një ankesë, porosia nuk ka ardhur.' },
]

function PhoneChat({ customer }) {
  const { channel, handle } = customer
  const { data, error, reload } = usePolling(
    `/simulator/conversation?channel=${channel}&handle=${encodeURIComponent(handle)}`,
  )
  const [text, setText] = useState('')
  const [busy, setBusy] = useState(false)
  const [sendError, setSendError] = useState('')
  const bottom = useRef(null)

  const messages = data?.messages ?? []
  const noReply = messages.at(-1)?.sender === 'Customer'
  // 404 do te thote qe klienti s'ka shkruar ende
  const loadError = error && error.status !== 404 ? error.message : ''

  useEffect(() => {
    bottom.current?.scrollIntoView()
  }, [messages.length])

  async function send(event) {
    event.preventDefault()
    setBusy(true)
    setSendError('')
    try {
      await api('/simulator/messages', { method: 'POST', body: { channel, handle, text } })
      setText('')
    } catch (err) {
      setSendError(err.message)
    }
    await reload()
    setBusy(false)
  }

  return (
    <section className="stage">
      <div className="phone">
        <header>
          <div className="phone-logo">K</div>
          <div>
            <h3>Kapitulli</h3>
            <span className="muted small">
              Simulated {channel} · you are {handle}
            </span>
          </div>
        </header>

        <div className="phone-messages">
          {error?.status === 404 && <p className="phone-note">No messages yet.</p>}
          {messages.map((message) => (
            <p key={message.id} className={message.sender === 'Customer' ? 'bubble bubble-mine' : 'bubble'}>
              {message.text}
            </p>
          ))}
          {noReply && <p className="phone-note">No reply yet. The shop's agents can see this chat.</p>}
          <div ref={bottom} />
        </div>

        {(sendError || loadError) && <p className="error">{sendError || loadError}</p>}

        <form onSubmit={send}>
          <input
            aria-label="Message"
            placeholder="Shkruaj një mesazh…"
            value={text}
            onChange={(event) => setText(event.target.value)}
          />
          <button aria-label="Send" disabled={busy || !text.trim()}>
            <svg viewBox="0 0 24 24">
              <path d="M22 2 11 13M22 2l-7 20-4-9-9-4 20-7z" />
            </svg>
          </button>
        </form>
      </div>

      <div className="quick">
        <h3>Quick messages</h3>
        {quickMessages.map((quick) => (
          <button key={quick.label} className="chip" onClick={() => setText(quick.text)}>
            {quick.label}
          </button>
        ))}
        <p className="muted small">Each fills the message box with a sample in Albanian.</p>
      </div>
    </section>
  )
}

export default PhoneChat
