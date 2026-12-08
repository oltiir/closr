# Closr

A shared inbox and light CRM for small shops that sell through Instagram, Facebook and WhatsApp.
Closr turns a chat into a cash-on-delivery order, answers the routine questions from live stock and
prices, hands the rest to a person, and warns about customers who refused a parcel before.

In this project the channels are simulated behind an adapter. Closr does not connect to the real
Instagram or WhatsApp.

Course project for **Dizajni i Sistemit të Softuerit** (UBT, 2026).

## The problem

A small local shop sells from an Instagram page, a Facebook page and a WhatsApp number. It runs on
those three apps plus a notebook or a spreadsheet.

| The shop's problem | How it is handled today | What Closr does |
|---|---|---|
| Orders arrive as chat messages | Copied by hand into a notebook, stock is guessed | The order is created inside the chat and stock goes down |
| Fake or refused cash-on-delivery orders | The shop pays for the returned parcel and forgets who it was | A risk flag, shown before that customer's next order |
| The same questions all day | Price, size and stock are typed by hand each time | The assistant answers them from the catalogue |
| One customer, two accounts | Treated as two people, history is lost | One profile with a handle per channel, and merge suggestions |
| Chats are spread over three apps | Someone checks each app in turn, and messages get missed | One inbox for every channel |

### What shops use today, and why it falls short

- **Three apps and a notebook.** Nothing connects the chat, the customer and the order.
- **Meta Business Suite.** A free inbox for Messenger, Instagram and WhatsApp. It solves the
  "three apps" problem, but it has no stock, no order status and no record of refused parcels.
- **Auto-reply bots.** They send a fixed message when they see a keyword. They don't know the stock
  or the price, they can't create an order, and when they can't help the customer is stuck.
- **Support platforms built for companies.** They assume a support team and an online store to
  connect to, which is too much for a shop of two or three people.

Closr is that last kind of platform, cut down to what one small shop needs. A shared inbox already
exists, so the inbox is not what makes Closr different. The order in the chat, answers from live
stock and the risk flag are.

## How Closr works

```mermaid
flowchart LR
  M[Customer message] --> I[Inbox finds the customer<br/>and the conversation]
  I --> R{Hand-off<br/>rule fires?}
  R -- no --> A[Assistant answers<br/>from catalogue data]
  A --> C{Confident?}
  C -- yes --> S[Answer sent,<br/>marked automatic]
  C -- no --> W[Waiting for agent]
  R -- yes --> W
  W --> G[Agent replies and<br/>creates the order]
  G --> O[Confirmed → with courier →<br/>delivered or refused]
```

1. A message arrives from a channel. Inbox asks Customers who the sender is and finds or opens the conversation.
2. Three hand-off rules run first: the customer asks for a person, the message is a complaint, or the
   assistant has already answered three times.
3. Otherwise the assistant answers. It handles price, size, stock and order status, using data from Orders.
4. A confidence check decides: a confident answer is sent and marked as automatic. Anything else is
   kept as a suggestion and the conversation is handed off.
5. On hand-off the conversation waits for an agent, and the reason is saved with it.
6. The agent sees the customer's orders and risk flag, replies, and creates the cash-on-delivery order in the chat.
7. The shop sends the delivery list to its own courier or the post, then marks the order delivered or refused.
8. A refused parcel puts a risk flag on the customer.

**Conversation states:** with assistant → waiting for agent → with agent → resolved. A new message reopens a resolved conversation.

**Order states:** confirmed → with courier → delivered or refused.

## What it does, by module

| Module | In the project | If there is time |
|---|---|---|
| **Inbox** | One inbox for three channels · the assistant answers first · hand-off with the reason · agent assignment and replies | New messages appear without a refresh · an OpenAI model as a second reply strategy |
| **Customers** | One profile across channels · merge suggestions on a matching phone or email · risk flag after a refused parcel | One timeline of chats and orders |
| **Orders** | Products with variants, stock, photo and post link · order created in the chat · orders page where an order is marked delivered or refused, which the assistant can read | Export of the delivery list for the courier |

Built together: login (owner and agent), the channel simulator with its "write as a customer" panel
and demo data. If there is time: a strip of three numbers (answered by the assistant, waiting for an
agent, orders today).

### Compared with what shops use today

| | Typical auto-reply bot | Meta Business Suite | Closr |
|---|---|---|---|
| Orders created in the chat, tied to stock | Sends a link or "write to us" | Catalog and cart, but no stock or order status | Order made in the chat, stock goes down |
| Warning about refused cash-on-delivery orders | No memory of them | None | Risk flag before the next order |
| Price and stock in the answer | Fixed text that goes stale | Saved replies, picked by hand | Read live from the catalogue |
| One customer across accounts, with past orders | Every chat starts from zero | Labels and notes by hand, no order history | One profile, merge suggestions |
| Passing a chat to a person | Often a dead end | A person answers everything | Only when needed, with the reason |
| One inbox for Instagram, Facebook and WhatsApp | Usually one channel | Yes, and free | Yes |
| Auto-reply to a comment under a post | Yes | Simple automations | Not in Closr |

The Meta column is based on public descriptions and may differ by country.

## Documentation

Work follows the order the course requires: conceptual model → SAD → DDD → code.

| Deliverable | Folder | Status |
|---|---|---|
| 1. Conceptual model (UML class diagram + description) | [`docs/01-conceptual-model`](docs/01-conceptual-model) | draft, being trimmed to 10 classes |
| 2. Software Architecture Document (SAD) | [`docs/02-sad`](docs/02-sad) | not started |
| 3. Detailed Design Document (DDD) | [`docs/03-ddd`](docs/03-ddd) | not started |
| 4. Implementation | [`backend/`](backend), [`frontend/`](frontend) | not started |

## Architecture

**Style: Layered (strict).** Each layer calls only the layer directly below it, and each module
runs through all three layers. The layers are separate .NET projects, so the compiler enforces the rule
(`Api → Business → Data`, never upwards).

```
┌──────────────────────────────────────────┐
│ Closr.Api       presentation             │  Web API controllers, SignalR hub
├──────────────────────────────────────────┤
│ Closr.Business  business logic           │  module services (I*Service), rules
├──────────────────────────────────────────┤
│ Closr.Data      data access              │  EF Core repositories, PostgreSQL
└──────────────────────────────────────────┘
```

**Three modules, one per member:** Inbox, Customers and Orders. The assistant is part of Inbox.
Modules talk to each other only through their service interfaces in the business layer, and the
dependencies point one way:

```
Inbox ──▶ Customers      who is this sender?
Inbox ──▶ Orders         price, stock, order status
Orders ─▶ Customers      is this customer flagged? record a refused parcel
```

**Stack:** ASP.NET Core Web API · React (Vite) · PostgreSQL (EF Core / Npgsql)

**Design patterns:** Façade (each module's `I*Service`), Adapter (one `IChannel` for every channel),
Factory Method (choosing the channel adapter), Strategy (reply generation and hand-off rules).

## The assistant

The assistant sits behind one interface, `IReplyStrategy`, with two implementations:

| Strategy | Role |
|---|---|
| Keyword rules | The default. Used by the tests, and the fallback when the model is unavailable |
| OpenAI model | An extra for the showcase, added after the rules work |

- Facts come from the catalogue. The code looks up the price, stock or order status in Orders and
  passes them to the strategy. The model writes the sentence and never guesses a price.
- The hand-off rules and the confidence check are plain code and run with either strategy.
- The API key is read from the `OPENAI_API_KEY` environment variable (or `dotnet user-secrets`).
  It is never committed. Without a key, Closr uses the keyword rules.

## Channels

Every channel is an adapter behind `IChannel` (`receive`, `send`), so Inbox never knows which one
it is talking to. Adding a channel means adding one class.

| Channel | Status | What the shop would need |
|---|---|---|
| Simulator | In the project | Nothing. It plays the customer in the demo |
| Instagram, Facebook | Later | A business account approved with Meta |
| WhatsApp | Later | A business number on WhatsApp's business platform |
| Web chat | Later | One line of code pasted on the shop's website |

## Repository layout

```
closr/
├── docs/
│   ├── 01-conceptual-model/
│   ├── 02-sad/
│   └── 03-ddd/
├── backend/
│   ├── Closr.sln
│   ├── Closr.Api/          Controllers/{Inbox,Customers,Orders}Controller.cs, Hubs/
│   ├── Closr.Business/     Inbox/ (with Assistant/ and Channels/)  Customers/  Orders/
│   ├── Closr.Data/         ClosrDbContext.cs, Migrations/, Inbox/  Customers/  Orders/
│   └── Closr.Tests/
├── frontend/
│   └── src/modules/        inbox/  customers/  orders/
└── docker-compose.yml      PostgreSQL for local development
```

Each module has the same folder name in every layer and in the docs, so a box in the SAD can be
traced straight to its code.

## Responsibilities

One module per member. Each member commits their own module from their own GitHub account and adds
their own row to this table.

| Member | GitHub | Module | Packages / classes |
|---|---|---|---|
| Olti Ramadani | @oltiir | _TBD_ | _TBD_ |
| _TBD_ | | _TBD_ | _TBD_ |
| _TBD_ | | _TBD_ | _TBD_ |

| Module | Model classes | Folders |
|---|---|---|
| Inbox | Agent, Conversation, Message, ReplySuggestion | `Inbox/` in each layer, `frontend/src/modules/inbox` |
| Customers | Customer, ChannelIdentity, RiskFlag | `Customers/` in each layer, `frontend/src/modules/customers` |
| Orders | Product, Order, OrderItem | `Orders/` in each layer, `frontend/src/modules/orders` |

Authentication, configuration, the channel simulator and the project skeleton are shared work and do not
count as a module.

## Out of scope

Real Instagram, Facebook or WhatsApp connections · online payments · more than one shop · a mobile
app · a courier connection · a full analytics page · email as a channel.
