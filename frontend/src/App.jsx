import { useCallback, useEffect, useState } from 'react'
import { BrowserRouter, Navigate, Outlet, Route, Routes, useLocation } from 'react-router-dom'
import { setAgentId } from './agent.js'
import { api } from './api.js'
import Layout from './Layout.jsx'
import LoginPage from './LoginPage.jsx'
import CustomersPage from './modules/customers/CustomersPage.jsx'
import InboxPage from './modules/inbox/InboxPage.jsx'
import OrdersPage from './modules/orders/OrdersPage.jsx'
import StockPage from './modules/orders/StockPage.jsx'
import SimulatorPage from './simulator/SimulatorPage.jsx'

function App() {
  // undefined: not known yet, null: nobody is signed in
  const [agent, setAgent] = useState(undefined)

  const changeAgent = useCallback((next) => {
    setAgentId(next?.id ?? null)
    setAgent(next)
  }, [])

  // The cookie survives a refresh, so ask the API who it belongs to
  useEffect(() => {
    api('/auth/me')
      .then(changeAgent)
      .catch(() => changeAgent(null))
  }, [changeAgent])

  // api.js sends this when the API answers 401
  useEffect(() => {
    const signOut = () => changeAgent(null)
    window.addEventListener('signed-out', signOut)
    return () => window.removeEventListener('signed-out', signOut)
  }, [changeAgent])

  async function logOut() {
    await api('/auth/logout', { method: 'POST' })
    changeAgent(null)
  }

  if (agent === undefined) return null

  return (
    <BrowserRouter>
      <Routes>
        <Route path="/login" element={<LoginRoute agent={agent} onSignIn={changeAgent} />} />
        <Route element={<Layout agent={agent} onLogOut={logOut} />}>
          {/* The simulator plays the customer, so it needs no login */}
          <Route path="/simulator" element={<SimulatorPage />} />
          <Route element={<RequireAgent agent={agent} />}>
            <Route path="/inbox" element={<InboxPage />} />
            <Route path="/orders" element={<OrdersPage />} />
            <Route path="/customers" element={<CustomersPage />} />
            <Route path="/stock" element={<StockPage />} />
            <Route path="*" element={<Navigate to="/inbox" replace />} />
          </Route>
        </Route>
      </Routes>
    </BrowserRouter>
  )
}

function RequireAgent({ agent }) {
  const { pathname } = useLocation()
  return agent ? <Outlet /> : <Navigate to="/login" replace state={{ from: pathname }} />
}

// After the login, go back to the page the agent asked for
function LoginRoute({ agent, onSignIn }) {
  const { state } = useLocation()
  return agent ? <Navigate to={state?.from ?? '/inbox'} replace /> : <LoginPage onSignIn={onSignIn} />
}

export default App
