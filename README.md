# Campus Venue & Event Reservation Portal

A web portal where student organizations reserve campus venues for events
and request equipment. It manages Organizations, Venues, Event Bookings and
Equipment Requests through database-backed CRUD modules with validation.

## Members & Roles
| Name | Role |
|------|------|
| Nepomuceno | Project Leader; Documentation & CRUD report (Deliverable #2) |
| Amido | User manual & screenshots (Deliverable #2) |
| Alapag | Organization and Venue modules |
| Concepcion | EventBooking module |
| Marlone Ginhawa | Repository & version control, README, EquipmentRequest module |

## System Architecture
- **Framework:** ASP.NET Core MVC (.NET 8)
- **Database:** SQLite via Entity Framework Core (code-first migrations)
- **Pattern:** Model-View-Controller (Models / Views / Controllers / Data)
- **Frontend:** Razor views with Bootstrap
- **Entities:** Organization 1–* EventBooking *–1 Venue; EventBooking 1–* EquipmentRequest

## Setup / Installation
1. Install the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
2. Install the EF Core tool: `dotnet tool install --global dotnet-ef --version 8.*`
3. Clone the repo: `git clone https://github.com/alon-13/Group8_FP_CampusVenueReservationPortal.git`
4. `cd Group8_FP_CampusVenueReservationPortal/CampusVenuePortal`
5. `dotnet restore`
6. `dotnet ef database update`
7. `dotnet run`
8. Open the localhost URL printed in the terminal

## Branching Workflow
`main` (stable) ← `dev` ← `feature/<module>` branches, merged via Pull Request.
