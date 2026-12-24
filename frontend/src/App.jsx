import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom'
import Layout from './Layout.jsx'
import CustomersPage from './modules/customers/CustomersPage.jsx'
import InboxPage from './modules/inbox/InboxPage.jsx'
import OrdersPage from './modules/orders/OrdersPage.jsx'
import StockPage from './modules/orders/StockPage.jsx'
import SimulatorPage from './simulator/SimulatorPage.jsx'

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route element={<Layout />}>
          <Route path="/inbox" element={<InboxPage />} />
          <Route path="/customers" element={<CustomersPage />} />
          <Route path="/orders" element={<OrdersPage />} />
          <Route path="/stock" element={<StockPage />} />
          <Route path="/simulator" element={<SimulatorPage />} />
          <Route path="*" element={<Navigate to="/inbox" replace />} />
        </Route>
      </Routes>
    </BrowserRouter>
  )
}

export default App