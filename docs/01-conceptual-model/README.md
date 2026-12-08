# Conceptual model

`Closr_ConceptualModel.drawio`: UML class diagram of the problem domain (open in draw.io / app.diagrams.net).

The current diagram is the first draft (20 classes). Requirement 1 asks for 8–10 classes, so it is
being trimmed to these ten:

| Module | Classes |
|---|---|
| Inbox | Agent, Conversation, Message, ReplySuggestion |
| Customers | Customer, ChannelIdentity, RiskFlag |
| Orders | Product, Order, OrderItem |

Still to do for Requirement 1:

- Trim the diagram to the ten classes, with at most ten associations, each named with a verb and with
  a multiplicity at both ends.
- Two compositions: a Conversation is made of Messages, and an Order is made of OrderItems.
- Conversation records who handles it (assistant or agent) and the hand-off reason.
  Product records its photo and post link.
- Leave out software classes (the simulator, the assistant engine) and fold Shop, Deal, Note, Task
  and Attachment into attributes or drop them.
- Write the text description: an overview paragraph, then the modelling choices.
