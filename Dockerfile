# Build stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Install EF Core tools
RUN dotnet tool install --global dotnet-ef

# Copy solution and project files
COPY ["API.sln", "./"]
COPY ["src/API/API.csproj", "src/API/"]
COPY ["src/Application/Application.csproj", "src/Application/"]
COPY ["src/Domain/Domain.csproj", "src/Domain/"]
COPY ["src/Infrastructure/Infrastructure.csproj", "src/Infrastructure/"]
COPY ["tests/Domain.UnitTests/Domain.UnitTests.csproj", "tests/Domain.UnitTests/"]
COPY ["tests/Application.UnitTests/Application.UnitTests.csproj", "tests/Application.UnitTests/"]
COPY ["tests/Controller.UnitTests/Controller.UnitTests.csproj", "tests/Controller.UnitTests/"]
COPY ["tests/Service.UnitTests/Service.UnitTests.csproj", "tests/Service.UnitTests/"]

# Restore dependencies
RUN dotnet restore

# Copy the rest of the source code
COPY src/ ./src/
COPY tests/ ./tests/

# Build and publish
RUN dotnet build "src/API/API.csproj" -c Release -o /app/build
RUN dotnet publish "src/API/API.csproj" -c Release -o /app/publish /p:UseAppHost=false



# Final stage
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS final
WORKDIR /app

COPY . .
# # Install certificates, netcat and EF Core tools
RUN apt-get update && \
    apt-get install -y ca-certificates netcat-traditional && \
    rm -rf /var/lib/apt/lists/* && \
    dotnet tool install --global dotnet-ef

# # Create directory for HTTPS certificates
# RUN mkdir -p /https

# # Copy entrypoint script
COPY entrypoint.sh /app/entrypoint.sh
RUN chmod +x /app/entrypoint.sh

COPY --from=build /app/publish .
COPY --from=build /src/src/Infrastructure /app/src/Infrastructure
COPY --from=build /src/src/API /app/src/API

# Expose ports for HTTP and HTTPS
EXPOSE 80
EXPOSE 443


# Set the entry point
ENTRYPOINT ["/app/entrypoint.sh"]
# ENTRYPOINT ["dotnet", "API.dll"]

# RUN WITH HTTPS
# docker build -t ddd-sentinel-api .
# docker run -d \
#   -p 5254:5254 \
#   -p 7186:443 \
#   -e 'ASPNETCORE_ENVIRONMENT=Development' \
#   -e 'ASPNETCORE_URLS=http://+:5254;https://+:443' \
#   -e 'ASPNETCORE_Kestrel__Certificates__Default__Path=/https/aspnetapp.pfx' \
#   -e 'ASPNETCORE_Kestrel__Certificates__Default__Password=YourSecurePassword123!' \
#   -e 'ConnectionStrings__DefaultConnection=Host=postgres-sandbox-api.cly4oquyimkk.us-east-1.rds.amazonaws.com;Database=INITIAL_DB_NAME;Username=MASTER_DB_USERNAME;Password=MASTER_DB_PASSWORD' \
#   -v "$(pwd)/certificates:/https:ro" \
#   --name ddd-sentinel-api ddd-sentinel-api
#


# RUN NOT HTTPS
# docker run -d \
#   -p 5254:5254 \
#   -p 7186:443 \
#   -e 'ASPNETCORE_URLS=http://+:5254;https://+:443' \
#   -e 'ConnectionStrings__DefaultConnection=Host=postgres-sandbox-api.cly4oquyimkk.us-east-1.rds.amazonaws.com;Database=INITIAL_DB_NAME;Username=MASTER_DB_USERNAME;Password=MASTER_DB_PASSWORD' \
#   -v "$(pwd)/certificates:/https:ro" \
#   --name api-sandbox api-sandbox

# DEPLOY TERRAFORM
# docker build -t api-sandbox .
# docker run -d \
#   -p 5254:5254 \
#   -e 'ASPNETCORE_URLS=http://+:5254' \
#   -e 'ConnectionStrings__DefaultConnection=Host=postgres-sandbox-api.cly4oquyimkk.us-east-1.rds.amazonaws.com;Database=INITIAL_DB_NAME;Username=MASTER_DB_USERNAME;Password=MASTER_DB_PASSWORD' \
#   --name api-sandbox api-sandbox

# docker logs ddd-sentinel-api
# http://localhost:5254/swagger/index.html
#https://localhost:7186/swagger/index.html

# dotnet ef migrations add InitialCreate --project src/Infrastructure --startup-project src/API
# dotnet ef database update --project src/Infrastructure --startup-project src/API

# comando para criar novas migrações
# dotnet ef migrations add NomeDaMigracao --project src/Infrastructure --startup-project src/API

# comando para aplicar as migrações
# dotnet ef database update --project src/Infrastructure --startup-project src/API