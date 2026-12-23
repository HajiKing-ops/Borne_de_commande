# FastFood Self-Service Ordering Kiosk

FastFood is a Windows desktop kiosk for placing a fast-food order. It was developed as part of the French **BTS SIO SLAM** programme (*Services informatiques aux organisations, Solutions logicielles et applications métiers*). The project demonstrates a database-backed ordering workflow, MVC-style separation in Windows Forms, and transaction-safe stock updates when several kiosks share a database.

The kiosk simulates checkout. The **Valider** button records an order and deducts stock. The application does not process bank payments or collect payment details.

## Features

- Browse a catalogue generated from database records, with local product images, prices and availability.
- Open a product, select a quantity, and see its price update before adding it to the cart.
- View an order number, cart lines and totals. Adding the same product increases its quantity on the existing line. The cart can remove an entire line.
- Validate a nonempty order or explicitly cancel it after confirming. After either operation succeeds, the kiosk creates a new order and reloads the catalogue.
- Run separate kiosk instances against one database. Each instance has its own current order and cart, while all instances share product stock.

## Technology and prerequisites

| Component | Project version or requirement |
| --- | --- |
| OS and UI | Windows with Windows Forms on .NET 10 |
| Language | C# 14 by default for the .NET 10 target. The project does not override `LangVersion`. [C# language versioning](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/language-versioning) |
| Project | SDK-style executable targeting `net10.0-windows`. The project enables nullable reference types and implicit usings. [Project file](FastFood/FastFood.csproj) |
| Data access | ADO.NET with MySQL Connector/NET `MySql.Data` **26.10.0**, restored by NuGet. [Package reference](https://www.nuget.org/packages/MySql.Data/26.10.0) |
| Database | MariaDB or MySQL with InnoDB and enforced `CHECK` constraints. The SQL dump identifies MariaDB **10.4.32** as its source server. [MySQL check constraints](https://dev.mysql.com/doc/refman/8.4/en/create-table-check-constraints.html) |

Install the .NET 10 SDK on Windows. For an IDE, use Visual Studio 2026 (18.0 or later) with the **.NET desktop development** workload and an SDK version supported by that Visual Studio installation. Install a MariaDB or MySQL server and its command-line client, or use an existing server and an SQL client that can import the full script. [Install .NET on Windows](https://learn.microsoft.com/dotnet/core/install/windows) [SDK and Visual Studio compatibility](https://learn.microsoft.com/dotnet/core/porting/versioning-sdk-msbuild-vs)

## Installation

Open a terminal in the repository root, next to [FastFood.slnx](FastFood.slnx).

### Install the database

> **Warning:** The [installation script](database/fastfood.sql) creates or selects the `fastfood` database and then drops and recreates `commandes`, `items`, and `paniers`. Importing it over an existing installation deletes the data in those tables, including orders, cart lines, and catalogue changes. Use a disposable database server for exercises or back up an existing installation before importing.

Start the database server. From **Windows Command Prompt**, in the repository root, run the command below using an account with permission to create the database and recreate and seed its tables. Replace `setup_user` with your setup account. For the MySQL client, use `mysql` in place of `mariadb`. The client prompts for the account password. [MariaDB command-line client](https://mariadb.com/docs/server/clients-and-utilities/mariadb-client/mariadb-command-line-client)

```bat
mariadb --host=127.0.0.1 --port=3306 --user=setup_user --password < "database\fastfood.sql"
```

In a graphical SQL client, open and execute the full script. The script selects the database and seeds five catalogue items. The seeded Pizza has zero stock. There are no seeded orders or cart lines.

### Configure the database connection

The application reads its connection string from [FastFood/Config/Database.cs](FastFood/Config/Database.cs). Update it locally with your server address, port and application account. The project defaults to `127.0.0.1` on port `3306`. The dump creates `fastfood` in lowercase, so set the configured database name to `fastfood`, especially when the server compares database names case-sensitively. [MySQL identifier case sensitivity](https://dev.mysql.com/doc/refman/8.4/en/identifier-case-sensitivity.html)

Use a dedicated runtime account with the permissions required to read the three tables, insert and update orders, insert and update or delete cart lines, and update product stock. The setup account requires broader permissions to import the script. Keep local credentials out of Git.

### Build and run

From the repository root, run the following in PowerShell or Command Prompt.

```powershell
dotnet restore FastFood/FastFood.csproj
dotnet build FastFood/FastFood.csproj --no-restore
dotnet run --project FastFood/FastFood.csproj --no-build
```

In Visual Studio, open `FastFood.slnx`, select `FastFood` as the startup project if prompted, and press **F5**. The first screen is the catalogue. Loading it creates an order immediately, so the database must be reachable before the application starts.

## Project structure

```text
.
├── .gitignore
├── README.md
├── FastFood.slnx
├── database/
│   └── fastfood.sql
└── FastFood/
    ├── FastFood.csproj
    ├── Program.cs
    ├── Form1.cs, Form1.Designer.cs, Form1.resx
    ├── Config/
    │   └── Database.cs
    ├── Controllers/
    │   ├── CommandeController.cs
    │   ├── ConsultationPanierController.cs
    │   ├── ItemController.cs
    │   └── PanierControllers.cs
    ├── DTOs/
    │   ├── ItemsDtos.cs
    │   ├── LigneCommandeDtos.cs
    │   └── PanierDtos.cs
    ├── Models/
    │   ├── CommandeModel.cs
    │   ├── ItemModel.cs
    │   └── PanierModel.cs
    ├── Resources/Images/
    │   ├── burger.jpg, coca.jpg, frites.jpg
    │   └── nuggets.jpg, pizza.jpg
    └── Views/
        ├── FrmCatalogue.cs, FrmCatalogue.Designer.cs, FrmCatalogue.resx
        ├── FrmPanier.cs, FrmPanier.Designer.cs, FrmPanier.resx
        └── FrmProduit.cs, FrmProduit.Designer.cs, FrmProduit.resx
```

The tree uses the Git spelling `database/`. A case-insensitive Windows checkout may display it as `Database/`. `Form1` is a connection-test form outside the normal kiosk flow.

## Architecture

`Program.Main` configures Windows Forms and opens `FrmCatalogue`. The forms create their controllers and forward events. Controllers invoke models, then call back into their forms to render data or show messages. Models own SQL queries and transaction handling. `Database.GetConnection` supplies a connection that the calling model opens and disposes.

```mermaid
flowchart LR
    Entry["Program.Main"] --> Catalogue["FrmCatalogue"]
    Catalogue -->|Opens dialog| Product["FrmProduit"]
    Catalogue -->|Opens dialog| Cart["FrmPanier"]
    Catalogue <--> CatalogueController["ItemController"]
    Catalogue --> OrderController["CommandeController"]
    Product <--> AddController["PanierController"]
    Cart <--> CartController["ConsultationPanierController"]
    CatalogueController --> Items["ItemModel"]
    OrderController --> Orders["CommandeModel"]
    AddController --> Carts["PanierModel"]
    CartController --> Carts
    CartController --> Orders
    Carts -->|Reads stock| Items
    Carts -->|Locks current order| Orders
    Items --> Database["Database / MySql.Data"]
    Carts --> Database
    Orders --> Database
    Database --> Store[("MariaDB / MySQL InnoDB")]
```

| Component | Responsibility |
| --- | --- |
| `FrmCatalogue` and `ItemController` | Load catalogue records, render cards and open product or cart dialogs. The catalogue form also holds the active order number. |
| `CommandeController` | Ask `CommandeModel` to create an order and return its generated number to the catalogue. |
| `FrmProduit` and `PanierController` | Display product details and the selected quantity and total. Send add requests to `PanierModel` and show the result. The controller class is in `PanierControllers.cs`. |
| `FrmPanier` and `ConsultationPanierController` | Load and display cart lines, remove a line, validate the order, or confirm cancellation. The controller reports each operation's result. The form returns a dialog result on successful validation or cancellation. |
| `ItemModel` | Map catalogue rows to DTOs and provide a stock lookup for cart additions. |
| `PanierModel` | Read cart lines and calculate their subtotals in SQL. Insert, increase, or remove cart lines within the applicable transaction. |
| `CommandeModel` | Create orders, lock and check their status, validate with stock deductions, or cancel an open order. |

### Data transfer objects

| DTO | Data and use |
| --- | --- |
| `ItemsDtos` | Product ID, name, optional description, price, image filename and stock. Populates catalogue cards and product details. |
| `PanierDtos` | Cart-line ID, item ID, name, image filename, current unit price, quantity and calculated subtotal. Used to render the cart. |
| `LigneCommandeDtos` | Item ID and quantity loaded from cart rows during validation. Used by `CommandeModel` to deduct stock. |

The project copies the five JPEG files in `FastFood/Resources/Images/` into `Resources/Images/` under the executable directory. The views resolve each database filename relative to that output directory. If a filename is blank or the file is absent, its picture box remains empty.

## Database schema

```mermaid
erDiagram
    COMMANDES ||--o{ PANIERS : contains
    ITEMS ||--o{ PANIERS : appears_in

    COMMANDES {
        int num_commande PK
        enum statut
        datetime date_creation
    }
    ITEMS {
        int id_item PK
        varchar nom
        varchar description "Nullable"
        decimal prix
        varchar image
        int stock
    }
    PANIERS {
        int id_panier PK
        int num_commande FK
        int id_item FK
        int quantite
        datetime date_ajout
    }
```

- `commandes` stores the auto-incremented order number, status and creation timestamp.
- `items` stores products. `prix` is `DECIMAL(8,2)` and must be positive. Stock is a nonnegative integer with a default of zero.
- `paniers` stores the lines of an order. Each line references one order and one item through foreign keys. The unique key on `(id_item, num_commande)` permits only one line per product per order. The quantity must be positive.
- All three tables use InnoDB. The schema stores product prices on `items` and calculates cart subtotals as `items.prix * paniers.quantite`. It has no price snapshot on the order lines.

## Order lifecycle and cart rules

1. **Start an order.** On catalogue load, the app inserts an `EN_COURS` order and obtains its database-generated `num_commande` through `MySqlCommand.LastInsertedId`. Each running catalogue instance holds its own order number and passes it to its dialogs.
2. **Choose a product.** Catalogue cards show name, price and availability. Products with zero stock cannot be selected from the catalogue. The details dialog uses the stock value loaded with the product to set quantity limits and calculates a running total.
3. **Add or increase a line.** The model rejects a nonpositive requested quantity. In a transaction it locks the order, checks that the status is `EN_COURS`, reads the current stock visible to the transaction, and compares it with the requested quantity plus any quantity already in the cart. It then inserts or increases the line. An item in a cart does not reserve stock.
4. **Review or remove.** The cart is loaded by order number. It displays the unit price, quantity, subtotal and sum of subtotals. **Supprimer** removes the entire line in a transaction after checking the parent order's status. **Retour** closes the cart and keeps the current order. An empty cart disables validation after loading, and the model also rejects an empty order.
5. **Validate or cancel.** Validation can move `EN_COURS` to `VALIDEE` and deduct stock. Confirmed cancellation uses a single conditional SQL update to move `EN_COURS` to `ANNULEE`. Cancellation keeps the saved lines and leaves stock unchanged. Normal cart writes and validation are refused for both terminal statuses.
6. **Start the next order.** After a successful validation or cancellation, the cart returns `DialogResult.OK` or `DialogResult.Abort`. The catalogue then creates a fresh `EN_COURS` order and reloads the products. This creation is a separate database operation from closing the previous order.

## Checkout transactions and concurrency

`CommandeModel.ValiderCommande` opens one connection and starts one transaction. A `SELECT ... FOR UPDATE` reads and locks the selected order row, and validation proceeds only if its status is `EN_COURS`. Cart additions and removals take the same order lock. Cancellation's conditional `UPDATE` also needs a write lock on that order row. Competing actions on the same order are serialized, so a second validation finds the order already closed once the first validation commits. InnoDB releases transaction locks at commit or rollback. [InnoDB locking reads](https://dev.mysql.com/doc/refman/8.4/en/innodb-locking-reads.html) [MariaDB `FOR UPDATE`](https://mariadb.com/docs/server/reference/sql-statements/data-manipulation/selecting-data/for-update)

Validation also reads and locks the order's `paniers` rows with `FOR UPDATE`. `ORDER BY id_item` makes the application attempt stock updates in a consistent order, reducing the risk of deadlocks between checkouts. Each positive quantity is applied with this parameterized update.

```sql
UPDATE items
SET stock = stock - @quantite
WHERE id_item = @idItem AND stock >= @quantite;
```

The update must affect one row. The same transaction marks the order `VALIDEE` only after every stock update succeeds. A rejected check rolls back the transaction, reversing any stock deductions earlier in that checkout. If an exception occurs inside the transaction, the model attempts rollback and rethrows to the controller, which reports a generic error. [InnoDB transaction isolation and update locking](https://dev.mysql.com/doc/refman/8.4/en/innodb-transaction-isolation-levels.html)

```mermaid
flowchart TD
    Start["Begin checkout transaction"] --> Lock["Lock order row and read status"]
    Lock --> Open{"Order exists and is EN_COURS?"}
    Open -->|No| Rollback["Roll back and reject checkout"]
    Open -->|Yes| Lines["Lock cart lines and return them by item ID"]
    Lines --> Nonempty{"Cart has lines?"}
    Nonempty -->|No| Rollback
    Nonempty -->|Yes| Stock["Check each quantity and conditionally deduct stock"]
    Stock --> Deducted{"All deductions succeeded?"}
    Deducted -->|No| Rollback
    Deducted -->|Yes| Status["Conditionally set order to VALIDEE"]
    Status --> Updated{"Exactly one order row updated?"}
    Updated -->|No| Rollback
    Updated -->|Yes| Commit["Commit stock deductions and status together"]
    Commit --> Next["Catalogue creates a fresh order separately"]
```

### Two customers try to buy the last unit

If both customers add one unit while stock is still `1`, both carts can contain the product. Each checkout locks its own order, so those order locks are independent. The conditional `UPDATE` competes for the same `items` row. If customer A updates it first and commits, customer B's update waits if required and then sees stock at `0`. Its predicate fails, the affected row count is zero, and B's checkout rolls back. B's order stays `EN_COURS`, and the cart remains available for editing. If A rolls back its deduction, the stock can still be available to B. At most one checkout can commit a purchase of that last unit. [InnoDB lock waits](https://dev.mysql.com/doc/refman/8.4/en/innodb-information-schema-understanding-innodb-locking.html)

```mermaid
sequenceDiagram
    participant A as Kiosk A
    participant DB as Shared InnoDB database
    participant B as Kiosk B
    A->>DB: Lock order A and its cart lines
    B->>DB: Lock order B and its cart lines
    A->>DB: Conditionally deduct 1 from item with stock 1
    DB-->>A: One row updated and locked until commit
    B->>DB: Try to deduct 1 from the same item
    Note over DB,B: B waits for the item row lock
    A->>DB: Set order A to VALIDEE and commit
    DB-->>B: Stock is 0 and zero rows match the update
    B->>DB: Roll back order B checkout
```

### ACID properties in checkout

| Property | How the implementation demonstrates it |
| --- | --- |
| Atomicity | All stock deductions and the status change commit together. A rollback reverses successful deductions from earlier lines. |
| Consistency | Database keys and checks enforce row constraints. Application checks require an open, nonempty order and sufficient stock for positive quantities. |
| Isolation | InnoDB locks the current order and relevant cart rows. Competing updates of the same item are coordinated by the database's write locks. The application relies on the server's transaction settings. |
| Durability | InnoDB persists committed changes, subject to the server's durability configuration. The application reports a successful checkout only after `Commit` returns. |

## Security measures

- SQL commands bind runtime values such as order IDs, item IDs and quantities as parameters.
- Database connections, commands, readers and explicit transactions are scoped with `using` statements. Modifying a single order through the normal workflow is gated by its status.
- The main workflow shows simple errors to users and writes exception details to debug output. The connection configuration currently lives in source and the project has no customer login. Separate order numbers scope carts for the kiosk workflow.

## Test scenarios and expected results

The project author reports manually testing the main features. The repository has no automated test project or detailed results for individual scenarios. This documentation was checked against source and the SQL dump. The scenarios below describe expected behavior for a disposable database.

| Scenario | Expected result |
| --- | --- |
| Import the sample data and launch the app | A new `EN_COURS` order is created. Five cards are displayed and Pizza is unavailable. |
| Add a stocked product twice within available stock | One cart line holds the combined quantity. Its subtotal and the cart total reflect the new quantity. |
| Try adding more than the stock available for that product across both adds | The second add is refused and the saved quantity stays the same. A model-level test can also verify rejection of zero or negative quantities. |
| Remove a line or return from the cart | Removal deletes the selected line and recalculates the total. Returning keeps the order number and all other lines. |
| Open an empty cart | Validation is disabled after the cart loads. A model-level validation call also rejects an empty order. |
| Validate a stocked cart | The original order becomes `VALIDEE`, its lines are retained, stock falls by the ordered quantities, and the catalogue opens a new order. |
| Confirm cancellation | The original order becomes `ANNULEE`, its lines are retained, stock stays the same, and the catalogue opens a new order. Declining confirmation keeps the current order active. |
| Submit validation twice for the same order in a model-level test | Only the first successful validation changes stock. A later validation, cancellation or cart write through the main model entry points is refused for a closed order. |
| Run two kiosk instances and add the last available unit in both before validating | The instances have different order numbers. At most one validates its purchase. In the normal contention case, one succeeds, stock becomes zero, and the other cart stays open for editing. |
| Attempt a checkout whose higher-ID product ran out after it was added | Validation fails. A deduction attempted earlier in the loop for a lower-ID product is rolled back, and the order stays `EN_COURS`. |

## Known limitations and future improvements

| Current limitation | Possible improvement |
| --- | --- |
| Catalogue and product availability are snapshots. A second kiosk may change stock while a screen is open. Cart editing supports adding more or removing a whole line. | Refresh availability on demand and add direct quantity editing in the cart. |
| A closed app can leave an `EN_COURS` order behind. The next launch creates another order. | Define an expiration or recovery policy for abandoned orders. |
| The checkout displays values based on the current catalogue price and retains no checkout-time unit price. | Store a unit-price snapshot on each validated line if historical totals or receipts are needed. |
| SQL runs synchronously on the UI thread. Lock waits can delay the interface, and deadlocks or lock timeouts have no dedicated retry path. | Move database I/O off the UI thread and add bounded retries for known transient failures. |
| Database settings are stored in source and recovery is limited if a new order cannot be created after checkout or cancellation. | Externalize credentials and give the operator a way to retry order creation. |
| The project uses descriptive source comments and manual verification of the main workflow. | Add XML documentation for the model contracts and integration tests for concurrency, duplicate validation and rollback. |

## Author and credits

`Roman SALAMZADA`.
