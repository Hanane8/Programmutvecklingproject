FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5002

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project files
COPY ["ViskAnna.Rag.csproj", "./"]

# Restore dependencies
RUN dotnet restore "ViskAnna.Rag.csproj"

# Copy source code
COPY . .

# Build
RUN dotnet build "ViskAnna.Rag.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ViskAnna.Rag.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ViskAnna.Rag.dll"]
