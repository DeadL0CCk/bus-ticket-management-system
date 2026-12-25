# Bus Ticket Management System

A Windows desktop application for managing bus ticket sales. It is built with C# Windows Forms and SQL Server. Admins manage buses, routes, trips, counter staff, and revenue reports. Counter staff book tickets and check in passengers. Passengers search trips, book seats, view their booking history, and cancel tickets.

## Features

- Login with role-based dashboards: Admin, Counter Staff, and Passenger.
- Show password checkbox on the Sign In, Register, Forgot Password, Change Password, and Manage Staff forms.
- Lockout after 5 failed tries on the Sign In and Forgot Password forms. The form pauses for 30 seconds and shows a countdown.
- Forgot Password link on the Sign In screen. The user enters the User ID and the phone number on the account, then sets a new password of at least 6 characters.
- Passenger self-registration with a system-assigned User ID.
- Change password screen for every signed-in user. It asks for the current password and a new password of at least 6 characters.
- Trip search by trip ID, origin, destination, coach number, bus type, or date.
- AC and Non-AC bus seat maps:
  - AC buses use a 3-column `1+2` layout with an aisle.
  - Non-AC buses use a 4-column `2+2` layout with an aisle.
- Seat booking for passengers by counter staff or by the passenger.
- Payment methods and printable ticket receipts.
- Boarding manifest with passenger check-in for counter staff.
- Ticket cancellation and refund, with payment status update.
- Booking history and receipt reprint.
- Admin management screens for buses, routes, trips, and counter staff.
- Revenue reports.
- Passwords stored as salted PBKDF2-SHA256 hashes.
- Multi-step database changes use transactions.

## Roles

| Role | Main actions |
| --- | --- |
| Admin | Search trips, manage buses, routes, trips, and counter staff, and view revenue reports. |
| Counter Staff | Search trips, book tickets, manage trips, cancel and refund tickets, print receipts, and check in passengers. |
| Passenger | Register, search trips, book seats, view booking history, cancel tickets, reprint receipts, and change password. |

## Tech Stack

- C# on .NET 11 (`net11.0-windows`)
- Windows Forms
- Microsoft SQL Server
- `Microsoft.Data.SqlClient`
- PBKDF2-HMAC-SHA256 password hashing from .NET

## Project Structure

```text
BusTicketManagementSystem/
├── Assets/          Seat image used by the seat map
├── Controls/        Seat buttons, seat map panel, and driver bar panel
├── Database/        Database connection and query helpers
├── Entities/        Users, routes, trips, seats, tickets, and payments
├── Forms/           Login, dashboards, booking, schedules, reports, and more
├── Security/        Password hashing helper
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

   Open `script.sql` in SQL Server Management Studio and run it. The script creates the `BusTicketingDB` database, tables, constraints, and sample data.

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

## Database Tables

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

## Notes

- The database connection string is in the source code. For a public or shared system, move it to a configuration file or environment variable.
- `script.sql` includes sample buses, routes, trips, seats, and tickets for course demonstration.
- Do not use the demo passwords in a real deployment.
