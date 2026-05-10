FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER root
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]
COPY [".editorconfig", "."]
COPY ["AnroveTeledoc.Domain/AnroveTeledoc.Domain.csproj", "AnroveTeledoc.Domain/"]
COPY ["AnroveTeledoc.Contracts/AnroveTeledoc.Contracts.csproj", "AnroveTeledoc.Contracts/"]
COPY ["AnroveTeledoc.Application/AnroveTeledoc.Application.csproj", "AnroveTeledoc.Application/"]
COPY ["AnroveTeledoc.Infrastructure.Postgres/AnroveTeledoc.Infrastructure.Postgres.csproj", "AnroveTeledoc.Infrastructure.Postgres/"]
COPY ["AnroveTeledoc.Infrastructure.Redis/AnroveTeledoc.Infrastructure.Redis.csproj", "AnroveTeledoc.Infrastructure.Redis/"]
COPY ["AnroveTeledoc.Web/AnroveTeledoc.Web.csproj", "AnroveTeledoc.Web/"]
RUN dotnet restore "AnroveTeledoc.Web/AnroveTeledoc.Web.csproj"
COPY . .
WORKDIR "/src/AnroveTeledoc.Web"
RUN dotnet build "./AnroveTeledoc.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build
RUN dotnet tool install --global dotnet-ef --version 10.0.0
ENV PATH="/root/.dotnet/tools:${PATH}"
RUN dotnet ef migrations bundle \
    --project "../AnroveTeledoc.Infrastructure.Postgres/AnroveTeledoc.Infrastructure.Postgres.csproj" \
    --startup-project "AnroveTeledoc.Web.csproj" \
    --context "AndoveTeledocDbContext" \
    --output /app/efbundle-postgres \
    --configuration $BUILD_CONFIGURATION \
    --verbose

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./AnroveTeledoc.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
COPY --from=build /app/efbundle-postgres .
USER root
RUN chmod +x efbundle-postgres
USER $APP_UID
ENTRYPOINT ["dotnet", "AnroveTeledoc.Web.dll"]
