FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/Services/Supplier/Supplier.API/Supplier.API.csproj", "src/Services/Supplier/Supplier.API/"]
COPY ["src/Services/Supplier/Supplier.Application/Supplier.Application.csproj", "src/Services/Supplier/Supplier.Application/"]
COPY ["src/Services/Supplier/Supplier.Domain/Supplier.Domain.csproj", "src/Services/Supplier/Supplier.Domain/"]
COPY ["src/Services/Supplier/Supplier.Infrastructure/Supplier.Infrastructure.csproj", "src/Services/Supplier/Supplier.Infrastructure/"]
COPY ["src/BuildingBlocks/EventBus/EventBus.csproj", "src/BuildingBlocks/EventBus/"]
COPY ["src/BuildingBlocks/EventBus.RabbitMQ/EventBus.RabbitMQ.csproj", "src/BuildingBlocks/EventBus.RabbitMQ/"]
RUN dotnet restore "src/Services/Supplier/Supplier.API/Supplier.API.csproj"
COPY . .
WORKDIR "/src/src/Services/Supplier/Supplier.API"
RUN dotnet publish "Supplier.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "Supplier.API.dll"]
