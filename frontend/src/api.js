// Hedh gabim me status dhe body kur API nuk kthen 2xx
export async function api(path, { method = 'GET', body } = {}) {
  const res = await fetch(`/api${path}`, {
    method,
    headers: body ? { 'Content-Type': 'application/json' } : {},
    body: body && JSON.stringify(body),
  })

  const isJson = res.headers.get('Content-Type')?.includes('json')
  const data = isJson ? await res.json() : null

  // No login, or it ran out: App shows the login page
  if (res.status === 401) window.dispatchEvent(new Event('signed-out'))

  if (!res.ok) {
    const error = new Error(data?.message || 'Something went wrong. Try again.')
    error.status = res.status
    error.body = data
    throw error
  }

  return data
}
