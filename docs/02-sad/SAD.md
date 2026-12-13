# Closr – Software Architecture Document (SAD)

Phase 2 of the course project. The structure follows Fox, Fig. 9-1-2, and the AquaLush SAD example.
The course requirements add a dynamic model and an (importance, difficulty) rating for every
scenario, so this document has both.

> [!NOTE]
> Sections marked **(module owner)** are written and committed by the member who owns that module.
> The other sections are shared work.

## Contents

1. [Product overview](#1-product-overview)
   - 1.1 Vision · 1.2 Stakeholders · 1.3 Target market · 1.4 What shops use today · 1.5 Assumptions and constraints
2. [Architectural models](#2-architectural-models)
   - 2.1 Architectural style
   - 2.2 Static model
   - 2.3 Dynamic model
   - 2.4 Module Inbox **(module owner: Olti Ramadani)**
   - 2.5 Module Customers **(module owner: Edmond Mehmeti)**
   - 2.6 Module Orders **(module owner: Drilon Hysenaj)**
3. [Quality attributes and utility tree](#3-quality-attributes-and-utility-tree)
4. [Mapping between models](#4-mapping-between-models)
5. [Architectural design rationale](#5-architectural-design-rationale)

## 1. Product overview

### 1.1 Vision

Small shops sell through Instagram, Facebook and WhatsApp. The customer asks in a chat, the shop
answers by hand, and the order ends up in a notebook or a spreadsheet. The same questions about
price, stock and delivery come in again and again, and nothing links a chat to the order it led to.

Closr is one inbox for shops that sell in chats. Every message from every channel arrives in one
place. An assistant answers the easy questions (price, stock, order status) from the shop's live
catalogue. When a question is not easy, a person takes over. The agent creates the order inside the
conversation, stock goes down, and the shop follows the order until it is delivered or refused.

The product goals are:

- **Answer first.** A customer who asks about price or stock gets an answer at once, at any hour.
- **Hand off cleanly.** The assistant stops and passes the chat to a person when the customer asks
  for one, complains, or has already been answered three times.
- **Order in the chat.** A conversation turns into a cash-on-delivery order without leaving the
  inbox, tied to real stock.
- **Know the customer.** One profile per customer across channels, with a risk flag for a customer
  who has refused a parcel before.

### 1.2 Stakeholders

| Stakeholder | Interest in Closr |
|:--|:--|
| Shop owner | Fewer lost sales, orders tied to stock, fewer refused parcels |
| Agent (shop staff) | One inbox instead of three apps, the customer's history next to the chat |
| Customer | A fast and correct answer about price, stock and their order, in the app they already use |
| Courier | Correct address and phone on every order, fewer failed deliveries |
| Developers (the team) | A design that is easy to split into modules and to extend with new channels |
| Course staff | A system that follows the requirements and the chosen architectural style |

### 1.3 Target market

Closr is for small shops, one to five people, that sell mostly through social media chats and
deliver with cash on delivery. This is common in Kosovo and the region, where many shops have no
web store and the chat is the store. Typical shops sell clothes, cosmetics, books and collectibles.
The demo shop in this project is a manga shop, where a product is one volume, found by series name
and volume number.

Shops with a full web store, online payments or a large support team are not the target. They are
already served by e-commerce platforms and support tools.

### 1.4 What shops use today

| Today's tool | What it does well | Where it falls short |
|:--|:--|:--|
| Three apps and a notebook | Free, nothing to learn | Messages get lost between apps; orders are not tied to stock; no customer history |
| Auto-reply bots | Answer at any hour | Fixed text, so no live price or stock; no hand-off to a person; no orders |
| Meta Business Suite | One inbox for Instagram and Facebook | No orders, no stock, no risk flag, no assistant that knows the catalogue |
| Support platforms built for companies | Strong inbox, assistant and hand-off | Built for large teams and tickets, not for selling; too costly and complex for a small shop |

Closr takes the inbox, the assistant and the hand-off from an existing support platform, and adds
what a shop that sells in chats needs: orders in the chat, live stock in the answers, and a risk
flag for refused parcels.

### 1.5 Assumptions and constraints

**Assumptions**

- One installation serves one shop. Several agents of that shop can log in at the same time.
- Every order is paid in cash on delivery. Closr takes no online payments.
- The shop sends parcels with one courier and records the result (delivered or refused) by hand.
- Customers write in Albanian or English, in short messages about price, stock and orders.

**Constraints**

- The project uses simulated channels. Connecting to the real Instagram, Facebook and WhatsApp
  APIs needs business verification that a course project cannot get in time.
- The system is built with .NET (ASP.NET Core Web API), React and PostgreSQL.
- The three modules run in one application. They are not separate services (course requirements, 3.2).
- MVC is not allowed as the architectural style.
- Three members, one module each, with the final hand-in on 27 December 2026.
- The assistant must work without an external language model. A model may be added only as an
  extra, behind the same interface.

## 2. Architectural models

### 2.1 Architectural style

Closr uses one style: **strict layered**. A layer calls only the layer directly below it, never a
layer above and never a layer two steps down.

| Layer | Project | Responsibility |
|:--|:--|:--|
| Presentation | `Closr.Api` (+ React frontend) | Web API controllers; turns HTTP requests into service calls and results into JSON |
| Business | `Closr.Business` | Services, business rules, the assistant, the channel adapters |
| Data | `Closr.Data` | Repositories over PostgreSQL (EF Core + Npgsql) |

The layers are separate .NET projects. `Closr.Api` references `Closr.Business`, and
`Closr.Business` references `Closr.Data`. No reference goes the other way, so the compiler rejects
any call that breaks the layering.

**Why this style serves the product.** Closr is an interactive system: an agent or a simulated
customer sends a request and waits for the answer. Most of the logic is business rules (hand-off,
stock, risk) over stored data. A layered design keeps these rules in one layer, apart from HTTP and
from SQL, so they can be tested alone and each module can be built by one member from top to bottom.

**Where each module sits.** A module is not a layer. Each of the three modules runs through all
three layers and has the same folder name in each:

| Module | `Closr.Api` | `Closr.Business` | `Closr.Data` |
|:--|:--|:--|:--|
| Inbox | `Controllers/Inbox` | `Inbox/` (with `Assistant/` and `Channels/`) | `Inbox/` |
| Customers | `Controllers/Customers` | `Customers/` | `Customers/` |
| Orders | `Controllers/Orders` | `Orders/` | `Orders/` |

Modules talk to each other only through service interfaces in the business layer, for example
`InboxService` calls `ICustomerService`. Dependencies point one way:
Inbox → Customers, Inbox → Orders, Orders → Customers.

### 2.2 Static model

Package diagram: the three modules in the three layers. Solid arrows are "uses" dependencies.
Arrows inside a layer are calls through a service interface; arrows between layers go only down.

```mermaid
flowchart TB
  subgraph API["Closr.Api · presentation"]
    IC[Controllers.Inbox]
    CC[Controllers.Customers]
    OC[Controllers.Orders]
  end

  subgraph BUS["Closr.Business · business"]
    subgraph INB["Inbox"]
      IS[InboxService]
      AS[Assistant<br/>IReplyStrategy · hand-off rules]
      CH[Channels<br/>IChannel · SimulatorChannel · ChannelFactory]
    end
    CS[Customers<br/>ICustomerService]
    OS[Orders<br/>IOrderService]
  end

  subgraph DAT["Closr.Data · data"]
    IR[Inbox repositories]
    CR[Customers repositories]
    OR[Orders repositories]
  end

  DB[(PostgreSQL)]

  IC --> IS
  CC --> CS
  OC --> OS

  IS --> AS
  IS --> CH
  IS --> CS
  IS --> OS
  OS --> CS

  IS --> IR
  CS --> CR
  OS --> OR

  IR --> DB
  CR --> DB
  OR --> DB
```

| Package | Contains |
|:--|:--|
| `Closr.Business.Inbox` | `IInboxService`, `InboxService`, conversation and hand-off logic |
| `Closr.Business.Inbox.Assistant` | `IReplyStrategy`, `KeywordReplyStrategy`, the hand-off rules |
| `Closr.Business.Inbox.Channels` | `IChannel`, `SimulatorChannel`, `ChannelFactory` |
| `Closr.Business.Customers` | `ICustomerService`, customer resolution, merge suggestion, risk flag |
| `Closr.Business.Orders` | `IOrderService`, catalogue lookups, orders, stock, delivery status |

The class names are the skeleton's names. Each module owner fixes the final list of classes in the
DDD.

### 2.3 Dynamic model

Sequence diagram of one incoming message. It covers all three modules and the two outcomes: the
assistant answers, or the chat is handed off to an agent who replies and creates the order.

```mermaid
sequenceDiagram
  autonumber
  actor Cu as Customer
  participant Ch as SimulatorChannel
  participant In as InboxService
  participant Cs as CustomerService
  participant As as Assistant (IReplyStrategy)
  participant Or as OrderService
  participant Api as Controllers (Closr.Api)
  actor Ag as Agent

  Cu->>Ch: sends message
  Ch->>In: ReceiveMessage(channel, handle, text)
  In->>Cs: ResolveCustomer(channel, handle)
  Cs-->>In: customer (+ risk flag)
  In->>In: find or open conversation, save message

  alt no hand-off rule fires
    In->>As: Suggest(message, conversation)
    As->>Or: GetProductInfo(series, volume)
    Or-->>As: price, stock
    As-->>In: reply + confidence
    alt confident
      In->>Ch: Send(reply)
      Ch-->>Cu: answer
    else not confident
      In->>In: mark "waiting for agent", reason = low confidence
    end
  else asks for a person, complains, or third answer
    In->>In: mark "waiting for agent", save the reason
  end

  Ag->>Api: POST reply
  Api->>In: Reply(conversation, text)
  In->>Ch: Send(text)
  Ch-->>Cu: agent's answer
  Ag->>Api: POST order
  Api->>Or: CreateOrder(customer, items)
  Or->>Cs: IsRisky(customer)
  Cs-->>Or: risk flag
  Or->>Or: check and reduce stock
  Or-->>Api: order created
  Api-->>Ag: order shown
```

The whole flow up to delivery is: message → answer or hand-off → order → delivered or refused.
When an order is marked refused, `OrderService` tells `CustomerService`, which raises the risk flag
shown before that customer's next order.

The operation names are provisional. Each module owner fixes them in the module's interface
(sections 2.4–2.6).

### 2.4 Module Inbox

_Module owner: Olti Ramadani. The owner writes the DeSCRIPTR description and the interface._

### 2.5 Module Customers

_Module owner: Edmond Mehmeti. The owner writes the DeSCRIPTR description and the interface._

### 2.6 Module Orders

_Module owner: Drilon Hysenaj_

The Orders module keeps the shop's catalogue and the orders made in chats. It answers questions
about price and stock, creates cash-on-delivery orders, keeps stock correct, and follows each
order until it is delivered or refused. Figure 2.6-1 shows its structure.

```mermaid
classDiagram
  class IOrderService {
    <<interface>>
    +GetProductInfo(series : string, volume : int) ProductInfo
    +CreateOrder(customerId : Guid, lines : OrderLine[*], address : string, phone : string, riskAcknowledged : bool) OrderInfo
    +HandToCourier(orderId : Guid)
    +RecordDelivery(orderId : Guid, outcome : DeliveryOutcome)
    +GetOrderStatus(orderId : Guid) OrderStatus
    +ListOrders(status : OrderStatus[0..1]) OrderInfo[*]
    +FindOrdersByCustomer(customerId : Guid) OrderInfo[*]
    +ListSeries() string[*]
    +ListProducts() ProductInfo[*]
  }
  class OrderService
  class Product
  class Order
  class OrderItem
  IOrderService <|.. OrderService
  OrderService ..> Product : uses
  OrderService ..> Order : uses
  Order *-- "1..*" OrderItem : contains
  OrderItem --> "1" Product : refers to
```
_Figure 2.6-1 Orders module structure_

#### 2.6.1 Module responsibilities

| Module | Responsibilities |
|:--|:--|
| `IOrderService` / `OrderService` | Provide the façade of the module. Answer price and stock questions, create orders, move orders through their states, keep stock correct. |
| `Product` | Hold one catalogue item: series, volume, price, stock, photo and post link. |
| `Order` | Hold one cash-on-delivery order: customer, address, phone, status, total. |
| `OrderItem` | Hold one line of an order: product, quantity and the price at the time of the order. |
| `ProductInfo`, `OrderInfo` | Carry a copy of a product's or an order's data out of the module. They have no behaviour. `OrderInfo` includes the order number and the order's lines. |

#### 2.6.2 Interface specification

**Services provided.** A violated precondition always throws an exception and changes nothing:

| Problem | Exception |
|:--|:--|
| Bad input, for example an empty address or a quantity of 0 | `ArgumentException` |
| The order or product id does not exist | `KeyNotFoundException` |
| The order is in the wrong state for the operation | `InvalidOperationException` |

| Service | | |
|:--|:--|:--|
| Get product information | Syntax | `GetProductInfo(series : string, volume : int) : ProductInfo` |
| | Pre | `series` is not empty and `volume > 0`. |
| | Post | Returns the price, stock, photo and post link of the volume, or `null` if the shop does not sell it. |
| Create an order | Syntax | `CreateOrder(customerId : Guid, lines : OrderLine[*], address : string, phone : string, riskAcknowledged : bool) : OrderInfo` |
| | Pre | `lines` is not empty, every product exists, every quantity is > 0, `address` and `phone` are not empty. |
| | Post | If every product has enough stock, the order is created in state **Confirmed**, the stock of each product goes down by its quantity and the total is computed. If any product lacks stock, no order is created, no stock changes, and `OutOfStockException` is thrown. If the customer is risky and `riskAcknowledged` is false, no order is created and `RiskNotAcknowledgedException` is thrown. |
| Hand an order to the courier | Syntax | `HandToCourier(orderId : Guid)` |
| | Pre | The order exists and is **Confirmed**. |
| | Post | The order is **WithCourier**. |
| Record the delivery result | Syntax | `RecordDelivery(orderId : Guid, outcome : DeliveryOutcome)` |
| | Pre | The order exists and is **WithCourier**. |
| | Post | The order is **Delivered** or **Refused**. On **Refused** the stock is returned. In both cases the result is sent to the Customers module with the order number. |
| Get an order's status | Syntax | `GetOrderStatus(orderId : Guid) : OrderStatus` |
| | Pre | None. |
| | Post | Returns the current status, or `null` if the order does not exist. |
| List orders | Syntax | `ListOrders(status : OrderStatus[0..1]) : OrderInfo[*]` |
| | Pre | None. |
| | Post | Returns the orders in that status, newest first, or every order if no status is given. |
| Find a customer's orders | Syntax | `FindOrdersByCustomer(customerId : Guid) : OrderInfo[*]` |
| | Pre | None. |
| | Post | Returns the customer's orders, newest first. The list is empty if the customer has no orders. |
| List the series | Syntax | `ListSeries() : string[*]` |
| | Pre | None. |
| | Post | Returns the name of every series in the catalogue, once each, in alphabetical order. |
| List the products | Syntax | `ListProducts() : ProductInfo[*]` |
| | Pre | None. |
| | Post | Returns every volume in the catalogue with its price and stock, by series and then by volume. Volumes with stock 0 are included. |

**Services required.**
- `ICustomerService.IsRisky(customerId) : bool`: is this customer flagged for refused parcels?
- `ICustomerService.RecordOrderOutcome(customerId, orderNumber, outcome)`: store a delivered or refused result, which raises the risk flag on a refusal. The order number lets the flag say which order was refused.
- `DeliveryOutcome` (Delivered or Refused), the type of `outcome`. It is defined in the Customers module.
- `Closr.Data.Orders` repositories for products and orders.

**Usage guide.** Inbox calls only the lookups, for the assistant's answers: `ListSeries` to find
which series a message is about, then `GetProductInfo` for its price and stock. For "where is my
order?" it calls `FindOrdersByCustomer`, and the first order in the list is the latest one.
`GetOrderStatus` is for a caller that already has the order's id. The agent's pages call the other
operations through `Controllers/Orders`. An order always moves Confirmed → WithCourier → Delivered
or Refused, so `HandToCourier` must come before `RecordDelivery`.

#### 2.6.3 Order states

Figure 2.6-2 shows the life of an order. Each transition is one operation of `IOrderService`.

```mermaid
stateDiagram-v2
  [*] --> Confirmed : CreateOrder [enough stock] / reduce stock
  Confirmed --> WithCourier : HandToCourier
  WithCourier --> Delivered : RecordDelivery(Delivered) / tell Customers
  WithCourier --> Refused : RecordDelivery(Refused) / return stock, tell Customers
  Delivered --> [*]
  Refused --> [*]
```
_Figure 2.6-2 Order states_

| State | Meaning |
|:--|:--|
| **Confirmed** | The agent created the order in the chat. The stock is already reserved. |
| **WithCourier** | The shop gave the parcel to the courier. |
| **Delivered** | The customer took the parcel and paid in cash. Final state. |
| **Refused** | The customer did not take the parcel. The stock is back and the customer is flagged. Final state. |

#### 2.6.4 Design rationale

- **One façade, `IOrderService`.** Inbox and the controllers see only this interface,
  never `Product` or `Order` directly. The classes inside the module can change without touching
  the other modules (information hiding).
- **The operations return `ProductInfo` and `OrderInfo`, not `Product` and `Order`.** The stored
  classes belong to the data layer, and in a strict layered style the API may not see them. A copy
  also means that a caller cannot change the stock or a status without going through `IOrderService`.
- **The catalogue is read-only.** The demo catalogue is loaded with the database, and the stock page
  only shows it. Stock changes only through orders, so one rule protects it. Adding and editing
  volumes can come later as new operations.
- **Stock goes down when the order is created, not when it goes to the courier.** Two agents can
  sell the last copy of a volume in two chats at the same time. If the stock went down later, both orders
  would be accepted and one could not be sent. Reducing it in `CreateOrder` makes the second order
  fail with `OutOfStockException` while the customer is still in the chat.
- **`OrderItem` keeps the price of the moment.** When the shop changes a price, old orders keep the
  total the customer agreed to.
- **The risk flag belongs to Customers.** Orders asks `IsRisky` and reports each result with
  `RecordOrderOutcome`; it does not keep its own copy. The dependency goes one way only, Orders →
  Customers, so there is no cycle between the modules.
- **A risky customer is a warning, not a block.** Some refusals have a good reason, so the agent
  decides. `riskAcknowledged` makes the agent confirm that the warning was seen.
- **No online payment states.** Every order is cash on delivery (section 1.5), so the life of an
  order ends at the door: Delivered or Refused.

#### 2.6.5 Collaborations

| Caller | Calls | When |
|:--|:--|:--|
| Inbox | `IOrderService.ListSeries`, `GetProductInfo` | The customer asks about a price or stock. |
| Inbox | `IOrderService.FindOrdersByCustomer`, `GetOrderStatus` | The customer asks about an order. |
| `Controllers/Orders` | `ListProducts`, `CreateOrder` | The agent opens the stock page or creates an order in the chat. |
| `Controllers/Orders` | `ListOrders`, `HandToCourier`, `RecordDelivery` | The agent works on the orders page. |
| `Controllers/Orders` | `FindOrdersByCustomer` | The agent looks at a customer's earlier orders. |
| Orders | `ICustomerService.IsRisky` | Before an order is created. |
| Orders | `ICustomerService.RecordOrderOutcome` | A parcel is delivered or refused. |

#### 2.6.6 Properties

- **Correctness:** the stock of a product never goes below 0, even when two agents order at the same time.
- **Reliability:** saving the order and reducing the stock happen in one database transaction, so
  either both happen or neither does.
- **Performance:** when a product is out of stock, the agent gets the answer within 1 s (section 3.1).

## 3. Quality attributes and utility tree

The utility tree goes from the root, **Utility**, to the quality attributes and then to concrete
scenarios. Every scenario is rated with a pair **(importance, difficulty)**, each H, M or L.
Each member adds at least two scenarios, for their own module.

```mermaid
flowchart LR
  U((Utility)) --> P[Performance]
  U --> A[Availability]
  U --> M[Modifiability]
  U --> C[Correctness]
  U --> Us[Usability]
  U --> S[Security]
```

| Quality attribute | Refinement | Scenario | (Imp., Diff.) | Member |
|:--|:--|:--|:-:|:--|
| Performance | Answer time | _to be added_ | | |
| Availability | Assistant fallback | _to be added_ | | |
| Modifiability | New channel | _to be added_ | | |
| Correctness | Stock and orders | Two agents create an order for the last copy of a manga volume at the same moment, in two chats. Exactly one order is created; the other agent gets "out of stock" within 1 s, and the stock never goes below 0. | (H, M) | Drilon |
| Correctness | Refused parcels | The shop records a parcel as refused. In the same operation the stock of every item goes back up and the customer is flagged, so the next order for that customer shows the risk warning in 100% of cases. | (H, L) | Drilon |
| Usability | Agent hand-off | _to be added_ | | |
| Security | Agent login, API key | _to be added_ | | |

Ideas ready to be taken:

- Adding a channel takes one new class behind `IChannel` and no change to `InboxService`.
- The model is unavailable, and the keyword rules answer instead.

### 3.1 Scenario in detail

One scenario is written out in full: initial state → activity → final state, with a measurable
target. The chosen scenario is **Correctness → Stock and orders** (Orders module).

| Part | Description |
|:--|:--|
| Source | Two agents of the same shop, each in a different chat. |
| Stimulus | Both press "Create order" for the same product at the same moment. |
| Artifact | `IOrderService.CreateOrder` and the `Product` stock in the database. |
| Environment | Normal operation, two agents logged in. |
| Initial state | The product "One Piece, volume 3" has stock = 1. There are no open orders for it. |
| Activity | Both requests reach `OrderService.CreateOrder`. Each checks the stock and reduces it inside one database transaction that locks the product row, so the second request waits for the first. |
| Final state | One order is **Confirmed** and the stock is 0. The second request finds stock 0, creates no order and throws `OutOfStockException`; that agent sees "out of stock" and can offer another volume in the chat. |
| Response measure | Over 100 test runs with two parallel requests: exactly one order each time, stock never below 0, and the second agent gets the answer within 1 s. |

## 4. Mapping between models

The conceptual model (Phase 1) has ten classes. Each class belongs to exactly one module, and the
module owns its data in the data layer. No module reads another module's tables; it asks the other
module's service.

| Conceptual class | Module | Business package | Data package |
|:--|:--|:--|:--|
| Agent | Inbox | `Closr.Business.Inbox` | `Closr.Data.Inbox` |
| Conversation | Inbox | `Closr.Business.Inbox` | `Closr.Data.Inbox` |
| Message | Inbox | `Closr.Business.Inbox` | `Closr.Data.Inbox` |
| ReplySuggestion | Inbox | `Closr.Business.Inbox.Assistant` | `Closr.Data.Inbox` |
| Customer | Customers | `Closr.Business.Customers` | `Closr.Data.Customers` |
| ChannelIdentity | Customers | `Closr.Business.Customers` | `Closr.Data.Customers` |
| RiskFlag | Customers | `Closr.Business.Customers` | `Closr.Data.Customers` |
| Product | Orders | `Closr.Business.Orders` | `Closr.Data.Orders` |
| Order | Orders | `Closr.Business.Orders` | `Closr.Data.Orders` |
| OrderItem | Orders | `Closr.Business.Orders` | `Closr.Data.Orders` |

The static and dynamic models match: every arrow between modules in the package diagram (2.2) is a
call in the sequence diagram (2.3).

| Dependency | Used for | Call in the sequence diagram |
|:--|:--|:--|
| Inbox → Customers | Who is writing? | `ResolveCustomer` |
| Inbox → Orders | Price, stock and order status in the answer | `GetProductInfo` |
| Orders → Customers | Risk check before an order, risk flag after a refusal | `IsRisky` |

The software classes that are not in the conceptual model (`IChannel`, `SimulatorChannel`,
`ChannelFactory`, `IReplyStrategy`, `KeywordReplyStrategy`) belong to the Inbox module. They were
left out of the conceptual model on purpose, because they describe the solution and not the
problem domain.

## 5. Architectural design rationale

### 5.1 The problem and the constraints

- Three members, three modules, about two weeks. Each member builds one module from the controller
  to the database, so the design must split cleanly by module.
- Modules are not separate applications (course requirements, 3.2), and MVC is not allowed.
- The system is interactive: every action by the agent or the customer is a request that waits for
  an answer.
- Channels will change. The project uses a simulator, and real channels come later, so adding a
  channel must not touch the inbox logic.
- The business rules (hand-off, stock, risk) must be testable without a web server or a database.

### 5.2 Alternatives considered

| Style | Why it was not chosen |
|:--|:--|
| Hexagonal / Clean | Good for swapping channels, but ports and use-case layers for every module are more ceremony than the time allows. The useful part is kept: channels sit behind an adapter (`IChannel`). |
| Event-driven | Agent actions are request and response. Event flows are hard to trace and debug, and would hide the order of steps the demo has to show. |
| Shared-data | Modules would couple through shared tables, so one member's schema change would break another member's module. |
| Pipe-and-filter | Suits batch processing, not an interactive inbox where an agent takes over mid-conversation. |
| Microservices | The course requirements say modules are not separate applications; it would also add deployment work with no benefit at this size. |
| MVC | Not allowed by the course. |

### 5.3 Why strict layered

- **It splits by module and by layer at the same time.** Each member owns one vertical slice, and
  the layers are the same for everyone.
- **The compiler enforces it.** The layers are separate projects with one-way references, so a
  wrong call does not build. This keeps the design honest without code reviews.
- **The rules live in one place.** Business rules sit in `Closr.Business` and can be unit tested
  with fake repositories.
- **It leaves room to grow.** New channels come in as new `IChannel` adapters chosen by the factory,
  and a new reply strategy (for example a language model) comes in behind `IReplyStrategy`, with
  the keyword rules kept as the fallback.

The four design patterns that support this (Façade, Adapter, Factory Method, Strategy) are
described in the DDD.
