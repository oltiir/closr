import { useState } from 'react'
import { usePolling } from '../../usePolling.js'
import ConversationList from './ConversationList.jsx'
import ConversationView from './ConversationView.jsx'
import CustomerPanel from './CustomerPanel.jsx'
import './inbox.css'

function InboxPage() {
  const { data, error, reload } = usePolling('/conversations')
  const [selectedId, setSelectedId] = useState(null)
  const selected = data?.find((chat) => chat.id === selectedId)

  return (
    <div className="inbox">
      <ConversationList
        chats={data ?? []}
        error={error}
        selectedId={selectedId}
        onSelect={setSelectedId}
      />
      {selected ? (
        <>
          <ConversationView key={selectedId} id={selectedId} onChange={reload} />
          <CustomerPanel key={selected.customerId} chat={selected} />
        </>
      ) : (
        <p className="page muted">Choose a conversation from the list.</p>
      )}
    </div>
  )
}

export default InboxPage
