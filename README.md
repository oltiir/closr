<div align="center">

# Closr

**One inbox for shops that sell in chats.**

The assistant answers the easy questions, a person takes the rest,<br>
and the chat becomes an order.

![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-512BD4?logo=dotnet&logoColor=white)
![React](https://img.shields.io/badge/React-20232A?logo=react&logoColor=61DAFB)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?logo=postgresql&logoColor=white)

Course project · Dizajni i Sistemit të Softuerit · UBT 2026

</div>

---

## Why Closr

Small shops sell on Instagram, Facebook and WhatsApp, and keep their orders in a notebook.
Closr connects the chat, the customer and the order.

| 🛒 Order in the chat | 📦 Answers from live stock | 🚩 Risk flag |
|:--|:--|:--|
| The agent creates the cash-on-delivery order inside the conversation, and stock goes down. | Price, stock and order status come from the catalogue, not from fixed text. | A customer who refused a parcel is flagged before their next order. |

> [!NOTE]
> The channels are simulated in this project. Closr does not connect to the real Instagram or WhatsApp.

## How it works

```mermaid
flowchart LR
  M([Message]) --> R{Hand-off<br/>rule fires?}
  R -- no --> A{Can the assistant<br/>answer?}
  A -- yes --> S([Answer sent])
  A -- no --> W[Waiting for agent]
  R -- yes --> W
  W --> G[Agent replies and<br/>creates the order]
  G --> O([Delivered or refused])
```

The assistant handles **price, stock and order status**. It hands off when the customer **asks for a
person**, **complains**, it has **already answered three times**, or it **can't answer**.

## Modules

One module per member. Each runs through all three layers.

```mermaid
flowchart LR
  I[Inbox] -- who is this? --> C[Customers]
  I -- price, stock, status --> O[Orders]
  O -- risky customer? --> C
```

| Module | What it does | Model classes |
|:--|:--|:--|
| **Inbox** | One inbox, the assistant, hand-off, agent replies | Agent · Conversation · Message |
| **Customers** | One profile across channels, merge suggestion, risk flag | Customer · ChannelIdentity · RiskFlag |
| **Orders** | Products and stock, order in the chat, delivery status | Product · Order · OrderItem |

## Architecture

**Strict layered.** A layer calls only the layer below it. The layers are separate .NET projects, and
references go only downwards, so a lower layer can't call an upper one.

```mermaid
flowchart TB
  A[Closr.Api · controllers] --> B[Closr.Business · services and rules] --> D[Closr.Data · repositories, PostgreSQL]
```

| Pattern | Where |
|:--|:--|
| Façade | Each module's `I*Service` |
| Adapter | Every channel behind `IChannel` |
| Factory | `ChannelFactory` chooses the channel adapter |
| Strategy | How the assistant finds its reply, behind `IReplyStrategy` |

## Team

Each member commits their own module from their own account.

| Member | GitHub | Module | Packages / classes |
|:--|:--|:--|:--|
| Olti Ramadani | [@oltiir](https://github.com/oltiir) | Inbox | `Closr.Api/Controllers/Inbox`, `Closr.Business.Inbox` (with `.Assistant` and `.Channels`), `Closr.Data.Inbox`, `frontend/src/modules/inbox` · Agent, Conversation, Message, `IInboxService`, `HandOffRules`, `IReplyStrategy`, `IChannel`, `ChannelFactory` |
| Drilon Hysenaj | [@drilonhysenaj](https://github.com/drilonhysenaj) | Orders | `Closr.Api/Controllers/Orders`, `Closr.Business.Orders`, `Closr.Data.Orders`, `frontend/src/modules/orders` · Product, Order, OrderItem, `IOrderService`, `OrderService`, `IProductRepository`, `IOrderRepository`, `OutOfStockException`, `RiskNotAcknowledgedException` |
| Edmond Mehmeti | [@edmondubt](https://github.com/edmondubt) | Customers | `Closr.Api/Controllers/Customers`, `Closr.Business.Customers`, `Closr.Data.Customers`, `frontend/src/modules/customers` · Customer, ChannelIdentity, RiskFlag, MergeSuggestion, `ICustomerService`, `PhoneNumber` |

Login, configuration, the channel simulator and the project skeleton are shared work.

## Progress

Work follows the order the course requires. The model, the SAD and the DDD are in one project document,
handed in together with the link to this repository. [`docs/`](docs) holds the conceptual model, the shared data access design and the demo script.

| | Deliverable | Where | Status |
|:-:|:--|:--|:--|
| 1 | Conceptual model | Project document | 🟢 written |
| 2 | Architecture document (SAD) | Project document | 🟡 shared part and Inbox written, Customers and Orders to do |
| 3 | Detailed design document (DDD) | Project document | 🟡 Inbox written, Customers and Orders to do |
| 4 | Implementation | `backend/` · `frontend/` | 🟡 Orders, Customers, Inbox, login and the pages written; the order form and the real customers still to connect in the Inbox |

## Run it locally

Each member runs their own copy, with their own database in Docker.

**You need:** [Docker Desktop](https://www.docker.com/products/docker-desktop/) (on Linux, Docker
Engine with the Compose plugin), the [.NET 10 SDK](https://dotnet.microsoft.com/download) and
[Node.js](https://nodejs.org) 20.19+ or 22.12+.

```bash
# 1. Start the database (from the repo root)
docker compose up -d

# 2. Start the API (http://localhost:5024)
cd backend
dotnet run --project Closr.Api

# 3. Start the frontend (http://localhost:5173), in a second terminal
cd frontend
npm install
npm run dev
```

The database is PostgreSQL 18 on `localhost:5432`, with database, user and password all `closr`.
These are local-only settings: the port is open to your own machine, not the network. The API
reads them from `ConnectionStrings:Closr` in `backend/Closr.Api/appsettings.Development.json`.

| To… | Run |
|:--|:--|
| Check the database is up | `docker compose ps` (status shows `healthy`) |
| Check the API reaches it | open http://localhost:5024/health (shows `Healthy`) |
| Run the tests | `dotnet test` in `backend/` |
| Open a SQL prompt | `docker compose exec db psql -U closr -d closr` |
| Stop it, keeping the data | `docker compose down` |
| Wipe the data and start over | `docker compose down -v`, then `docker compose up -d` |

**If port 5432 is taken** (for example by a PostgreSQL you installed yourself), copy `.env.example`
to `.env` and set `POSTGRES_PORT=5433`. Then point the API at the new port without editing the
committed file:

```bash
cd backend/Closr.Api
dotnet user-secrets set "ConnectionStrings:Closr" "Host=localhost;Port=5433;Database=closr;Username=closr;Password=closr"
```

User secrets are stored outside the repo, so this stays on your machine.

**Changing the database.** All three modules share one database class, `ClosrDbContext` in
`Closr.Data`. A module adds its tables with one `DbSet` line there and keeps the table setup in its
own folder (`Closr.Data/Inbox`, `/Customers`, `/Orders`). Changes reach the database as migrations,
which go in `Closr.Data/Migrations`. Run these from `backend/`:

```bash
dotnet tool restore     # once: installs the dotnet-ef version this repo uses

git pull                # always pull first: all modules share one migration history
dotnet ef migrations add AddConversations --project Closr.Data --startup-project Closr.Api
```

You don't apply migrations by hand: the API applies any new ones (yours or a teammate's) when it
starts in development. If two people added a migration at the same time, the one who pushes second runs
`dotnet ef migrations remove --project Closr.Data --startup-project Closr.Api`, pulls, and adds theirs again.

## More detail

<details>
<summary><b>The assistant</b></summary>
<br>

The assistant sits behind one interface, `IReplyStrategy`. In this project it uses keyword rules, so it
works offline and without an outside AI model.

- It looks up the price, stock or order status in the Orders module. If it can't find the answer, it
  hands the chat to an agent instead of guessing.
- The hand-off rules are plain code in their own class, `HandOffRules`.

</details>

<details>
<summary><b>Channels</b></summary>
<br>

Every channel is an adapter behind `IChannel`. Adding one means adding one class.

| Channel | Status |
|:--|:--|
| Simulator | In the project. It plays the customer in the demo |
| Instagram · Facebook · WhatsApp | Later. Each needs a business account approved by Meta |
| Web chat | Later. One line of code on the shop's website |

</details>

<details>
<summary><b>Demo data</b></summary>
<br>

A manga shop. A product is one volume, found by series name and volume number.

</details>

<details>
<summary><b>Repository layout</b></summary>
<br>

```
closr/
├── docs/                   Earlier drafts of the model, SAD and DDD · demo script
├── backend/
│   ├── Closr.Api/          Controllers for Inbox, Customers, Orders
│   ├── Closr.Business/     Inbox/ (with Assistant/ and Channels/) · Customers/ · Orders/
│   ├── Closr.Data/         Inbox/ · Customers/ · Orders/
│   └── Closr.Tests/
├── frontend/               src/modules/ inbox · customers · orders
└── docker-compose.yml      PostgreSQL for local development
```

A module has the same folder name in every layer.

</details>

<details>
<summary><b>Out of scope</b></summary>
<br>

Real Instagram, Facebook or WhatsApp connections · online payments · more than one shop · a mobile
app · a courier connection · a full analytics page · email as a channel.

</details>
