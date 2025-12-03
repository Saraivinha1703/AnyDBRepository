FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

COPY . .
RUN dotnet restore
RUN dotnet build
RUN dotnet publish "./ApiTest/ApiTest.csproj" -c Release -o /api/publish

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS publish

EXPOSE 8081
EXPOSE 8080

COPY --from=build /api/publish /api
COPY --from=build /src /src

WORKDIR /src/ApiTest

RUN dotnet new tool-manifest
RUN dotnet tool install dotnet-ef --version 9.0.9
RUN dotnet tool restore
