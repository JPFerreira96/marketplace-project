FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY Marketplace.sln ./
COPY Marketplace.Api/Marketplace.Api.csproj Marketplace.Api/
COPY Marketplace.Api.Tests/Marketplace.Api.Tests.csproj Marketplace.Api.Tests/
RUN dotnet restore Marketplace.sln
COPY . .
RUN dotnet publish Marketplace.Api/Marketplace.Api.csproj -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Marketplace.Api.dll"]
