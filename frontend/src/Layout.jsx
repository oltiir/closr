import { NavLink, Outlet } from 'react-router-dom'

const links = [
  {
    to: '/inbox',
    label: 'Inbox',
    icon: (
      <>
        <path d="M22 12h-6l-2 3h-4l-2-3H2" />
        <path d="M5.45 5.11 2 12v6a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2v-6l-3.45-6.89A2 2 0 0 0 16.76 4H7.24a2 2 0 0 0-1.79 1.11z" />
      </>
    ),
  },
  {
    to: '/orders',
    label: 'Orders',
    icon: (
      <>
        <path d="M21 16V8a2 2 0 0 0-1-1.73l-7-4a2 2 0 0 0-2 0l-7 4A2 2 0 0 0 3 8v8a2 2 0 0 0 1 1.73l7 4a2 2 0 0 0 2 0l7-4A2 2 0 0 0 21 16z" />
        <path d="M3.3 7 12 12l8.7-5M12 22V12" />
      </>
    ),
  },
    {
    to: '/customers',
    label: 'Customers',
    icon: (
      <>
        <circle cx="9" cy="8" r="4" />
        <path d="M2 21c0-4 3-6 7-6s7 2 7 6" />
        <path d="M16 4a4 4 0 0 1 0 8M18 15c3 .5 4 3 4 6" />
      </>
    ),
  },
  {
    to: '/stock',
    label: 'Stock',
    icon: <path d="M12 2 2 7l10 5 10-5-10-5zM2 17l10 5 10-5M2 12l10 5 10-5" />,
  },
  {
    to: '/simulator',
    label: 'Simulator',
    icon: (
      <>
        <rect x="5" y="2" width="14" height="20" rx="2" />
        <path d="M12 18h.01" />
      </>
    ),
  },
  
]

function Layout({ agent, onLogOut }) {
  return (
    <div className="layout">
      <nav className="menu">
        <div className="logo">C</div>
        {links.map((link) => (
          <NavLink key={link.to} to={link.to} title={link.label} aria-label={link.label}>
            <svg viewBox="0 0 24 24">{link.icon}</svg>
          </NavLink>
        ))}
        {agent && <span className="small">{agent.name.split(' ')[0]}</span>}
        {agent && (
          <button
            className="log-out"
            title={`Log out ${agent.name}`}
            aria-label={`Log out ${agent.name}`}
            onClick={onLogOut}
          >
            <svg viewBox="0 0 24 24">
              <path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4M16 17l5-5-5-5M21 12H9" />
            </svg>
          </button>
        )}
      </nav>
      <main className="content">
        <Outlet />
      </main>
    </div>
  )
}

export default Layout
