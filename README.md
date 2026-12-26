# Bus Ticket Management System

A Windows desktop application for bus ticket sales. It is built with C# Windows Forms on .NET 11 and stores all data in Microsoft SQL Server (`BusTicketingDB`).

The app covers the full ticket life cycle:
register, sign in, search trips, book seats, pay, print a receipt, cancel and refund, check in for boarding, print a passenger manifest, manage buses, routes, trips and staff, and view revenue reports.

The app starts at `Program.cs`, which opens `LoginForm`.

## Features

- Login with role-based dashboards: Admin, Counter Staff and Passenger.
- Show password checkbox on the Sign In, Register, Forgot Password, Change Password and Manage Staff forms.
- Lockout after 5 failed tries on the Sign In and Forgot Password forms. The form pauses for 30 seconds and shows a countdown.
- Forgot Password link on the Sign In screen. The user enters the User ID and the phone number on the account, then sets a new password of at least 6 characters.
- Passenger self-registration with a system-assigned User ID.
- Change password screen for every signed-in user. It asks for the current password and a new password of at least 6 characters.
- Trip search by trip ID, origin, destination, coach number, bus type or date.
- AC and Non-AC bus seat maps:
  - AC buses use a 3-column `1+2` layout with an aisle.
  - Non-AC buses use a 4-column `2+2` layout with an aisle.
- Seat booking for passengers by counter staff or by the passenger.
- Payment methods and printable ticket receipts.
- Boarding manifest with passenger check-in for counter staff.
- Ticket cancel and refund, with payment status update.
- Booking history and receipt reprint.
- Admin management screens for buses, routes, trips and counter staff.
- Revenue reports.
- Passwords stored as salted PBKDF2-SHA256 hashes.
- Multi-step database changes use transactions.

## Tech Stack

- C# on .NET 11 (`net11.0-windows`)
- Windows Forms
- Microsoft SQL Server
- `Microsoft.Data.SqlClient` 5.2.2
- PBKDF2-HMAC-SHA256 password hashing from .NET

The connection string is in `Database/DbConnection.cs`. It uses Windows Integrated Security on server `DEADLOCK-PC\MSSQLSERVER01`.

## Roles

There are three roles, stored in `LOGINS.role`.

| Role | User ID range | Dashboard | Main actions |
| --- | --- | --- | --- |
| Admin | 1001 | `AdminDashboard` | Search trips, manage buses, routes, trips and counter staff, and view revenue reports. |
| Counter Staff | 2001 | `StaffDashboard` | Search trips, book tickets, manage trips, cancel and refund tickets, print receipts, and check in passengers. |
| Passenger | 3001+ (1002 is also a seeded Passenger) | `PassengerDashboard` | Register, search trips, book seats, view booking history, cancel tickets, reprint receipts, and change password. |

New passenger accounts get their ID from the `PassengerUserIdSeq` sequence. The script starts it at 3003.

After login, a factory method returns an `Admin`, `CounterStaff` or `Passenger` object (`Entities/User.cs`). Each role has its own dashboard and its own buttons. All three dashboards show the same live trip list (future trips only) with search and reset.

Counter Staff is the only role that can check in passengers (`CanBoardPassengers = true`).

## Account Flow

### Sign In (`LoginForm`)

- Input: numeric User ID and password.
- Checks: the User ID must be filled and must be an integer. The password must be filled.
- `Login.Authenticate` reads `LOGINS` joined with `USERS`, checks the password against the stored hash, and reads the role.
- `LockoutHelper` counts failed tries. After 5 failed tries, the controls are disabled for 30 seconds with a live countdown. The lock state is kept per form key, so it survives closing and reopening the form.
- On success, the role dashboard opens and the login form hides. When the dashboard closes (Logout), the login form shows again.

### Passenger Sign Up (`RegisterForm`)

- Fields: full name, phone, optional email, password, confirm.
- Email must contain `@` and `.` and no spaces, if given.
- Password must be at least 6 characters (`PasswordHasher.MinLength`).
- The system assigns the next User ID from the 3000+ sequence inside one transaction. It inserts into `LOGINS` first, then `USERS`, to satisfy the foreign key.
- Duplicate phone or email shows a message. The new User ID is shown to the user.

### Forgot Password (`ForgotPasswordForm`)

- Opened from the login link. The User ID typed on login is pre-filled.
- Input: User ID, phone, new password, confirm.
- The account must match both the User ID and the phone (`Login.ResetPassword`).
- Same password rule (6+ characters) and same lockout rule (5 tries, 30 seconds).

### Change Password (`ChangePasswordForm`)

- Reached from all three dashboards for the signed-in user.
- Input: current password, new password, confirm.
- Checks: the current password must be correct. The new password must be 6+ characters, different from the current one, and match the confirm field.

### Password Security (`Security/PasswordHasher.cs`)

- Passwords are never stored in plain text.
- The app uses salted PBKDF2-HMAC-SHA256 with a 16-byte salt and a 32-byte hash.
- New hashes use 600,000 iterations.
- The sample hashes in `script.sql` use 100,000 iterations. The check reads the iteration count from each stored hash, so both work.
- Stored format: `PBKDF2-SHA256$iterations$salt$hash`.
- Password checks use a fixed-time comparison.

## Forms and Workflows

### Dashboards

- **Admin Dashboard**: future trip list, plus buttons for Manage Buses, Manage Routes, Manage Trips, Manage Counter Staff, Revenue Reports, Change Password and Logout.
- **Staff Dashboard**: future trip list, plus buttons for Book Ticket, Manage Trips, Cancel / Refund, Boarding Check-in, Change Password and Logout.
- **Passenger Dashboard**: future trip list, plus buttons for Book Available Seat, View My Booking History, Change Password and Logout.

Trip dialogs refresh the trip list when they close.

### Trip Search (`User.SearchTrips`, `DashboardHelper.LoadTrips`)

- One query joins `TRIP`, `ROUTE`, `BUS` and `BUS_TYPE`.
- Columns: Trip ID, Origin, Destination, Coach No, Bus Type, Departure, Arrival, Fare and Available Seats.
- Fare = `ROUND(base_fare * fare_multiplier, 2)`.
- Available Seats = `total_seats` minus tickets where status is not `Cancelled`.
- Search matches Trip ID, origin, destination, coach no, bus type, and the departure date in two formats.
- `futureOnly = true` (the default) shows only trips where `departure_time > now`. The trip manager and the boarding manifest show all trips.

### Booking (`BookingForm`)

- Left side: trip list with search and Show All.
- Right side: seat map for the selected trip.
- Passenger mode: the passenger books for their own account.
- Counter Staff mode: shows a Passenger User ID box. The typed ID must exist and must have role `Passenger`.
- Choosing a trip loads the bus type, coach number, departure time and route. It computes the fare as `Bus.CalculateFare(baseFare)` = base fare × fare multiplier.
- `Bus` is an abstract class. A multiplier above 1.00 makes an `ACBus`; otherwise a `NonACBus`.

Seat map:

- Seats come from `SEAT` for the bus. A seat is taken if a `Booked` ticket exists for that trip and seat.
- AC buses show a `1+2` layout. Non-AC buses show a `2+2` layout.
- Custom controls: `SeatMapPanel` (with AutoScroll and a `DriverBarPanel` "Front / Driver" header), `SeatButton` (states: Available, Selected, Taken) and `DriverBarPanel`.
- The user can select several available seats and click a seat again to deselect it. Taken seats cannot be picked.
- The summary shows the ticket count, the seat numbers and the total fare.

Booking rules:

- The app blocks booking when no trip is selected.
- The app blocks booking when the trip departure is not in the future.
- The app blocks booking when no seat is selected.
- The app blocks booking when no payment method is selected. Methods: Cash, bKash, Card.
- Booking runs in one transaction. For each seat it inserts one `TICKET` with status `Booked`, and one `PAYMENT` with status `Paid`. Any failure rolls back the whole booking.
- A duplicate seat error (SQL 2601/2627, enforced by the filtered unique index `UQ_Active_Trip_Seat` on `(trip_id, seat_id)` where status = `Booked`) shows "Seat Unavailable" and refreshes the seat map.
- The receipt shows on screen through `Payment.PrintReceipt()` (the `IBillable` interface). It lists the route, coach, seat, departure, amount, method, status, paid time and each ticket in the booking.

### Booking History, Cancel and Refund (`HistoryForm`)

- Counter Staff sees all tickets. A Passenger sees only their own tickets.
- The grid shows ticket ID, passenger, route, coach, seat, departure, fare, status, payment method, payment status and booked time.
- Search covers ticket ID, passenger ID, name, origin, destination, coach no, seat no, ticket status and payment status.
- Cancel rules, checked again inside the transaction:
  - The ticket must be `Booked`.
  - The ticket must not be boarded.
  - The trip must not have departed.
  - A Passenger can only cancel their own ticket.
- Cancel sets the ticket status to `Cancelled` and the payment status to `Refunded` in one transaction.
- Reprint Receipt loads the latest payment for the ticket and prints the receipt again.

### Boarding Check-in and Manifest (`BoardingManifestForm`)

- Only Counter Staff can open this form. The constructor also blocks other roles.
- The trip list shows all trips, past and future, because staff may need past trips.
- For the selected trip, the manifest lists active `Booked` tickets with passenger name, phone, seat, fare, payment method, boarding state (Waiting / Boarded) and boarded time.
- The summary line shows booked, boarded and waiting counts.
- **Check In Selected**: `Ticket.Board(staff)` checks the role, the `Booked` status and that the ticket is not already boarded. After the user confirms, the update runs only if `status = 'Booked'` and `boarded_at IS NULL`. It stores `boarded_at` and `boarded_by`.
- **Print Manifest**: shows a text manifest with trip, route, departure, print time, staff name, and one line per seat with the boarding state.

### Manage Buses and Routes (`ManageBusesRoutesForm`)

This form has two tabs and opens from the Admin dashboard.

Buses tab:

- Grid: Bus ID, Coach No, Bus Type, Multiplier, Total Seats. With search and Show All.
- Add: type, coach no and total seats (1 to 100). The bus and all its seats are created in one transaction. Seat names are row-first: A1, A2, A3, B1, and so on. AC buses use 3 seats per row. Non-AC buses use 4 seats per row. Duplicate coach numbers are blocked.
- Update:
  - Total seats cannot go down. Extra seats are added automatically above the current count.
  - A bus type change that alters the seat layout (AC to Non-AC or back) is blocked when the bus has any tickets, because sold tickets refer to the old seat numbers.
  - When no tickets exist, the seat rows are deleted and rebuilt for the new layout in one transaction.
- Delete: removes the seats and the bus in one transaction. Blocked if trips or tickets use the bus.
- Bus types come from `BUS_TYPE` (`Non-AC` ×1.00 and `AC` ×1.50).

Routes tab:

- Grid: Route ID, Origin, Destination, Distance (km), Base Fare. With search and Show All.
- Checks: origin and destination must be filled and must differ. Distance 0.01–9999.99 km. Base fare 0.01–999999.99.
- Add, update and delete. Delete is blocked if scheduled trips use the route.

### Manage Trips (`ScheduleForm`)

- Grid of all trips with search and Show All. The form loads the route and bus drop-downs.
- Add: route and bus are required. Arrival must be later than departure. Departure must be in the future for a new trip.
- Update:
  - The bus cannot change if the trip has tickets.
  - A trip that has not departed yet cannot be moved to a past time. Past trips stay editable.
  - If the trip was deleted before, the list refreshes.
- Delete: blocked if the trip has tickets.

### Manage Counter Staff (`ManageStaffForm`)

- Lists only users with role `CounterStaff`.
- Add: User ID (positive integer), full name, phone, optional email, initial password (6+ characters). Inserts into `LOGINS` and `USERS` in one transaction.
- Update: edits name, phone and email. The password changes only if a new one is typed (6+ characters), and only on a `CounterStaff` login.
- Delete: blocked for the signed-in account and for staff who have already issued tickets.

### Revenue Reports (`RevenueReportForm`)

- Date range filter (defaults to the last 30 days) plus an All Time button. The "To" date must be on or after the "From" date.
- Summary numbers: Total Revenue (sum of `Paid` payments), Total Booked Tickets, Cancelled / Refunded count.
- Breakdown grid grouped by route, coach and bus type: trips, booked tickets, cancelled / refunded, total revenue.
- Filtered by `booked_at` within the date range.

## Database

`script.sql` creates the whole database: `BUS_TYPE`, `BUS`, `ROUTE`, `SEAT`, `TRIP`, `LOGINS`, `USERS`, `TICKET`, `PAYMENT`, plus keys, indexes, defaults and sample data.

| Table | Purpose |
| --- | --- |
| `USERS` | User profile details: name, phone, and email. |
| `LOGINS` | User ID, password hash, and role. |
| `BUS_TYPE` | Bus type name and fare multiplier. |
| `BUS` | Coach number, bus type, and total seats. |
| `ROUTE` | Origin, destination, distance, and base fare. |
| `TRIP` | Route, bus, departure time, and arrival time. |
| `SEAT` | Seat number for each bus. |
| `TICKET` | Booking details: passenger, trip, seat, fare, status, and boarding info. |
| `PAYMENT` | Payment amount, method, status, and time. |

Key design points:

- `USERS` holds profile data. `LOGINS` holds the password hash and role. `USERS` has a foreign key to `LOGINS`.
- Foreign keys connect bus type to bus, bus to seat, route and bus to trip, and users, trips, seats and staff to tickets. A unique index on `PAYMENT.ticket_id` allows one payment per ticket.
- `UQ_Active_Trip_Seat` on `(trip_id, seat_id)` where `status = 'Booked'` stops double booking, while still allowing a cancelled seat to be sold again.
- `UQ_Bus_Seat` on `(bus_id, seat_no)` stops duplicate seat names on a bus.
- Unique indexes stop duplicate coach numbers, bus type names, phone numbers and non-null emails. `UQ_Users_Email` applies only where `email IS NOT NULL`.
- Check constraints cover:
  - `BUS.total_seats > 0`
  - `BUS_TYPE.fare_multiplier > 0`
  - `ROUTE.base_fare > 0` and `ROUTE.distance_km > 0`
  - `TRIP.arrival_time > TRIP.departure_time` (`CHK_Trip_Time`)
  - `LOGINS.role` in `Admin`, `CounterStaff`, `Passenger`
  - `TICKET.status` in `Booked`, `Cancelled`
  - `PAYMENT.method` in `Cash`, `bKash`, `Card`, `Nagad`
  - `PAYMENT.status` in `Paid`, `Refunded`
- Sample data includes an Admin (1001), a Counter Staff (2001), passengers (1002, 3001, 3002), routes, two buses with seats, several trips, tickets and payments.
- Trip 9 is a demo future trip. The script creates it with `DATEADD(day, 3, GETDATE())`, so it stays in the future whenever the script runs. Ticket 9 and Payment 9 belong to it.

The SQL queries sit in the form `.cs` code-behind files and in the `Entities` classes. There is no separate service layer. All queries use parameters. `Database/DbConnection.cs` holds the shared query, non-query, scalar and transaction helpers. Each form has a matching `.Designer.cs` file for its controls, and text inputs have `MaxLength` limits.

## Project Structure

```text
BusTicketManagementSystem/
├── Assets/          Seat image used by the seat map
├── Controls/        SeatButton, SeatMapPanel, DriverBarPanel
├── Database/        DbConnection: query, non-query, scalar and transaction helpers
├── Entities/        User, Login, Bus, Route, Trip, Seat, Ticket, Payment, IBillable
├── Forms/           All forms, DashboardHelper, LockoutHelper
├── Security/        PasswordHasher: hashing, checking, MinLength = 6
├── Program.cs       Application entry point
├── script.sql       SQL Server database script with sample data
└── BusTicketingSystem.csproj
```

## Requirements

- Windows 10 or later
- .NET 11 SDK
- SQL Server with Windows authentication enabled
- Visual Studio 2026 or the `dotnet` command line tool (optional)

## Setup

1. Clone the repository.

   ```bash
   git clone https://github.com/DeadL0CCk/bus-ticket-management-system.git
   cd bus-ticket-management-system/BusTicketManagementSystem
   ```

2. Create the database.

   Open `script.sql` in SQL Server Management Studio and run it. The script creates the `BusTicketingDB` database, tables, constraints and sample data.

   If `BusTicketingDB` already exists on your SQL Server, review the script before you run it. The create-database section will fail on an existing database.

3. Check the connection string.

   Open `Database/DbConnection.cs`. The connection string uses a local SQL Server instance:

   ```csharp
   Data Source=DEADLOCK-PC\MSSQLSERVER01;Initial Catalog=BusTicketingDB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;
   ```

   Change `Data Source` to your own SQL Server instance name. Keep `Initial Catalog=BusTicketingDB`.

4. Build the project.

   ```bash
   dotnet build BusTicketingSystem.csproj
   ```

5. Run the app.

   ```bash
   dotnet run --project BusTicketingSystem.csproj
   ```

   Or open `BusTicketManagementSystem.slnx` in Visual Studio and press `F5`.

## Demo Accounts

All demo accounts use the User ID as the login name.

| User ID | Role | Password |
| --- | --- | --- |
| `1001` | Admin | `admin123` |
| `2001` | Counter Staff | `staff123` |
| `3001` | Passenger | `pass123` |
| `3002` | Passenger | `pass123` |
| `1002` | Passenger | `pass123` |

New passengers can create their own account from the registration screen. Signed-in users can change their password from the Change Password button on their dashboard. A user who forgot the password can use the Forgot Password link on the Sign In screen with the User ID and registered phone number.

## Notes

- The database connection string is in the source code. For a public or shared system, move it to a configuration file or environment variable.
- `script.sql` includes sample buses, routes, trips, seats and tickets for course demonstration.
- Do not use the demo passwords in a real deployment.
