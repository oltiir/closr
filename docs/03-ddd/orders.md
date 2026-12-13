# Closr – Detailed Design: Orders

This part of the detailed design covers the Orders module: the catalogue, the orders made in chats
and their delivery. The architecture of the module is in SAD section 2.6. The database class that
all modules share is in [shared-data-access.md](shared-data-access.md).

## 1. Mid-level design models

### 1.1 Class diagram

_To be added: Figure 1, Orders design classes._

The module runs through the three layers, and each layer uses only the one below it.

### 1.2 Interaction diagram: creating an order

_To be added: Figure 2, `CreateOrder` with the risk and out-of-stock branches._

`OrderService` asks about the risk first and touches the stock last. If the agent has not confirmed
the warning for a risky customer, the operation stops before anything is written.

### 1.3 State diagram

_To be added: Figure 3, order states (the same as SAD Figure 2.6-2)._

### 1.4 DeSCRIPTR

#### Decomposition

| Class | Layer | Kind |
|:--|:--|:--|
| `OrdersController` | Api | Controller |
| `IOrderService` | Business | Interface, the façade of the module |
| `OrderService` | Business | Class, implements `IOrderService` |
| `ProductInfo`, `OrderInfo`, `OrderItemInfo`, `OrderLine` | Business | Records |
| `OrderStatus` | Business | Enumeration: Confirmed, WithCourier, Delivered, Refused |
| `OutOfStockException`, `RiskNotAcknowledgedException` | Business | Exceptions |
| `IProductRepository`, `IOrderRepository` | Data | Interfaces |
| `ProductRepository`, `OrderRepository` | Data | Classes, implement the interfaces above |
| `Product`, `Order`, `OrderItem` | Data | Stored classes |
| `OrderState` | Data | Enumeration, the stored form of `OrderStatus` |

#### States and transitions

Only `Order` has states that matter outside the class. Every other class behaves the same way at any
time. An order starts as **Confirmed** and ends as **Delivered** or **Refused**; no transition goes
back.

| From | Operation | To | Side effect |
|:--|:--|:--|:--|
| – | `CreateOrder` | Confirmed | Stock goes down |
| Confirmed | `HandToCourier` | WithCourier | – |
| WithCourier | `RecordDelivery(Delivered)` | Delivered | Customers is told |
| WithCourier | `RecordDelivery(Refused)` | Refused | Stock is returned, Customers is told |

#### Collaborations

| Who | Asks | For what |
|:--|:--|:--|
| `OrdersController` | `IOrderService` | Every request about products and orders |
| Inbox module | `IOrderService` | Price, stock and order status for the assistant's answers |
| `OrderService` | `ICustomerService` | Is the customer risky? Record a delivered or refused parcel |
| `OrderService` | `IProductRepository` | Find products and their prices |
| `OrderService` | `IOrderRepository` | Save an order together with the stock change, read orders, change the state |

#### Responsibilities

| Class | Responsibility |
|:--|:--|
| `OrdersController` | Turn HTTP requests into calls to `IOrderService` and the results into JSON. It holds no rules. |
| `OrderService` | Check the input, apply the order rules, compute the total, and copy stored data into records. |
| `ProductRepository` | Read the catalogue. |
| `OrderRepository` | Read and write orders. Keep an order and its stock change in one database transaction. |
| `Product` | Keep the series, volume, price, stock, photo and post link of one volume. |
| `Order` | Keep the number, customer, address, phone, state, total and time of one order, with its items. |
| `OrderItem` | Keep the product, the quantity and the unit price at the time of the order. |
| `ProductInfo`, `OrderInfo`, `OrderItemInfo` | Carry data out of the module. |
| `OrderLine` | Carry one requested product id and quantity into `CreateOrder`. |

#### Interfaces

`IOrderService` is specified in SAD section 2.6.2. Inside the module, `OrderService` uses these two:

| Interface | Operations |
|:--|:--|
| `IProductRepository` | `Get(id) : Product[0..1]` · `Find(series, volume) : Product[0..1]` · `List() : Product[*]` · `ListSeries() : string[*]` |
| `IOrderRepository` | `TryCreate(order, out missing : Product[0..1]) : bool` · `Get(id) : Order[0..1]` · `List(state : OrderState[0..1]) : Order[*]` · `ListByCustomer(customerId) : Order[*]` · `HandToCourier(id) : bool` · `MarkDelivered(id) : bool` · `MarkRefusedAndReturnStock(id) : bool` |

`TryCreate` returns false when a product lacks stock, and `missing` says which one. The three
operations that change the state return false when the order is not in the state they start from.

#### Properties

- **Correctness:** the stock never goes below 0, even when two agents order the last copy at the
  same time (SAD section 3.1).
- **Reliability:** an order and its stock change are saved together or not at all.
- **Performance:** an agent who orders a sold-out volume gets the answer within 1 s.
- **Testability:** `OrderService` depends only on interfaces, so its rules can be tested with fakes,
  without a database.

#### Relationships

- `OrderService` implements `IOrderService`; the two repositories implement their interfaces.
- `Order` is composed of one or more `OrderItem`s. An item does not exist without its order.
- Each `OrderItem` refers to one `Product`. A product can be in many items, or in none.
- `Order` keeps only the customer's id. The `Customer` class belongs to the Customers module.
- The module depends on Customers through `ICustomerService`. Customers does not depend on Orders.
- `OrderState` is separate from `OrderStatus` because `Closr.Data` cannot use a type from the layer
  above it. `OrderService` converts between the two.
