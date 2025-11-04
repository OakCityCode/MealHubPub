# =========
# BUILD STAGE
# =========
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy only what we need to build web-frontend
COPY ./web-frontend ./web-frontend

WORKDIR /src/web-frontend
RUN dotnet restore
RUN dotnet publish -c Release -o /app /p:UseAppHost=false

# =========
# RUNTIME STAGE
# =========
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

COPY --from=build /app ./

EXPOSE 8080

ENTRYPOINT ["dotnet", "web-frontend.dll"]
