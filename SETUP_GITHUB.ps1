chcp 65001 | Out-Null

Write-Host "=== Публикация RecipeInspector на GitHub ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "Запусти эти команды в PowerShell из папки RecipeInspector:" -ForegroundColor Yellow
Write-Host ""

$repoPath = Split-Path -Parent $MyInvocation.MyCommand.Path

Write-Host "# 1. Войди в GitHub CLI (нужно один раз):"
Write-Host "gh auth login" -ForegroundColor Green
Write-Host ""
Write-Host "# 2. Создай репозиторий и запушь:"
Write-Host "gh repo create stacklands-recipe-inspector --public --source=. --remote=origin --push" -ForegroundColor Green
Write-Host ""
Write-Host "# 3. Запушь теги:"
Write-Host "git push origin --tags" -ForegroundColor Green
Write-Host ""
Write-Host "# Или если уже есть remote:"
Write-Host "git remote add origin https://github.com/SoberFurry/stacklands-recipe-inspector.git" -ForegroundColor Green
Write-Host "git push -u origin master" -ForegroundColor Green
Write-Host "git push origin --tags" -ForegroundColor Green
Write-Host ""
Write-Host "=== Структура коммитов ===" -ForegroundColor Cyan

Set-Location $repoPath
git log --oneline --decorate

Read-Host "`nНажмите Enter для выхода"
