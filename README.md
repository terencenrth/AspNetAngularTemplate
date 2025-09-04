
# ASP.NET Core + Angular Starter (Swagger + Todos Demo)

## Run
1. `cd Server/ClientApp && npm install`
2. `cd .. && dotnet run`
3. Open https://localhost:5001
   - UI: Home & Todos
   - Swagger: https://localhost:5001/swagger

## Publish
```
dotnet publish Server/Server.csproj -c Release -o out
./out/Server
```
Angular is built and copied to `wwwroot` automatically.
