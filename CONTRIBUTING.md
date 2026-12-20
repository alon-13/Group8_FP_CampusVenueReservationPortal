# Contributing Guide (Group 8)

## Setup (once)
1. `git clone https://github.com/alon-13/Group8_FP_CampusVenueReservationPortal.git`
2. `cd Group8_FP_CampusVenueReservationPortal && git checkout dev`
3. `cd CampusVenuePortal && dotnet ef database update && dotnet run`

## Module Assignments
| Module | Branch | Owner |
|--------|--------|-------|
| Organization | `feature/crud-organization` | Alapag |
| Venue | `feature/crud-venue` | Alapag |
| EventBooking | `feature/crud-eventbooking` | Concepcion |
| EquipmentRequest | `feature/crud-equipmentrequest` | Ginhawa |

Nepomuceno and Amido: Deliverable #2 (documentation and user manual). Clone the repo and run the app for screenshots once the modules are merged.

## Workflow
1. `git checkout dev && git pull`
2. `git checkout -b feature/crud-<module>`
3. Commit in small steps: `feat: add Venue controller`, `feat: add Venue views`, `fix: validate capacity`
4. `git pull origin dev`, then `git push -u origin feature/crud-<module>`
5. Open a Pull Request with **base: dev** (GitHub defaults to main, so change it)
6. Merge it, and do **not** delete the branch
Never push directly to `main` or `dev`.

## Each module must have
- Controller plus Index / Create / Edit / Details / Delete views
- Validation messages and error handling (not found, delete blocked when child records exist)
- List updates right after create, edit or delete
- Nav link in `Views/Shared/_Layout.cshtml` (if it conflicts, keep both links)

## Deadline
All PRs merged by **Dec 21, 6 PM**.
