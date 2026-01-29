FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src


COPY ViskAnna.Gateway.csproj ./
RUN dotnet restore "ViskAnna.Gateway.csproj"

COPY . ./


RUN dotnet publish "ViskAnna.Gateway.csproj" -c Release -o /app/publish


FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./

EXPOSE 5000
ENTRYPOINT ["dotnet", "ViskAnna.Gateway.dll"]
