# Conceptual model

`Closr_ConceptualModel.drawio`: UML class diagram of the problem domain (open in draw.io / app.diagrams.net).

The current diagram is the first draft (20 classes). Requirement 1 asks for 8–10 classes, so it is
being trimmed to these ten:

| Module | Classes |
|---|---|
| Inbox | Agent, Conversation, Message, ReplySuggestion |
| Customers | Customer, ChannelIdentity, RiskFlag |
| Orders | Product, Order, OrderItem |

## Class descriptions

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

- Trim the diagram to the ten classes, with at most ten associations, each named with a verb and with
  a multiplicity at both ends.
- Two compositions: a Conversation is made of Messages, and an Order is made of OrderItems.
- Conversation records who handles it (assistant or agent) and the hand-off reason.
  Product records its photo and post link.
- Leave out software classes (the simulator, the assistant engine) and fold Shop, Deal, Note, Task
  and Attachment into attributes or drop them.
- Write the text description: an overview paragraph, then the modelling choices.
