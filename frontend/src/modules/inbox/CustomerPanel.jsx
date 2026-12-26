import { useState } from 'react'
import { api } from '../../api.js'
import { usePolling } from '../../usePolling.js'
import NewOrderForm from '../orders/NewOrderForm.jsx'
import Avatar from './Avatar.jsx'
import { nameOf } from './labels.js'

const orderStatuses = {
  Confirmed: { text: 'Confirmed', badge: 'badge-teal' },
  WithCourier: { text: 'With courier', badge: 'badge-violet' },
  Delivered: { text: 'Delivered', badge: 'badge-plain' },
  Refused: { text: 'Refused', badge: 'badge-red' },
}

function euro(amount) {
  return `€${amount.toFixed(2)}`
}

function CustomerPanel({ chat }) {
  const { data: orders, error, reload } = usePolling(`/orders?customerId=${chat.customerId}`)
  const [sendError, setSendError] = useState('')

  // Klienti merr mesazh per porosine
  async function tellCustomer(order) {
    setSendError('')
    reload()
    const text = `Porosia #${order.number} u krijua. Paguani ${order.total.toFixed(2)} € kur ta merrni.`
    try {
      await api(`/conversations/${chat.id}/reply`, { method: 'POST', body: { text } })
    } catch (err) {
      setSendError(`The order is saved, but the customer got no message. ${err.message}`)
    }
  }

  return (
    <aside className="customer">
      <section>
        <div className="customer-name">
          <Avatar name={nameOf(chat)} />
          <h3>{nameOf(chat)}</h3>
        </div>
        {chat.customerIsRisky && (
          <div className="banner banner-red">
            <strong>Refused a parcel before.</strong> A warning, not a block. Check the address and phone
            before you send.
          </div>
        )}
        <dl>
          <dt>Channel</dt>
          <dd>{chat.channel}</dd>
          <dt>Handle</dt>
          <dd>{chat.handle}</dd>
          <dt>Orders</dt>
          <dd>{orders ? orders.length : '…'}</dd>
        </dl>
      </section>

      <NewOrderForm customerId={chat.customerId} isRisky={chat.customerIsRisky} onCreated={tellCustomer} />

      {sendError && <p className="error">{sendError}</p>}
      {error && <p className="error">{error.message}</p>}
      {orders?.length === 0 && <p className="muted no-orders">No orders yet.</p>}

      {orders?.map((order) => (
        <section key={order.id}>
          <div className="order-line">
            <h3>Order #{order.number}</h3>
            <span className={`badge ${orderStatuses[order.status].badge}`}>
              {orderStatuses[order.status].text}
            </span>
          </div>
          {order.items.map((item) => (
            <div key={item.productId} className="order-line">
              <span>
                {item.series} · vol. {item.volume} × {item.quantity}
              </span>
              <span>{euro(item.unitPrice * item.quantity)}</span>
            </div>
          ))}
          <div className="order-line order-total">
            <span>Total</span>
            <strong>{euro(order.total)}</strong>
          </div>
        </section>
      ))}
    </aside>
  )
}

export default CustomerPanel
