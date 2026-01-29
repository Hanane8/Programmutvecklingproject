FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ./ViskAnna.Order/ViskAnna.Order.csproj ./ViskAnna.Order/
COPY ./ViskAnna.Order.UnitTests/ViskAnna.Order.UnitTests.csproj ./ViskAnna.Order.UnitTests/

RUN dotnet restore "./ViskAnna.Order/ViskAnna.Order.csproj"
RUN dotnet restore "./ViskAnna.Order.UnitTests/ViskAnna.Order.UnitTests.csproj"

COPY . ./

RUN dotnet publish "./ViskAnna.Order/ViskAnna.Order.csproj" -c Release -o /app/publish
RUN dotnet test "./ViskAnna.Order.UnitTests/ViskAnna.Order.UnitTests.csproj" --logger "trx;LogFileName=test-results.trx"

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish ./

EXPOSE 8080

ENTRYPOINT ["dotnet", "ViskAnna.Order.dll"]