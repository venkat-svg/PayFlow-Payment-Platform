## EF Core migrations

From `backend/PayFlow.Api`:

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
```
