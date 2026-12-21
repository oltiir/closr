import { nameOf } from './labels.js'

const handOffTexts = {
  AskedForPerson: 'The customer asked for a person.',
  Complaint: 'The customer is complaining.',
  ThreeAnswers: 'The assistant already gave three answers.',
  CantAnswer: "The assistant can't answer this. It answers only price, stock and order questions.",
}

function StatusBanner({ chat }) {
  if (chat.status === 'WaitingForAgent') {
    return (
      <div className="banner banner-amber">
        <strong>Handed off.</strong> {handOffTexts[chat.handOffReason]}
      </div>
    )
  }

  if (chat.status === 'WithAssistant') {
    return (
      <div className="banner">
        <strong>Assistant answers: {chat.assistantReplies} of 3.</strong> After the third answer, the next
        message goes to an agent.
      </div>
    )
  }

  if (chat.status === 'Resolved') {
    return (
      <div className="banner">
        <strong>Resolved.</strong> If {nameOf(chat)} writes again, the chat reopens with the assistant and its
        answer count starts from zero.
      </div>
    )
  }

  return null
}

export default StatusBanner
