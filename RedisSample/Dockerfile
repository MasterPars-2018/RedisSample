from mcr.microsoft.com/dotnet/aspnet:9.0 as base
 workdir /app
 expose 8080
 expose 8081

from mcr.microsoft.com/dotnet/sdk:9.0 as build
workdir /src
copy ["RedisSample.csproj","./"]
run dotnet restore "./RedisSample.csproj"

copy . .
run dotnet build "./RedisSample.csproj" -c Release -o /app/build

from build as publish

run dotnet publish "./RedisSample.csproj" -c Release -o /app/publish /p:UseAppHost=false

from base as final
workdir /app
copy --from=publish /app/publish .
entrypoint ["dotnet","RedisSample.dll"]