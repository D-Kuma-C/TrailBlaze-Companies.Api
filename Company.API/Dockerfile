FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
# COPY ["Company.API/company.Api.csproj", "Company.API/"]
# COPY ["company.Shared/company.Shared.csproj", "company.Shared/"]
# COPY ["company.Infrastructure/company.Infrastructure.csproj", "company.Infrastructure/"]
COPY ["Company.API/Company.API.csproj", "./"]
COPY ["company.Shared/company.Shared.csproj", "../company.Shared/"]
COPY ["company.Infrastructure/company.Infrastructure.csproj", "../company.Infrastructure/"]
# RUN dotnet restore "Company.API/company.Api.csproj"
RUN dotnet restore "Company.API.csproj"

COPY . .
WORKDIR /src/Company.API
# RUN dotnet build "company.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build
RUN dotnet build "Company.API.csproj" -c $BUILD_CONFIGURATION -o /app/build
#check to see pipeline errors
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
# RUN dotnet publish "company.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false
RUN dotnet publish "Company.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false


FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Company.API.dll"]
