# ParkingLotSystem

Built for the Online Parking Lot System assignment.

## Run
Update `appsettings.json`, then:

```bash
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

## Login
POST `/api/auth/login`

```json
{"email":"manager@test.com","password":"password123"}
```

Protected:
- POST `/api/parking/park`
- PUT `/api/parking/exit/{ticketId}`

Public:
- GET `/api/parking/active`
- GET `/api/parking/ticket/{ticketId}`

Example park request:

```json
{"licensePlate":"ABC-123","vehicleType":"Car","feeType":"Hourly"}
```
