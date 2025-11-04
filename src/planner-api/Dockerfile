# =========
# BUILD STAGE
# =========
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy the shared contracts project and this API project into the container
COPY ./contracts ./contracts
COPY ./planner-api ./planner-api

# Restore packages for this project
WORKDIR /src/planner-api
RUN dotnet restore

# Publish a release build to /app
RUN dotnet publish -c Release -o /app /p:UseAppHost=false

# =========
# RUNTIME STAGE
# =========
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Install curl for healthchecks (tiny, reliable)
RUN apt-get update && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
    
COPY --from=build /app ./

EXPOSE 8080

ENTRYPOINT ["dotnet", "planner-api.dll"]
