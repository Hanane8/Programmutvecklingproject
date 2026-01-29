FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy only the csproj first
COPY Viskanna.Campaign/Viskanna.Campaign.csproj ./

RUN dotnet restore "./Viskanna.Campaign.csproj"

# Copy the rest of the files
COPY Viskanna.Campaign ./

RUN dotnet publish "./Viskanna.Campaign.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish ./

EXPOSE 8080
