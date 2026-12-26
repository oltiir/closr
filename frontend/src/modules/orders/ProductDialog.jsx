import { useEffect, useRef, useState } from 'react'
import { updateProduct } from './ordersApi.js'

function ProductDialog({ product, onClose, onSaved }) {
  const dialog = useRef(null)
  const [price, setPrice] = useState(product.price)
  const [stock, setStock] = useState(product.stock)
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState('')

  useEffect(() => {
    dialog.current.showModal()
  }, [])

  async function save(event) {
    event.preventDefault()
    setBusy(true)
    setError('')
    try {
      await updateProduct(product.id, { price: Number(price), stock: Number(stock) })
      onSaved()
    } catch (err) {
      setError(err.message)
      setBusy(false)
    }
  }

  return (
    <dialog ref={dialog} className="product-dialog" aria-labelledby="product-title" onClose={onClose}>
      <h2 id="product-title">
        Edit {product.series} vol. {product.volume}
      </h2>
      <p className="muted">Use this for a delivery, a recount or a new price.</p>

      <form onSubmit={save}>
        <label>
          Price (€)
          <input
            className="field"
            type="number"
            min="0.01"
            step="0.01"
            required
            value={price}
            onChange={(event) => setPrice(event.target.value)}
          />
        </label>
        <label>
          Copies in stock
          <input
            className="field"
            type="number"
            min="0"
            required
            value={stock}
            onChange={(event) => setStock(event.target.value)}
          />
        </label>

        {error && (
          <p className="error" role="alert">
            {error}
          </p>
        )}

        <div className="refuse-buttons">
          <button type="button" className="btn" disabled={busy} onClick={onClose}>
            Cancel
          </button>
          <button className="btn btn-primary" disabled={busy}>
            Save changes
          </button>
        </div>
      </form>
    </dialog>
  )
}

export default ProductDialog
