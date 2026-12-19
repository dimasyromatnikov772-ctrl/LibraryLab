@echo off
chcp 65001 >nul
cd /d "%~dp0"
if not exist ".git" (
  echo Откройте копию проекта, полученную через git clone.
  pause
  exit /b 1
)
git remote get-url origin || goto failed
echo Будут сохранены изменения проекта и отправлены в origin.
git status --short
choice /c YN /m "Сохранить и отправить? Y - да, N - нет"
if errorlevel 2 exit /b 0
git add -- Library.UI Library.BLL Library.DAL LibraryLab.sln Check.sql docs README.md .github/workflows/check.yml .gitignore Start.cmd Save.cmd || goto failed
git diff --cached --quiet
if errorlevel 1 (
  git commit -m "Обновление проекта библиотеки" || goto failed
)
git push origin HEAD || goto failed
echo Изменения отправлены.
pause
exit /b 0
:failed
echo Проверьте подключение к GitHub и сообщения Git выше.
pause
exit /b 1
