#!/usr/bin/env bash

cd /src/ApiTest

echo "Starting migrations work..."

dotnet ef migrations add Initial --context PostgresDbContext
dotnet ef database update --context PostgresDbContext

echo "Migrations done."
