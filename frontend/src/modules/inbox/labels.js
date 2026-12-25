export const statuses = {
  WaitingForAgent: { filter: 'Waiting', text: 'Waiting for agent', badge: 'badge-amber' },
  WithAgent: { filter: 'With agent', text: 'With agent', badge: 'badge-teal' },
  WithAssistant: { filter: 'Assistant', text: 'With assistant', badge: 'badge-violet' },
  Resolved: { filter: 'Resolved', text: 'Resolved', badge: 'badge-plain' },
}

export const reasons = {
  AskedForPerson: 'asked for a person',
  Complaint: 'complaint',
  ThreeAnswers: 'three answers',
  CantAnswer: "can't answer",
}

// Emri mungon derisa te kemi modulin Customers
export function nameOf(chat) {
  return chat.customerName || chat.handle
}

export function accountOf(chat) {
  return chat.customerName ? `${chat.channel} · ${chat.handle}` : chat.channel
}

export function formatTime(value) {
  const date = new Date(value)
  const isToday = date.toDateString() === new Date().toDateString()

  return isToday
    ? date.toLocaleTimeString('en-GB', { hour: '2-digit', minute: '2-digit' })
    : date.toLocaleDateString('en-GB', { day: 'numeric', month: 'short' })
}
