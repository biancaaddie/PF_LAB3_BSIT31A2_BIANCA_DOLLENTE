# Greed Island Card Manager - Database Setup Script
# This script sets up both databases for the application

Write-Host "🃏 Setting up Greed Island Card Manager Databases..." -ForegroundColor Green
Write-Host ""

# Check if dotnet CLI is available
Write-Host "Checking .NET CLI..." -ForegroundColor Yellow
if (!(Get-Command "dotnet" -ErrorAction SilentlyContinue)) {
    Write-Host "❌ .NET CLI not found. Please install .NET 8.0 SDK first." -ForegroundColor Red
    exit 1
}

Write-Host "✅ .NET CLI found" -ForegroundColor Green
Write-Host ""

# Restore packages first
Write-Host "📦 Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Package restore failed" -ForegroundColor Red
    exit 1
}
Write-Host "✅ Packages restored successfully" -ForegroundColor Green
Write-Host ""

# Build the project
Write-Host "🔨 Building project..." -ForegroundColor Yellow
dotnet build
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Build failed. Please check for compilation errors." -ForegroundColor Red
    exit 1
}
Write-Host "✅ Project built successfully" -ForegroundColor Green
Write-Host ""

# Setup Identity Database
Write-Host "🔐 Setting up Identity Database (User Authentication)..." -ForegroundColor Yellow
Write-Host "Creating migration for ApplicationDbContext..." -ForegroundColor Gray
dotnet ef migrations add InitialIdentityMigration --context ApplicationDbContext
if ($LASTEXITCODE -ne 0) {
    Write-Host "⚠️  Migration may already exist, continuing..." -ForegroundColor Yellow
}

Write-Host "Updating Identity database..." -ForegroundColor Gray
dotnet ef database update --context ApplicationDbContext
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Identity database update failed" -ForegroundColor Red
    exit 1
}
Write-Host "✅ Identity Database (GreedIslandIdentity) created successfully" -ForegroundColor Green
Write-Host ""

# Setup Cards Database
Write-Host "🃏 Setting up Cards Database (Greed Island Cards)..." -ForegroundColor Yellow
Write-Host "Creating migration for GreedDbContext..." -ForegroundColor Gray
dotnet ef migrations add InitialCardMigration --context GreedDbContext
if ($LASTEXITCODE -ne 0) {
    Write-Host "⚠️  Migration may already exist, continuing..." -ForegroundColor Yellow
}

Write-Host "Updating Cards database..." -ForegroundColor Gray
dotnet ef database update --context GreedDbContext
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Cards database update failed" -ForegroundColor Red
    exit 1
}
Write-Host "✅ Cards Database (GreedIslandCards) created successfully" -ForegroundColor Green
Write-Host ""

# Final summary
Write-Host "🎉 Database setup completed successfully!" -ForegroundColor Green
Write-Host ""
Write-Host "📊 Summary:" -ForegroundColor Cyan
Write-Host "  • Identity Database: GreedIslandIdentity (User authentication)" -ForegroundColor White
Write-Host "  • Cards Database: GreedIslandCards (Card data)" -ForegroundColor White
Write-Host "  • Connection: SQL Server LocalDB" -ForegroundColor White
Write-Host ""
Write-Host "🚀 You can now run the application with:" -ForegroundColor Cyan
Write-Host "   dotnet run" -ForegroundColor White
Write-Host ""
Write-Host "🌐 The application will be available at:" -ForegroundColor Cyan
Write-Host "   https://localhost:5001" -ForegroundColor White
Write-Host "   http://localhost:5000" -ForegroundColor White
Write-Host ""
Write-Host "Happy coding! May your Greed Island collection grow strong! 🃏✨" -ForegroundColor Magenta
