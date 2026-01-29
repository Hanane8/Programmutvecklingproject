FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project file and restore
COPY ViskAnna.Ollama.csproj ./
RUN dotnet restore "ViskAnna.Ollama.csproj"

# Copy source code and build
COPY . ./
RUN dotnet publish "ViskAnna.Ollama.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish ./

EXPOSE 5001

ENTRYPOINT ["dotnet", "ViskAnna.Ollama.dll"]
