import { useState } from 'react'
import { usePolling } from '../../usePolling.js'
import ConversationList from './ConversationList.jsx'
import ConversationView from './ConversationView.jsx'
import './inbox.css'

function InboxPage() {
  const { data, error, reload } = usePolling('/conversations')
  const [selectedId, setSelectedId] = useState(null)

  return (
    <div className="inbox">
      <ConversationList
        chats={data ?? []}
        error={error}
        selectedId={selectedId}
        onSelect={setSelectedId}
      />
      {selectedId ? (
        <ConversationView key={selectedId} id={selectedId} onChange={reload} />
      ) : (
        <p className="page muted">Choose a conversation from the list.</p>
      )}
    </div>
  )
}

export default InboxPage
