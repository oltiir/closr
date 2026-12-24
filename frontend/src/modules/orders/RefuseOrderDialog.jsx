import { useEffect, useRef } from 'react'
import { usePolling } from '../../usePolling.js'

// Says what will happen before the order is closed, because it can't be undone.
function RefuseOrderDialog({ order, busy, onCancel, onConfirm }) {
  const dialog = useRef(null)
  const { data: products } = usePolling('/products')

  useEffect(() => {
    dialog.current.showModal()
  }, [])

  return (
    <dialog ref={dialog} className="refuse" aria-labelledby="refuse-title" onClose={onCancel}>
      <h2 id="refuse-title">Mark order #{order.number} as refused?</h2>
      <p>Do this when the customer didn&apos;t take the parcel. Both of these happen together:</p>

      <div className="refuse-stock">
        {order.items.map((item) => {
          const stock = products?.find((product) => product.id === item.productId)?.stock
          return (
            <div key={item.productId}>
              <strong>
                {item.series} vol. {item.volume} goes back to stock
              </strong>
              {stock !== undefined && (
                <div className="muted small">
                  {stock} → {stock + item.quantity} in stock
                </div>
              )}
            </div>
          )
        })}
      </div>
      <div className="refuse-flag">
        <strong>The customer gets a risk flag</strong>
        <div className="small">Agents see it as a warning before the next order.</div>
      </div>

      <p className="muted small">This can&apos;t be undone. The order ends here.</p>
      <div className="refuse-buttons">
        <button className="btn" disabled={busy} onClick={onCancel}>
          Cancel
        </button>
        <button className="btn btn-danger" disabled={busy} onClick={onConfirm}>
          Mark as refused
        </button>
      </div>
    </dialog>
  )
}

export default RefuseOrderDialog
