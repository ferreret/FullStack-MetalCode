# Instrucciones claves

Contraseña SQL Server en Docker: tuContraseñaFuerte123

Creación del scaffold de base de datos

``` bash
dotnet ef dbcontext scaffold "Server=localhost,1433;Database=Store;User Id=SA;Password=tuContraseñaFuerte123; TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer
```

Docker

``` bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=tuContraseñaFuerte123" \
   -p 1433:1433 --name sqlserver_instance \
   -v sqlserver_data:/var/opt/mssql \
   -d mcr.microsoft.com/mssql/server:2022-latest
```
