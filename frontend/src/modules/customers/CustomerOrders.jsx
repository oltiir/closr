import { usePolling } from '../../usePolling.js'
import { euro, orderStatuses } from '../orders/ordersApi.js'
import '../orders/orders.css'

function CustomerOrders({ customerId }) {
  const { data: orders, error } = usePolling(`/orders?customerId=${customerId}`)

  return (
    <section className="card">
      <h2>Orders</h2>
      {error && <p className="error">{error.message}</p>}
      {orders?.length === 0 && <p className="muted">No orders yet.</p>}
      {orders?.length > 0 && (
        <table className="table">
          <thead>
            <tr>
              <th>Order</th>
              <th>Volumes</th>
              <th className="number">Total</th>
              <th>Status</th>
            </tr>
          </thead>
          <tbody>
            {orders.map((order) => (
              <tr key={order.id}>
                <td>
                  <strong>#{order.number}</strong>
                </td>
                <td>{order.items.map((item) => `${item.series} vol. ${item.volume}`).join(', ')}</td>
                <td className="number">{euro(order.total)}</td>
                <td>
                  <span className={`badge ${orderStatuses[order.status].badge}`}>
                    {orderStatuses[order.status].text}
                  </span>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </section>
  )
}

export default CustomerOrders
