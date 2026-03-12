FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["company.Subscriber/company.Subscriber.csproj", "company.Subscriber/"]
COPY ["company.Shared/company.Shared.csproj", "company.Shared/"]
COPY ["company.Infrastructure/company.Infrastructure.csproj", "company.Infrastructure/"]
RUN dotnet restore "company.Subscriber/company.Subscriber.csproj"

COPY . .
WORKDIR /src/company.Subscriber
RUN dotnet build "company.Subscriber.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "company.Subscriber.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false



FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
RUN groupadd -g 1500 appGroup && \
    useradd -u 1002 -g appGroup -m subscriberUser
USER subscriberUser
ENTRYPOINT ["dotnet", "company.Subscriber.dll"]