import { useEffect, useRef, useState } from 'react'
import { addProduct, updateProduct } from './ordersApi.js'

// Without a product it adds a new volume, with one it edits it.
function ProductDialog({ product, seriesNames, onClose, onSaved }) {
  const dialog = useRef(null)
  const [series, setSeries] = useState('')
  const [volume, setVolume] = useState('')
  const [price, setPrice] = useState(product?.price ?? '')
  const [stock, setStock] = useState(product?.stock ?? '')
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
      const numbers = { price: Number(price), stock: Number(stock) }
      if (product) await updateProduct(product.id, numbers)
      else await addProduct({ series, volume: Number(volume), ...numbers })
      onSaved()
    } catch (err) {
      setError(err.message)
      setBusy(false)
    }
  }

  return (
    <dialog ref={dialog} className="product-dialog" aria-labelledby="product-title" onClose={onClose}>
      <h2 id="product-title">{product ? `Edit ${product.series} vol. ${product.volume}` : 'Add a volume'}</h2>
      <p className="muted">
        {product
          ? 'Use this for a delivery, a recount or a new price.'
          : 'Orders and the assistant can use it once it is saved.'}
      </p>

      <form onSubmit={save}>
        {!product && (
          <>
            <label>
              Series
              <input
                className="field"
                list="series-names"
                maxLength="200"
                required
                placeholder="Pick a series you sell, or type a new one"
                value={series}
                onChange={(event) => setSeries(event.target.value)}
              />
            </label>
            <datalist id="series-names">
              {seriesNames.map((name) => (
                <option key={name} value={name} />
              ))}
            </datalist>
            <label>
              Volume
              <input
                className="field"
                type="number"
                min="1"
                required
                value={volume}
                onChange={(event) => setVolume(event.target.value)}
              />
            </label>
          </>
        )}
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
            {product ? 'Save changes' : 'Add volume'}
          </button>
        </div>
      </form>
    </dialog>
  )
}

export default ProductDialog
