# Closr – Software Architecture Document (SAD)

Phase 2 of the course project. The structure follows Fox, Fig. 9-1-2, and the AquaLush SAD example.
The course requirements add a dynamic model and an (importance, difficulty) rating for every
scenario, so this document has both.

> [!NOTE]
> Sections marked **(module owner)** are written and committed by the member who owns that module.
> The other sections are shared work.

## Contents

1. [Product overview](#1-product-overview)
2. [Architectural models](#2-architectural-models)
   - 2.1 Architectural style
   - 2.2 Static model
   - 2.3 Dynamic model
   - 2.4 Module Inbox **(module owner)**
   - 2.5 Module Customers **(module owner)**
   - 2.6 Module Orders **(module owner)**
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

## 2. Architectural models

### 2.1 Architectural style

_To be written._

### 2.2 Static model

_To be written._

### 2.3 Dynamic model

_To be written._

### 2.4 Module Inbox

_Module owner: DeSCRIPTR and interface._

### 2.5 Module Customers

_Module owner: DeSCRIPTR and interface._

### 2.6 Module Orders

_Module owner: DeSCRIPTR and interface._

## 3. Quality attributes and utility tree

_To be written._

## 4. Mapping between models

_To be written._

## 5. Architectural design rationale

_To be written._
