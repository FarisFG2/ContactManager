# Contact Management System (F# / WinForms)

A university team project: a Windows Forms contact manager written in F#.
All business logic is pure and immutable; only the UI layer holds one mutable reference.

## Features
- Add a contact (name, phone, email)
- Search by name (case-insensitive, partial) and by phone
- Edit contact details
- Delete a contact (with confirmation)

## Team
| Member | Part | Branch |
|---|---|---|
| Member 1 | Domain, project setup | feature/domain-setup |
| Member 2 | Validation | feature/validation |
| Member 3 | Add/Delete | feature/add-delete |
| Member 4 | Search | feature/search |
| Member 5 | Update + GUI | feature/update-gui |
| Member 6 | Entry point, tests, docs | feature/entry-tests-docs |

## How to run
Requires the .NET 8 SDK.
```bash
dotnet restore
dotnet build
dotnet run
```

## Tests
```bash
dotnet fsi Tests.fsx
```

## Tech notes
- Contacts stored in `Map<int, Contact>` (immutable, O(log n) lookup).
- `Contact` is an F# record.
- Search/update use `Map.filter`, `Map.add`, `Map.remove`, `Map.tryFind`, pipelines, partial application, and `Result`/`Option` pattern matching.
