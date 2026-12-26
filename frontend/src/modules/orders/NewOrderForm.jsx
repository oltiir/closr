import { useState } from 'react'
import { usePolling } from '../../usePolling.js'
import { createOrder, euro } from './ordersApi.js'
import './newOrderForm.css'

// The order form inside a chat. onCreated gets the new order.
function NewOrderForm({ customerId, isRisky = false, onCreated }) {
  const { data: products, error: loadError, reload } = usePolling('/products')
  const [lines, setLines] = useState([])
  const [address, setAddress] = useState('')
  const [phone, setPhone] = useState('')
  const [riskReported, setRiskReported] = useState(false)
  const [riskAcknowledged, setRiskAcknowledged] = useState(false)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState(null)
  const [created, setCreated] = useState(null)

  const catalogue = products ?? []
  const items = lines.flatMap((line) => {
    const product = catalogue.find((p) => p.id === line.productId)
    return product ? [{ ...line, product }] : []
  })
  const available = catalogue.filter((p) => p.stock > 0 && !lines.some((line) => line.productId === p.id))
  const total = items.reduce((sum, item) => sum + item.product.price * item.quantity, 0)

  const needsRiskCheck = isRisky || riskReported
  const quantitiesOk = items.every((item) => Number.isInteger(item.quantity) && item.quantity > 0)
  const stockOk = items.every((item) => item.quantity <= item.product.stock)
  const ready =
    items.length > 0 &&
    quantitiesOk &&
    stockOk &&
    address.trim() &&
    phone.trim() &&
    (!needsRiskCheck || riskAcknowledged)

  function addLine(productId) {
    if (!productId) return
    setCreated(null)
    setError(null)
    setLines([...lines, { productId, quantity: 1 }])
  }

  function setQuantity(productId, quantity) {
    setLines(lines.map((line) => (line.productId === productId ? { ...line, quantity } : line)))
  }

  function removeLine(productId) {
    setError(null)
    setLines(lines.filter((line) => line.productId !== productId))
  }

  function replaceLine(productId, newProductId) {
    setError(null)
    setLines(
      lines.map((line) => (line.productId === productId ? { productId: newProductId, quantity: 1 } : line)),
    )
  }

  async function submit(event) {
    event.preventDefault()
    setBusy(true)
    setError(null)
    try {
      const order = await createOrder({
        customerId,
        lines: items.map(({ productId, quantity }) => ({ productId, quantity })),
        address: address.trim(),
        phone: phone.trim(),
        riskAcknowledged,
      })
      setCreated(order)
      setLines([])
      setRiskAcknowledged(false)
      onCreated?.(order)
    } catch (err) {
      if (err.body?.error === 'risk_not_acknowledged') setRiskReported(true)
      setError(err)
    }
    await reload()
    setBusy(false)
  }

  return (
    <form className="new-order" onSubmit={submit}>
      <div className="new-order-line">
        <h3>New order</h3>
        <span className="muted small">Cash on delivery</span>
      </div>

      {created && (
        <p className="new-order-done" role="status">
          <strong>Order #{created.number} created.</strong> {euro(created.total)} to collect.
        </p>
      )}
      {error && <OrderError error={error} />}
      {loadError && !products && <p className="error">{loadError.message}</p>}

      {items.map(({ productId, quantity, product }) => {
        const short = product.stock < quantity
        const others = short ? available.filter((p) => p.series === product.series).slice(0, 2) : []

        return (
          <div key={productId} className="new-order-item">
            <div className={`new-order-volume ${short ? 'new-order-short' : ''}`}>
              <div>
                <strong>
                  {product.series} · vol. {product.volume}
                </strong>
                <span className="muted small">
                  {euro(product.price)} · {product.stock} in stock
                </span>
              </div>
              {product.stock > 0 && (
                <input
                  className="field"
                  type="number"
                  min="1"
                  max={product.stock}
                  aria-label={`Quantity of ${product.series} vol. ${product.volume}`}
                  value={quantity || ''}
                  onChange={(event) => setQuantity(productId, Number(event.target.value))}
                />
              )}
              <button
                type="button"
                className="btn new-order-remove"
                aria-label={`Remove ${product.series} vol. ${product.volume}`}
                onClick={() => removeLine(productId)}
              >
                {product.stock > 0 ? '×' : 'Remove'}
              </button>
            </div>

            {others.length > 0 && <span className="muted small">Same series, in stock</span>}
            {others.map((other) => (
              <div key={other.id} className="new-order-volume new-order-other">
                <div>
                  <strong>
                    {other.series} · vol. {other.volume}
                  </strong>
                  <span className="muted small">
                    {euro(other.price)} · {other.stock} in stock
                  </span>
                </div>
                <button type="button" className="btn" onClick={() => replaceLine(productId, other.id)}>
                  Add instead
                </button>
              </div>
            ))}
          </div>
        )
      })}

      <select
        className="field"
        aria-label="Add a volume"
        value=""
        disabled={!products}
        onChange={(event) => addLine(event.target.value)}
      >
        <option value="">+ Add a volume</option>
        {available.map((p) => (
          <option key={p.id} value={p.id}>
            {p.series} · vol. {p.volume} · {euro(p.price)} · {p.stock} in stock
          </option>
        ))}
      </select>

      <label>
        Delivery address
        <input
          className="field"
          maxLength="300"
          value={address}
          onChange={(event) => setAddress(event.target.value)}
        />
      </label>
      <label>
        Phone
        <input
          className="field"
          type="tel"
          maxLength="50"
          pattern="\+?[\d ]{8,15}"
          title="Only numbers, for example 044 123 456"
          value={phone}
          onChange={(event) => setPhone(event.target.value)}
        />
      </label>

      <div className="new-order-line new-order-total">
        <span>Total to collect</span>
        <strong>{euro(total)}</strong>
      </div>

      {needsRiskCheck && (
        <label className="new-order-risk">
          <input
            type="checkbox"
            checked={riskAcknowledged}
            onChange={(event) => setRiskAcknowledged(event.target.checked)}
          />
          I&apos;ve seen that this customer refused a parcel before, and I still want to send this order.
        </label>
      )}

      <button className="btn btn-primary" disabled={busy || !ready}>
        Create order
      </button>
      <span className="muted small">
        {stockOk
          ? 'Stock goes down as soon as the order is created.'
          : 'Remove or replace the sold-out volume to continue.'}
      </span>
    </form>
  )
}

function OrderError({ error }) {
  const { error: code, series, volume } = error.body ?? {}

  if (code === 'out_of_stock') {
    return (
      <p className="error" role="alert">
        <strong>Out of stock, nothing was saved.</strong> There are not enough copies of {series} vol. {volume}.
        No order was created and no stock changed.
      </p>
    )
  }

  if (code === 'risk_not_acknowledged') {
    return (
      <p className="error" role="alert">
        <strong>This customer refused a parcel before.</strong> A warning, not a block. Check the address and
        phone, then confirm below.
      </p>
    )
  }

  return (
    <p className="error" role="alert">
      {error.message}
    </p>
  )
}

export default NewOrderForm
