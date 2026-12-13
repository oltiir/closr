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

## 2. Low-level design models

### 2.1 Operation specifications

These are the operations of `OrderService`, the class behind `IOrderService`. Controllers and the
Inbox module call them only through the interface.

Rules for all operations:

- A violated precondition throws the exception named in the specification, and nothing is saved.
- Bad input is checked first, then whether the id exists, then the state of the order.
- "Nothing found" is not an error for a lookup. It returns `null` or an empty list.

#### Operations that change data

| | |
|:--|:--|
| **Class** | `OrderService` |
| **Signature** | `CreateOrder(customerId : Guid, lines : OrderLine[*], address : string, phone : string, riskAcknowledged : bool) : OrderInfo` |
| **Description** | Creates a cash-on-delivery order for a customer and takes its products out of the stock. |
| **Behavior** | **pre:** `lines` is not empty and every quantity is > 0.<br>**pre:** `address` and `phone` are not empty.<br>**pre:** every `ProductId` in `lines` is in the catalogue.<br>**post:** a new order exists in state **Confirmed**, with the next order number and the current time.<br>**post:** each item keeps the product's price at this moment, and total = Σ quantity × unit price.<br>**post:** the stock of each product is lower by the ordered quantity and is still ≥ 0.<br>**post:** the new order is returned as an `OrderInfo`. |
| **If a precondition is violated** | Bad input: `ArgumentException`. Unknown product: `KeyNotFoundException`. |
| **Other outcomes** | The customer is risky and `riskAcknowledged` is false: `RiskNotAcknowledgedException(customerId)`.<br>A product does not have enough stock: `OutOfStockException(series, volume)` for the first such product.<br>In both cases no order is saved and no stock changes. The risk is checked before the stock. |

Low stock and a risky customer are not preconditions. The caller cannot rule them out before the
call, because another agent can take the last copy in between. They are normal outcomes that the
agent sees and reacts to, so each one has its own exception.

| | |
|:--|:--|
| **Class** | `OrderService` |
| **Signature** | `HandToCourier(orderId : Guid)` |
| **Description** | Records that the shop gave the parcel to the courier. |
| **Behavior** | **pre:** the order exists.<br>**pre:** the order is **Confirmed**.<br>**post:** the order is **WithCourier**. The stock does not change, because it went down when the order was created. |
| **If a precondition is violated** | Unknown order: `KeyNotFoundException`. Any other state: `InvalidOperationException`. |

| | |
|:--|:--|
| **Class** | `OrderService` |
| **Signature** | `RecordDelivery(orderId : Guid, outcome : DeliveryOutcome)` |
| **Description** | Records how the delivery ended and tells the Customers module. |
| **Behavior** | **pre:** `outcome` is `Delivered` or `Refused`.<br>**pre:** the order exists.<br>**pre:** the order is **WithCourier**.<br>**post:** if `outcome` is `Delivered`, the order is **Delivered** and the stock does not change.<br>**post:** if `outcome` is `Refused`, the order is **Refused** and the stock of each product is higher by the ordered quantity.<br>**post:** `ICustomerService.RecordOrderOutcome` was called once, with the order's customer, its number and the outcome. |
| **If a precondition is violated** | Bad input: `ArgumentException`. Unknown order: `KeyNotFoundException`. Any other state: `InvalidOperationException`, so a parcel cannot be recorded twice and the stock cannot be returned twice. |

#### Lookups

Lookups only read. After each one, the stored data is the same as before.

| | |
|:--|:--|
| **Class** | `OrderService` |
| **Signature** | `GetProductInfo(series : string, volume : int) : ProductInfo` |
| **Description** | Finds one volume, for the assistant's answers about price and stock. |
| **Behavior** | **pre:** `series` is not empty and `volume` > 0.<br>**post:** returns the volume with its current price and stock, or `null` if the shop does not sell it. A volume with stock 0 is returned, so the assistant can tell "sold out" from "we do not sell it". |
| **If a precondition is violated** | `ArgumentException`. |

| | |
|:--|:--|
| **Class** | `OrderService` |
| **Signature** | `GetOrderStatus(orderId : Guid) : OrderStatus` |
| **Description** | Tells where one order is now. |
| **Behavior** | **pre:** none.<br>**post:** returns the order's current state, or `null` if the order does not exist. |

| | |
|:--|:--|
| **Class** | `OrderService` |
| **Signature** | `ListOrders(status : OrderStatus[0..1]) : OrderInfo[*]` |
| **Description** | Lists orders for the orders page. |
| **Behavior** | **pre:** none.<br>**post:** returns the orders in state `status`, or all orders if `status` is not given, newest first. The list is empty if there are none. |

| | |
|:--|:--|
| **Class** | `OrderService` |
| **Signature** | `FindOrdersByCustomer(customerId : Guid) : OrderInfo[*]` |
| **Description** | Lists one customer's orders, for "where is my order?" and for the agent. |
| **Behavior** | **pre:** none.<br>**post:** returns the customer's orders, newest first. The list is empty if the customer has no orders or is not known. |

| | |
|:--|:--|
| **Class** | `OrderService` |
| **Signature** | `ListSeries() : string[*]` |
| **Description** | Lists the series names, so the assistant can recognise one in a message. |
| **Behavior** | **pre:** none.<br>**post:** returns each series name in the catalogue once, in alphabetical order. |

| | |
|:--|:--|
| **Class** | `OrderService` |
| **Signature** | `ListProducts() : ProductInfo[*]` |
| **Description** | Lists the whole catalogue, for the stock page and the order form. |
| **Behavior** | **pre:** none.<br>**post:** returns every volume with its current price and stock, sorted by series and then by volume. Volumes with stock 0 are included. |

### 2.2 Packaging

| Package | Contents | Visible to |
|:--|:--|:--|
| `Closr.Api/Controllers/Orders` | `OrdersController` | The frontend, over HTTP |
| `Closr.Business/Orders` | `IOrderService`, `OrderService`, the records, `OrderStatus`, the two exceptions | `Closr.Api` and the other modules, through `IOrderService` |
| `Closr.Data/Orders` | The repositories with their interfaces, the stored classes, `OrderState`, the table setup | `Closr.Business.Orders` only |
| `frontend/src/modules/orders` | The order form, the orders page and the stock page | The other screens |

`OrderService` and the repositories are registered as scoped services, so one HTTP request uses one
database session.

### 2.3 Algorithm: creating an order without overselling

`CreateOrder` first checks the input, reads the products and asks Customers about the risk. Then
`OrderRepository.TryCreate` does the following in one database transaction:

1. Begin the transaction.
2. For each line, in the order of the product ids, run:

   ```sql
   UPDATE orders.products
   SET stock = stock - @quantity
   WHERE id = @productId AND stock >= @quantity;
   ```

3. If a line changed 0 rows, that product lacks stock. Roll back and return false with the product.
   `OrderService` throws `OutOfStockException(series, volume)`.
4. Insert the order as Confirmed, with its items and the total.
5. Commit and return true.

**Why the stock stays correct.** The check and the change are one statement. When two agents order
the last copy, PostgreSQL locks the product row for the first one. The second waits, then checks the
condition again on the new value, finds stock 0 and changes no row.

**Why the lines are sorted.** Two orders with the same two products in opposite order could each
wait for the other. With one fixed order this cannot happen.

`MarkRefusedAndReturnStock` works the same way: one transaction changes the state only if the order
is still WithCourier, and then adds each quantity back to the stock.

### 2.4 Data structures

The tables are in the PostgreSQL schema `orders`.

| Table | Columns | Rules |
|:--|:--|:--|
| `products` | id, series, volume, price, stock, photo_url, post_url | (series, volume) is unique · stock ≥ 0 |
| `orders` | id, number, customer_id, address, phone, status, total, created_at | number is unique and given by the database |
| `order_items` | id, order_id, product_id, quantity, unit_price | quantity > 0 · deleted together with its order |

The rule stock ≥ 0 is a safety net. The algorithm in 2.3 already keeps it, but the database would
also reject any other code that broke it. `customer_id` has no foreign key, because the customers
table belongs to another module.

## 3. Mapping between models

**Conceptual model to classes**

| Concept | Stored class | Given to callers as |
|:--|:--|:--|
| Product | `Product` | `ProductInfo` |
| Order | `Order` | `OrderInfo` |
| OrderItem | `OrderItem` | `OrderItemInfo` |

**SAD module to packages**

| SAD | Packages |
|:--|:--|
| Module Orders (section 2.6) | `Closr.Api/Controllers/Orders`, `Closr.Business/Orders`, `Closr.Data/Orders`, `frontend/src/modules/orders` |

The other classes are not in the conceptual model, because they belong to the solution and not to the
shop's world.

## 4. Detailed design rationale

- **One conditional `UPDATE` instead of read, check, write.** Reading the stock first and writing it
  later leaves a gap in which another agent can sell the same copy. A lock in the C# code would close
  the gap only while a single copy of the API is running.
- **`TryCreate` returns false instead of throwing.** The data layer reports what happened, and the
  business layer decides what it means. `OutOfStockException` stays a business rule.
- **The total is stored.** It is what the courier has to collect, so it must not change when a price
  changes later.
- **The order number is separate from the id.** People say "order 1047" in a chat. The id is for the
  program.
- **Customers is told after the order is saved.** A customer is never flagged for a refusal that was
  not recorded. The price is that if the call to Customers fails, the order is Refused but the flag
  is missing. This is accepted, because both modules run in one application and use one database.

## 5. Glossary

| Term | Meaning |
|:--|:--|
| Volume | One book of a manga series. In the shop, one product. |
| Cash on delivery | The customer pays the courier in cash when the parcel arrives. |
| Refused | The customer did not take the parcel, so it goes back to the shop. |
| Risky customer | A customer with a risk flag for a refused parcel. |
| Oversell | Accepting orders for more copies than the shop has. |
