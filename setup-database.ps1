# Write-Host "Installing dotnet-ef..." -ForegroundColor Green
# dotnet tool install --global dotnet-ef --version 8.0.0

# Write-Host "Starting SQL Server container..." -ForegroundColor Green
# docker-compose up -d sqlserver

# Write-Host "Waiting for SQL Server to be ready..." -ForegroundColor Yellow
# Start-Sleep -Seconds 15

# Write-Host "Running database migrations..." -ForegroundColor Green
# Set-Location Inventory.WebAPI
# dotnet ef database update --project ..\Inventory.Infrastructure --startup-project .

# if ($LASTEXITCODE -eq 0) {
#     Write-Host "Database migrations completed successfully!" -ForegroundColor Green
# } else {
#     Write-Host "Migration failed. Please check the error messages above." -ForegroundColor Red
# }

# Write-Host "Starting API container..." -ForegroundColor Green
# docker-compose up -d api

# Set-Location ..
# # 

Write-Host "=====================================" -ForegroundColor Cyan
Write-Host "  Inventory System - Database Setup  " -ForegroundColor Cyan
Write-Host "=====================================" -ForegroundColor Cyan
Write-Host ""

# Detener y limpiar contenedores anteriores
Write-Host "🧹 Limpiando contenedores anteriores..." -ForegroundColor Yellow
docker-compose down -v

Write-Host ""
Write-Host "🚀 Iniciando servicios con Docker Compose..." -ForegroundColor Green
docker-compose up -d

Write-Host ""
Write-Host "⏳ Esperando a que los servicios estén listos..." -ForegroundColor Yellow
Write-Host "   (Esto puede tomar 30-60 segundos)" -ForegroundColor Gray

# Esperar a que la API esté lista (incluye tiempo para migraciones)
$maxAttempts = 30
$attempt = 0
$apiReady = $false

while ($attempt -lt $maxAttempts -and -not $apiReady) {
    $attempt++
    Start-Sleep -Seconds 2
    
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:8080/health" -TimeoutSec 2 -ErrorAction SilentlyContinue
        if ($response.StatusCode -eq 200) {
            $apiReady = $true
        }
    }
    catch {
        Write-Host "." -NoNewline -ForegroundColor Gray
    }
}

Write-Host ""
Write-Host ""

if ($apiReady) {
    Write-Host "✅ ¡Servicios listos!" -ForegroundColor Green
    Write-Host ""
    Write-Host "📊 SQL Server: " -NoNewline -ForegroundColor Cyan
    Write-Host "localhost:1433" -ForegroundColor White
    Write-Host "🌐 API:        " -NoNewline -ForegroundColor Cyan
    Write-Host "http://localhost:8080" -ForegroundColor White
    Write-Host "📖 Swagger:    " -NoNewline -ForegroundColor Cyan
    Write-Host "http://localhost:8080/swagger" -ForegroundColor White
    Write-Host ""
    Write-Host "💡 Las migraciones se aplicaron automáticamente" -ForegroundColor Green
    Write-Host ""
    Write-Host "Para ver los logs:" -ForegroundColor Yellow
    Write-Host "  docker-compose logs -f api" -ForegroundColor Gray
} else {
    Write-Host "⚠️  Los servicios están iniciando pero aún no responden" -ForegroundColor Yellow
    Write-Host ""
    Write-Host "Verifica los logs con:" -ForegroundColor Yellow
    Write-Host "  docker-compose logs api" -ForegroundColor Gray
    Write-Host "  docker-compose logs sqlserver" -ForegroundColor Gray
}

Write-Host ""
Write-Host "Para detener los servicios:" -ForegroundColor Yellow
Write-Host "  docker-compose down" -ForegroundColor Gray
Write-Host ""