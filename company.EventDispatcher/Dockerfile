FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["company.EventDispatcher/company.EventDispatcher.csproj", "company.EventDispatcher/"]
COPY ["company.Infrastructure/company.Infrastructure.csproj", "company.Infrastructure/"]
COPY ["company.Shared/company.Shared.csproj", "company.Shared/"]
RUN dotnet restore "company.EventDispatcher/company.EventDispatcher.csproj"
COPY . .
WORKDIR /src/company.EventDispatcher
RUN dotnet build "company.EventDispatcher.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "company.EventDispatcher.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
# COPY ["company.EventDispatcher/wait-for-kafka.sh", "/usr/local/bin/"]
# RUN chmod +x /usr/local/bin/wait-for-kafka.sh
ENTRYPOINT ["dotnet", "company.EventDispatcher.dll"]
# ENTRYPOINT ["wait-for-kafka.sh"]
# CMD ["dotnet", "company.EventDispatcher.dll"]