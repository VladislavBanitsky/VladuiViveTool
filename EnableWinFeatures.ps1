#Requires -RunAsAdministrator
# ============================================================
#  Включение новых функций Windows 11 26H2 (сборка 26300.10075 / KB5132057)
# ============================================================

$ErrorActionPreference = 'Stop'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12

# --- 1. Скачиваем и распаковываем ViVeTool -------------------
# Для процессоров Intel/AMD. Для ARM (Snapdragon) замените URL
# на .../ViVeTool-v0.3.4-SnapdragonArm64.zip
$viveUrl = 'https://github.com/thebookisclosed/ViVe/releases/download/v0.3.4/ViVeTool-v0.3.4-IntelAmd.zip'
$viveDir = Join-Path $env:LOCALAPPDATA 'ViVeTool'
$viveExe = Join-Path $viveDir 'ViVeTool.exe'

if (-not (Test-Path $viveExe)) {
    Write-Host 'Скачиваю ViVeTool...' -ForegroundColor Cyan
    $zip = Join-Path $env:TEMP 'ViVeTool.zip'
    Invoke-WebRequest -Uri $viveUrl -OutFile $zip -UseBasicParsing
    if (Test-Path $viveDir) { Remove-Item $viveDir -Recurse -Force }
    Expand-Archive -Path $zip -DestinationPath $viveDir -Force
    Remove-Item $zip -Force
}

# --- 2. Список функций: название -> Feature ID ---------------
$features = [ordered]@{
    'Feature bundle: все новинки KB5132057'         = '61161304'
    'Новый интерфейс поиска (базовый флаг)'         = '58381341'
    'Новый интерфейс поиска (доп. флаги)'           = '59210771,59210767'
    'Современный диалог «Выполнить» (Run)'          = '58527096,57259990,58381341'
    'Тёмная тема для «Параметры папок»'             = '58383338'
    '«Умный» размер файлов в Проводнике'            = '61014711'
    'Быстрые настройки в режиме Xbox'               = '27829265'
    'Расширенная настройка меню «Пуск»'             = '61754985'
    'Новое контекстное меню Проводника'             = '49453572,60813048'
    'Современный диалог «Завершение работы»'        = '58288238'
    'Вспомогательные компоненты'                    = '48433719,61161244,59203365'
}

# --- 3. Включаем по очереди и показываем результат -----------
foreach ($f in $features.GetEnumerator()) {
    Write-Host ("`n>> {0}  (id: {1})" -f $f.Key, $f.Value) -ForegroundColor Cyan
    & $viveExe /enable /id:$($f.Value) | Out-Host
}

# --- 4. Проверяем, какие флаги реально приняты ---------------
Write-Host "`n--- Проверка состояния флагов ---" -ForegroundColor Yellow
$features.Values -split ',' | Select-Object -Unique | ForEach-Object {
    & $viveExe /query /id:$($_.Trim()) | Out-Host
}

# --- 5. Перезагрузка ------------------------------------------
Write-Host "`nГотово. Изменения применятся после перезагрузки." -ForegroundColor Green
if ((Read-Host 'Перезагрузить сейчас? (y/n)') -eq 'y') { Restart-Computer }
