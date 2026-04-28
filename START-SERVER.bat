@echo off
title QuizZone Server
echo =====================================
echo   QuizZone Server ishga tushmoqda...
echo =====================================
echo.
echo Server manzili: http://localhost:5000
echo Brauzerda http://localhost:5000 ni oching
echo.
echo Serverni to'xtatish uchun: Ctrl+C bosing
echo =====================================
echo.
cd /d "%~dp0QuizZone.API"
dotnet run --urls "http://localhost:5000"
pause
