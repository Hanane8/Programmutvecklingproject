FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ViskAnna.Gateway/ViskAnna.Gateway.csproj ./ViskAnna.Gateway/
COPY ViskAnna.Gateway.UnitTests/ViskAnna.Gateway.UnitTests.csproj ./ViskAnna.Gateway.UnitTests/

RUN dotnet restore "./ViskAnna.Gateway/ViskAnna.Gateway.csproj"
RUN dotnet restore "./ViskAnna.Gateway.UnitTests/ViskAnna.Gateway.UnitTests.csproj"

COPY . ./

RUN dotnet publish "./ViskAnna.Gateway/ViskAnna.Gateway.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish ./

EXPOSE 5000

ENTRYPOINT ["dotnet", "ViskAnna.Gateway.dll"]
