<#
.SYNOPSIS
  Akıllı Kiler veritabanını siler ve migration + örnek verilerle (seed) yeniden oluşturur.
.DESCRIPTION
  Seed tarihleri çalıştırıldığı güne göre hesaplanır; ekran görüntüsü öncesi taze veri için kullanın.
  Eklediğiniz bütün malzeme, stok ve tarifler SİLİNİR. Docker Desktop açık ve akillikiler-db çalışıyor olmalıdır.
.PARAMETER Evet
  Onay sormadan devam eder.
#>
param([switch]$Evet)

$ErrorActionPreference = 'Stop'
$kok = Split-Path -Parent $PSScriptRoot

if (-not $Evet) {
    $cevap = Read-Host 'Veritabanı silinip örnek verilerle yeniden oluşturulacak. Devam edilsin mi? (e/H)'
    if ($cevap -notin @('e', 'E', 'evet', 'Evet')) { Write-Host 'Vazgeçildi.'; return }
}

$calisiyor = docker ps --filter "name=akillikiler-db" --filter "status=running" --format '{{.Names}}'
if (-not $calisiyor) {
    Write-Error "akillikiler-db konteyneri çalışmıyor. Önce 'docker compose up -d' komutunu çalıştırın."
}

dotnet run --project (Join-Path $kok 'src/AkilliKiler.UI') -- --sifirla --evet --cik
if ($LASTEXITCODE -ne 0) { Write-Error 'Sıfırlama başarısız oldu.' }
Write-Host 'Veritabanı sıfırlandı ve örnek verilerle yeniden oluşturuldu.'
