FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["company.EventDispatcher/company.EventDispatcher.csproj", "company.EventDispatcher/"]
COPY ["company.Shared/company.Shared.csproj", "company.Shared/"]
COPY ["company.Infrastructure/company.Infrastructure.csproj", "company.Infrastructure/"]
RUN dotnet restore "company.EventDispatcher/company.EventDispatcher.csproj"

COPY . .
#WORKDIR /src/company.EventDispatcher
RUN dotnet build "company.EventDispatcher/company.EventDispatcher.csproj" -c $BUILD_CONFIGURATION -o /app/build


FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "company.EventDispatcher/company.EventDispatcher.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "company.EventDispatcher.dll"]
