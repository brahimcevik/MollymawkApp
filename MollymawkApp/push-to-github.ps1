# GitHub'a Yükleme Scripti
# Kullanım: .\push-to-github.ps1 -GitHubUrl "https://github.com/kullaniciadi/MollymawkApp.git"

param(
    [Parameter(Mandatory=$true)]
    [string]$GitHubUrl
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "GitHub'a Yükleme İşlemi Başlatılıyor..." -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Mevcut remote'u kontrol et
$existingRemote = git remote get-url origin 2>$null
if ($existingRemote) {
    Write-Host "Mevcut remote bulundu: $existingRemote" -ForegroundColor Yellow
    $replace = Read-Host "Değiştirmek ister misiniz? (E/H)"
    if ($replace -eq "E" -or $replace -eq "e") {
        git remote remove origin
        Write-Host "Eski remote kaldırıldı." -ForegroundColor Green
    } else {
        Write-Host "İşlem iptal edildi." -ForegroundColor Red
        exit
    }
}

# Remote ekle
Write-Host "Remote ekleniyor: $GitHubUrl" -ForegroundColor Yellow
git remote add origin $GitHubUrl

if ($LASTEXITCODE -eq 0) {
    Write-Host "✓ Remote başarıyla eklendi!" -ForegroundColor Green
} else {
    Write-Host "✗ Remote eklenirken hata oluştu!" -ForegroundColor Red
    exit 1
}

# Branch'i main olarak ayarla
Write-Host "Branch main olarak ayarlanıyor..." -ForegroundColor Yellow
git branch -M main

# Push yap
Write-Host "GitHub'a push yapılıyor..." -ForegroundColor Yellow
Write-Host ""

git push -u origin main

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "✓ Başarıyla GitHub'a yüklendi!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "Repository URL: $GitHubUrl" -ForegroundColor Cyan
} else {
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Red
    Write-Host "✗ Push sırasında hata oluştu!" -ForegroundColor Red
    Write-Host "========================================" -ForegroundColor Red
    Write-Host ""
    Write-Host "Olası nedenler:" -ForegroundColor Yellow
    Write-Host "1. GitHub repository henüz oluşturulmamış olabilir" -ForegroundColor Yellow
    Write-Host "2. GitHub kullanıcı adı/şifre veya token gerekebilir" -ForegroundColor Yellow
    Write-Host "3. İnternet bağlantısı kontrol edin" -ForegroundColor Yellow
}

