import { api } from '../../api.js'

export const orderStatuses = {
  Confirmed: { text: 'Confirmed', badge: 'badge-teal' },
  WithCourier: { text: 'With courier', badge: 'badge-violet' },
  Delivered: { text: 'Delivered', badge: 'badge-plain' },
  Refused: { text: 'Refused', badge: 'badge-red' },
}

export function euro(amount) {
  return `€${amount.toFixed(2)}`
}

// product has series, volume, price and stock
export function addProduct(product) {
  return api('/products', { method: 'POST', body: product })
}

// product has price and stock
export function updateProduct(productId, product) {
  return api(`/products/${productId}`, { method: 'PUT', body: product })
}

export function createOrder(order) {
  return api('/orders', { method: 'POST', body: order })
}

export function handToCourier(orderId) {
  return api(`/orders/${orderId}/hand-to-courier`, { method: 'POST' })
}

// outcome is 'Delivered' or 'Refused'
export function recordDelivery(orderId, outcome) {
  return api(`/orders/${orderId}/delivery`, { method: 'POST', body: { outcome } })
}
