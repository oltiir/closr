# Closr – Demo script

Each member presents the steps of their own module. The demo starts from an empty database, so the
numbers below are the same in every run.

## Before the demo

1. From the repo root, reset the database:

   ```bash
   docker compose down -v
   docker compose up -d
   ```

2. Start the API and the frontend (see "Run it locally" in the README).
3. Open http://localhost:5024/health and check that it says `Healthy`.
4. Open two browser windows: one for the agent, one for the simulator.

## Steps

| # | Screen | Presenter | What we do | What must show |
|:-:|:--|:--|:--|:--|
| 1 | Login | Drilon | Log in as the agent Era. | The inbox opens. |
| 2 | Simulator, Inbox | Olti | As Blerim (WhatsApp), write "Sa kushton Naruto 1?", then "A e keni Naruto 3?". | The assistant answers with the price of volume 1 and says that volume 3 is not in stock. |
| 3 | Simulator, Inbox | Olti | As Arta (Instagram), ask for One Piece 3 and 4, then write "A arrijnë deri të shtunën?". | The first questions are answered. The last one is handed off, because the assistant can't answer it. The risk warning shows next to the chat. |
| 4 | Inbox, order form | Drilon | Era takes Arta's chat, replies, and creates an order for One Piece 3 and One Piece 4. She confirms the risk warning. | Order #1047 is created, with a total of €15.00. Stock goes 4 → 3 for volume 3 and 2 → 1 for volume 4. Arta gets a message about the order in the simulator. |
| 5 | Simulator, Inbox | Olti | As Liridona, write "Dua të flas me një njeri". | The chat is handed off, with the reason "asked for a person". |
| 6 | Orders, Stock | Drilon | Mark order #1044 as refused. | The order is Refused. Stock of Naruto 1 goes 4 → 5, and Blerim is flagged. |
| 7 | Customers | Edmond | Open blerim_g and add the phone number 049 000 222. Compare the two profiles and merge them. | Closr suggests the merge. Afterwards there is one profile with both accounts. |
| 8 | Order form, two windows | Drilon | In two chats, order the last copy of Attack on Titan 1 at the same time. | One order is created. The other window says "out of stock", and the stock is 0. |
| 9 | Inbox, Simulator | Olti | Resolve a chat, then write a new message in it as the customer. | The chat opens again and is back with the assistant. |
| 10 | Stock, Simulator | Drilon | Edit Attack on Titan 1 and set 3 copies. Then, as Blerim (WhatsApp), write "A e keni Attack on Titan 1?". | The stock is 3, and the assistant answers with the new number. |

## Second run

Step 11: reset the database and run steps 1–10 again without internet. Everything must work the same
way, because the assistant uses the keyword rules and needs no outside service.

## What each part proves

| Steps | Shows | In the documents |
|:--|:--|:--|
| 2, 3, 5, 9 | The assistant answers the easy questions and hands off the rest | 5.2 |
| 4, 8 | An order in the chat takes real stock, and the last copy is sold only once | 5.4, 6.2 |
| 4, 6 | A refused parcel returns the stock and warns the agent next time | 5.4.3 |
| 7 | One customer with two accounts becomes one profile | 5.3 |
