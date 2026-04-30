FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Microservice.API/Microservice.API.csproj", "Microservice.API/"]
COPY ["Microservice.Application/Microservice.Application.csproj", "Microservice.Application/"]
COPY ["Microservice.Domain/Microservice.Domain.csproj", "Microservice.Domain/"]
COPY ["Microservice.Infrastructure/Microservice.Infrastructure.csproj", "Microservice.Infrastructure/"]
RUN dotnet restore "Microservice.API/Microservice.API.csproj"

COPY . .
WORKDIR "/src/Microservice.API"
RUN dotnet build "Microservice.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Microservice.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "Microservice.API.dll"]
