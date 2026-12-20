# Conceptual model

`Closr_ConceptualModel.drawio`: UML class diagram of the problem domain (open in draw.io / app.diagrams.net).

The first draft had 20 classes. Requirement 1 asks for 8–10, so the diagram is cut to these ten:

| Module | Classes |
|---|---|
| Inbox | Agent, Conversation, Message, ReplySuggestion |
| Customers | Customer, ChannelIdentity, RiskFlag |
| Orders | Product, Order, OrderItem |

## Class descriptions

### Inbox

**Agent** is a person on the shop's staff who answers chats. An agent takes a conversation when it
is handed off, so a conversation is handled by at most one agent at a time.

**Conversation** is one chat between the shop and a customer, on one channel handle. Its status
shows who has it: with the assistant, waiting for an agent, with an agent, or resolved. When the
chat is handed off, it keeps the reason: the customer asked for a person, complained, already got
three answers, or the assistant was not sure. It also counts the assistant's answers since the
chat last came back to the assistant, for the three-answers rule.

**Message** is one message in a conversation, from the customer, the assistant or an agent, with
its text and the time it was sent. It exists only as part of its conversation, so a Conversation
is composed of Messages.

**ReplySuggestion** is an answer the assistant was not sure enough to send. It responds to one
customer message and keeps the text, what the question was about (price, stock or order status),
the assistant's confidence, and whether the agent used it.

A conversation is linked to the channel handle, not straight to the customer, because the reply
goes back to that handle. The customer is found through the handle, so when two handles are merged
into one customer, both chats show up in one profile. The assistant itself is not a class: it is
software, not part of the shop's world. What it produces, the reply suggestion, is.

### Orders

**Product** is one item the shop sells. In the demo shop it is one manga volume, with a series, a
volume number, a price, a stock count, a photo and a link to its post.

**Order** is one cash-on-delivery order that a customer places in a chat. It records the delivery
address, the phone number, the total to collect and the status: confirmed, with courier, delivered
or refused.

**OrderItem** is one line of an order: a product, the quantity and the unit price at the time of the
order. It exists only as part of its order, so an Order is composed of OrderItems.

## Still to do

For Requirement 1:

- [x] Cut the diagram to the ten classes. Shop, ChannelAccount, MergeSuggestion, Attachment,
  AIAssistant, Deal, Note, Task and the two simulator classes are gone, with their associations.
- [x] Inbox classes, and the composition Conversation ◆ Message.
- [ ] Customers classes: rename CustomerIdentity to ChannelIdentity and review the attributes.
  MergeSuggestion stays out of the model and is explained in SAD 2.5.
- [ ] Orders classes: the composition Order ◆ OrderItem, and Product with series, volume, photo
  and post link.
- [ ] Customer and Order are no longer linked (that went through Deal), and neither are RiskFlag
  and the refused order. The diagram has 8 associations, so 2 more fit under the limit of 10.
- [ ] Every association named with a verb, with a multiplicity at both ends.
- [ ] The overview paragraph at the top, and the exported PNG.
