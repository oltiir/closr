import { useState } from 'react'
import PhoneChat from './PhoneChat.jsx'
import './simulator.css'

const demoCustomers = [
  { name: 'Arta Krasniqi', channel: 'Instagram', handle: '@arta.reads' },
  { name: 'Liridona Berisha', channel: 'Facebook', handle: 'Liridona Berisha' },
  { name: 'Blerim Gashi', channel: 'WhatsApp', handle: '+383 49 000 222' },
  { name: 'blerim_g', channel: 'Instagram', handle: '@blerim_g' },
]

function SimulatorPage() {
  const [customers, setCustomers] = useState(demoCustomers)
  const [selected, setSelected] = useState(demoCustomers[0])
  const [channel, setChannel] = useState('Instagram')
  const [handle, setHandle] = useState('')

  function addCustomer(event) {
    event.preventDefault()
    const name = handle.trim()
    const existing = customers.find((c) => c.channel === channel && c.handle === name)
    const customer = existing ?? { name, channel, handle: name }

    if (!existing) setCustomers([...customers, customer])
    setSelected(customer)
    setHandle('')
  }

  return (
    <div className="simulator">
      <section className="settings">
        <h1>Customer simulator</h1>
        <p className="muted">
          Plays the customer in the demo. Messages go through the simulator channel, the same way a real chat
          would.
        </p>

        <h3>Write as</h3>
        {customers.map((customer) => (
          <button
            key={customer.channel + customer.handle}
            className={`person ${customer === selected ? 'person-active' : ''}`}
            onClick={() => setSelected(customer)}
          >
            <strong>{customer.name}</strong>
            <span className="muted small">
              {customer.channel} · {customer.handle}
            </span>
          </button>
        ))}

        <h3>A new customer</h3>
        <form onSubmit={addCustomer}>
          <select
            className="field"
            aria-label="Channel"
            value={channel}
            onChange={(event) => setChannel(event.target.value)}
          >
            <option>Instagram</option>
            <option>Facebook</option>
            <option>WhatsApp</option>
          </select>
          <input
            className="field"
            aria-label="Handle"
            placeholder="Handle or phone number"
            value={handle}
            onChange={(event) => setHandle(event.target.value)}
          />
          <button className="btn" disabled={!handle.trim()}>
            Write as this customer
          </button>
        </form>
      </section>

      <PhoneChat key={selected.channel + selected.handle} customer={selected} />
    </div>
  )
}

export default SimulatorPage
