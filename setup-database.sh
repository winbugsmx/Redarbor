#!/bin/bash

echo "Starting SQL Server container..."
docker-compose up -d sqlserver

echo "Waiting for SQL Server to be ready..."
sleep 15

echo "Running database migrations..."
cd WebAPI
dotnet ef database update --project ../Inventory.Infrastructure --startup-project .

if [ $? -eq 0 ]; then
    echo "Database migrations completed successfully!"
else
    echo "Migration failed. Please check the error messages above."
fi

cd ..





