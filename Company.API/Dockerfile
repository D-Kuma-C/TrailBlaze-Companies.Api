FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Company.API/Company.API.csproj", "Company.API/"]
COPY ["company.Shared/company.Shared.csproj", "company.Shared/"]
COPY ["company.Infrastructure/company.Infrastructure.csproj", "company.Infrastructure/"]
RUN dotnet restore "Company.API/Company.API.csproj"
COPY . .
WORKDIR /src/Company.API
RUN dotnet build "Company.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Company.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
RUN groupadd -g 1500 appGroup && \
    useradd -u 1001 -g appGroup -m apiUser
USER apiUser
ENTRYPOINT ["dotnet", "Company.API.dll"]
