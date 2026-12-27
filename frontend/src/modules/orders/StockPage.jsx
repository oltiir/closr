import { useState } from 'react'
import { usePolling } from '../../usePolling.js'
import { euro } from './ordersApi.js'
import ProductDialog from './ProductDialog.jsx'
import './orders.css'

const levels = {
  InStock: { text: 'In stock' },
  Low: { text: 'Running low', badge: 'badge-amber' },
  SoldOut: { text: 'Sold out', badge: 'badge-red' },
}

function levelOf(product) {
  if (product.stock === 0) return 'SoldOut'
  return product.stock <= 2 ? 'Low' : 'InStock'
}

function StockPage() {
  const { data, error, reload } = usePolling('/products')
  const [filter, setFilter] = useState('')
  const [search, setSearch] = useState('')
  const [editing, setEditing] = useState(null)

  const products = data ?? []
  const withLevel = (level) => products.filter((product) => !level || levelOf(product) === level)
  const shown = withLevel(filter).filter((product) =>
    `${product.series} vol. ${product.volume}`.toLowerCase().includes(search.trim().toLowerCase()),
  )
  function saved() {
    setEditing(null)
    reload()
  }

  const seriesCount = new Set(products.map((product) => product.series)).size
  const filters = [
    ['', 'All'],
    ['Low', levels.Low.text],
    ['SoldOut', levels.SoldOut.text],
  ]

  return (
    <div className="page orders-page">
      <header>
        <h1>Stock</h1>
        <p className="muted">
          {data && `${products.length} volumes in ${seriesCount} series. `}
          Orders take copies off and refused parcels put them back.
        </p>
      </header>

      <div className="orders-chips">
        <input
          className="field"
          type="search"
          aria-label="Search volumes"
          placeholder="Series or volume"
          value={search}
          onChange={(event) => setSearch(event.target.value)}
        />
        {filters.map(([level, label]) => (
          <button
            key={label}
            className={`chip ${filter === level ? 'chip-active' : ''}`}
            aria-pressed={filter === level}
            onClick={() => setFilter(level)}
          >
            {label} {withLevel(level).length}
          </button>
        ))}
      </div>

      {error && (
        <p className="error" role="alert">
          {error.message}
        </p>
      )}

      <div className="table-box">
        <table className="table">
          <thead>
            <tr>
              <th>Series</th>
              <th className="number">Vol.</th>
              <th className="number">Price</th>
              <th className="number">In stock</th>
              <th>Status</th>
              <th></th>
            </tr>
          </thead>
          <tbody>
            {shown.map((product) => {
              const level = levels[levelOf(product)]
              return (
                <tr key={product.id}>
                  <td>{product.series}</td>
                  <td className="number">{product.volume}</td>
                  <td className="number">{euro(product.price)}</td>
                  <td className="number">
                    <strong>{product.stock}</strong>
                  </td>
                  <td>
                    <span className={level.badge ? `badge ${level.badge}` : 'muted'}>{level.text}</span>
                  </td>
                  <td>
                    <div className="next-step">
                      <button className="btn" onClick={() => setEditing(product)}>
                        Edit
                      </button>
                    </div>
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
        {data && shown.length === 0 && <p className="table-empty muted">No volumes here.</p>}
      </div>

      {editing && <ProductDialog product={editing} onClose={() => setEditing(null)} onSaved={saved} />}
    </div>
  )
}

export default StockPage
