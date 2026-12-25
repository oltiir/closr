import { useState } from 'react'
import { usePolling } from '../../usePolling.js'
import ConversationList from './ConversationList.jsx'
import './inbox.css'

function InboxPage() {
  const { data, error } = usePolling('/conversations')
  const [selectedId, setSelectedId] = useState(null)

  return (
    <div className="inbox">
      <ConversationList
        chats={data ?? []}
        error={error}
        selectedId={selectedId}
        onSelect={setSelectedId}
      />
    </div>
  )
}

export default InboxPage
