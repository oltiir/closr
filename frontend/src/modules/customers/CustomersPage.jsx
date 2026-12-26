import { useState } from 'react'
import { api } from '../../api.js'
import { usePolling } from '../../usePolling.js'
import CustomerOrders from './CustomerOrders.jsx'
import './customers.css'

function Contact({ customer }) {
  return (
    <div>
      <h3>{customer.name}</h3>
      <p className="muted">{customer.phone || 'No phone'}</p>
      <p className="muted">{customer.email || 'No email'}</p>
    </div>
  )
}

function Suggestion({ suggestion, onDone }) {
  const [error, setError] = useState(null)

  async function send(action) {
    try {
      await api(`/merge-suggestions/${suggestion.id}/${action}`, { method: 'POST' })
      onDone(action === 'confirm' ? suggestion.customer.id : null)
    } catch (e) {
      setError(e.message)
    }
  }

  return (
    <section className="card">
      <span className="badge badge-amber">Same {suggestion.matchedOn}: possibly one person</span>
      <div className="compare">
        <Contact customer={suggestion.customer} />
        <Contact customer={suggestion.duplicate} />
      </div>
      {error && <p className="error">{error}</p>}
      <div className="actions">
        <button className="btn btn-primary" onClick={() => send('confirm')}>
          Merge profiles
        </button>
        <button className="btn" onClick={() => send('reject')}>
          Different people
        </button>
      </div>
    </section>
  )
}

function ContactForm({ customer, onSaved }) {
  const [phone, setPhone] = useState(customer.phone ?? '')
  const [email, setEmail] = useState(customer.email ?? '')
  const [message, setMessage] = useState(null)

  async function save(event) {
    event.preventDefault()
    try {
      await api(`/customers/${customer.id}/contact`, { method: 'PUT', body: { phone, email } })
      setMessage('Saved.')
      onSaved()
    } catch (e) {
      setMessage(e.message)
    }
  }

  return (
    <form className="card" onSubmit={save}>
      <h2>Contact</h2>
      <label>
        Phone
        <input
          className="field"
          type="tel"
          pattern="\+?[\d ]{8,15}"
          title="Only numbers, for example 044 123 456"
          value={phone}
          onChange={(e) => setPhone(e.target.value)}
        />
      </label>
      <label>
        Email
        <input className="field" type="email" value={email} onChange={(e) => setEmail(e.target.value)} />
      </label>
      <div className="actions">
        <button className="btn btn-primary">Save</button>
      </div>
      {message && <p className="muted">{message}</p>}
    </form>
  )
}

function Profile({ id, onSaved }) {
  const { data, error, reload } = usePolling(`/customers/${id}`)

  if (error) return <p className="error">{error.message}</p>
  if (!data) return <p className="muted">Loading…</p>

  function saved() {
    reload()
    onSaved()
  }

  return (
    <>
      <section className="card">
        <h1>{data.customer.name}</h1>
        {data.customer.isRisky && <span className="badge badge-red">Risk: refused a parcel</span>}
        <h2>Accounts</h2>
        {data.identities.map((identity) => (
          <p key={identity.channel + identity.handle}>
            {identity.channel} · {identity.handle}
          </p>
        ))}
        {data.riskFlags.map((flag) => (
          <p key={flag.orderNumber} className="error">
            {flag.reason} · {new Date(flag.createdAt).toLocaleDateString()}
          </p>
        ))}
      </section>
      <CustomerOrders customerId={data.customer.id} />
      <ContactForm customer={data.customer} onSaved={saved} />
    </>
  )
}

function CustomersPage() {
  const [search, setSearch] = useState('')
  const [selectedId, setSelectedId] = useState(null)
  const customers = usePolling(`/customers?search=${encodeURIComponent(search)}`)
  const suggestions = usePolling('/merge-suggestions')

  function reloadAll() {
    customers.reload()
    suggestions.reload()
  }

  function done(keptId) {
    if (keptId) setSelectedId(keptId)
    reloadAll()
  }

  return (
    <div className="customers">
      <aside className="customers-list">
        <h1>Customers</h1>
        <input className="field" placeholder="Search" value={search} onChange={(e) => setSearch(e.target.value)} />
        {customers.error && <p className="error">{customers.error.message}</p>}
        {customers.data?.length === 0 && <p className="muted">No customers found.</p>}
        {customers.data?.map((customer) => (
          <button
            key={customer.id}
            className={`customers-item ${customer.id === selectedId ? 'selected' : ''}`}
            onClick={() => setSelectedId(customer.id)}
          >
            <span>{customer.name}</span>
            {customer.isRisky && <span className="badge badge-red">Risk</span>}
          </button>
        ))}
      </aside>
      <div className="customers-main">
        {suggestions.data?.map((suggestion) => (
          <Suggestion key={suggestion.id} suggestion={suggestion} onDone={done} />
        ))}
        {selectedId ? (
          <Profile key={selectedId} id={selectedId} onSaved={reloadAll} />
        ) : (
          <p className="muted">Choose a customer from the list.</p>
        )}
      </div>
    </div>
  )
}

export default CustomersPage