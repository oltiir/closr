import { useState } from 'react'
import { api } from './api.js'
import './login.css'

function LoginPage({ onSignIn }) {
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')

  async function submit(event) {
    event.preventDefault()
    setBusy(true)
    setError('')
    try {
      onSignIn(await api('/auth/login', { method: 'POST', body: { email, password } }))
    } catch (err) {
      setError(
        err.status === 401
          ? "That email and password don't match. Check them and try again."
          : 'Closr is not answering. Check that the API is running and try again.',
      )
      setBusy(false)
    }
  }

  return (
    <main className="login">
      <form onSubmit={submit}>
        <div className="logo">C</div>
        <div>
          <h1>Sign in to Closr</h1>
          <p className="muted">Kapitulli manga shop</p>
        </div>

        {error && (
          <p className="error" role="alert">
            {error}
          </p>
        )}

        <label>
          Email
          <input
            className="field"
            type="email"
            autoComplete="username"
            required
            value={email}
            onChange={(event) => setEmail(event.target.value)}
          />
        </label>
        <label>
          Password
          <input
            className="field"
            type="password"
            autoComplete="current-password"
            required
            value={password}
            onChange={(event) => setPassword(event.target.value)}
          />
        </label>

        <button className="btn btn-primary" disabled={busy}>
          Sign in
        </button>
        <p className="muted small">For the shop&apos;s agents. The owner creates each account.</p>
      </form>
    </main>
  )
}

export default LoginPage
