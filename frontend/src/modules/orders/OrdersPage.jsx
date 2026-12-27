import { useState } from 'react'
import { usePolling } from '../../usePolling.js'
import RefuseOrderDialog from './RefuseOrderDialog.jsx'
import { euro, handToCourier, orderStatuses, recordDelivery } from './ordersApi.js'
import './orders.css'

const notes = {
  Confirmed: (sum) => `Stock already taken · ${euro(sum)}`,
  WithCourier: (sum) => `${euro(sum)} to collect`,
  Delivered: (sum) => `Paid in cash · ${euro(sum)}`,
  Refused: () => 'Stock returned · customer flagged',
}

function formatDate(value) {
  return new Date(value).toLocaleString('en-GB', {
    day: 'numeric',
    month: 'short',
    hour: '2-digit',
    minute: '2-digit',
  })
}

function volumesOf(order) {
  return order.items
    .map((item) => `${item.series} vol. ${item.volume}${item.quantity > 1 ? ` × ${item.quantity}` : ''}`)
    .join(', ')
}

function matches(order, name, search) {
  const text = `#${order.number} ${name} ${volumesOf(order)} ${order.address} ${order.phone}`
  return text.toLowerCase().includes(search.trim().toLowerCase())
}

function OrdersPage() {
  const { data, error, reload } = usePolling('/orders')
  const customers = usePolling('/customers').data ?? []
  const [filter, setFilter] = useState('')
  const [search, setSearch] = useState('')
  const [refusing, setRefusing] = useState(null)
  const [busyId, setBusyId] = useState(null)
  const [actionError, setActionError] = useState('')

  const orders = data ?? []
  const nameOf = (order) => customers.find((c) => c.id === order.customerId)?.name ?? ''
  const shown = orders.filter(
    (order) => (!filter || order.status === filter) && matches(order, nameOf(order), search),
  )
  const withStatus = (status) => orders.filter((order) => !status || order.status === status)
  const filters = [['', 'All'], ...Object.entries(orderStatuses).map(([status, { text }]) => [status, text])]

  async function run(order, action) {
    setBusyId(order.id)
    setActionError('')
    try {
      await action()
    } catch (err) {
      setActionError(`Order #${order.number}: ${err.message}`)
    }
    await reload()
    setBusyId(null)
  }

  async function refuse(order) {
    await run(order, () => recordDelivery(order.id, 'Refused'))
    setRefusing(null)
  }

  return (
    <div className="page orders-page">
      <header className="orders-header">
        <div>
          <h1>Orders</h1>
          <p className="muted">Every order made in a chat. All are cash on delivery.</p>
        </div>
        <input
          className="field"
          type="search"
          aria-label="Search orders"
          placeholder="Search order, customer or address"
          value={search}
          onChange={(event) => setSearch(event.target.value)}
        />
      </header>

      <div className="order-cards">
        {Object.entries(orderStatuses).map(([status, { text, badge }]) => {
          const list = withStatus(status)
          return (
            <section key={status} className="order-card">
              <span className={`badge ${badge}`}>{text}</span>
              <strong>{data ? list.length : '…'}</strong>
              <span className="muted small">{notes[status](list.reduce((sum, o) => sum + o.total, 0))}</span>
            </section>
          )
        })}
      </div>

      <div className="orders-chips">
        {filters.map(([status, label]) => (
          <button
            key={label}
            className={`chip ${filter === status ? 'chip-active' : ''}`}
            aria-pressed={filter === status}
            onClick={() => setFilter(status)}
          >
            {label} {withStatus(status).length}
          </button>
        ))}
      </div>

      {(actionError || error) && (
        <p className="error" role="alert">
          {actionError || error.message}
        </p>
      )}

      <div className="table-box">
        <table className="table">
          <thead>
            <tr>
              <th>Order</th>
              <th>Customer</th>
              <th>Deliver to</th>
              <th>Volumes</th>
              <th className="number">Total</th>
              <th>Status</th>
              <th className="number">Next step</th>
            </tr>
          </thead>
          <tbody>
            {shown.map((order) => (
              <tr key={order.id}>
                <td>
                  <strong>#{order.number}</strong>
                  <div className="muted small">{formatDate(order.createdAt)}</div>
                </td>
                <td>{nameOf(order)}</td>
                <td>
                  {order.address}
                  <div className="muted small">{order.phone}</div>
                </td>
                <td>{volumesOf(order)}</td>
                <td className="number">
                  <strong>{euro(order.total)}</strong>
                </td>
                <td>
                  <span className={`badge ${orderStatuses[order.status].badge}`}>
                    {orderStatuses[order.status].text}
                  </span>
                </td>
                <td>
                  <div className="next-step">
                    <NextStep
                      order={order}
                      busy={busyId !== null}
                      onHandOver={() => run(order, () => handToCourier(order.id))}
                      onDelivered={() => run(order, () => recordDelivery(order.id, 'Delivered'))}
                      onRefused={() => setRefusing(order)}
                    />
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
        {data && shown.length === 0 && <p className="table-empty muted">No orders here.</p>}
      </div>

      <p className="muted small">
        Orders are created in the inbox, inside the chat. An order only moves forward: Confirmed, then With
        courier, then Delivered or Refused.
      </p>

      {refusing && (
        <RefuseOrderDialog
          order={refusing}
          busy={busyId !== null}
          onCancel={() => setRefusing(null)}
          onConfirm={() => refuse(refusing)}
        />
      )}
    </div>
  )
}

function NextStep({ order, busy, onHandOver, onDelivered, onRefused }) {
  if (order.status === 'Confirmed') {
    return (
      <button className="btn btn-primary" disabled={busy} onClick={onHandOver}>
        Hand to courier
      </button>
    )
  }

  if (order.status === 'WithCourier') {
    return (
      <>
        <button className="btn" disabled={busy} onClick={onDelivered}>
          Delivered
        </button>
        <button className="btn btn-refuse" disabled={busy} onClick={onRefused}>
          Refused
        </button>
      </>
    )
  }

  return <span className="muted">{order.status === 'Refused' ? 'Stock returned' : 'Done'}</span>
}

export default OrdersPage
