@echo off
setlocal EnableExtensions

:: Always use native 64-bit PowerShell even when launched from 32-bit Total Commander / file managers!
set "PS64=%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe"
if exist "%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe" set "PS64=%SystemRoot%\Sysnative\WindowsPowerShell\v1.0\powershell.exe"

:: Auto-elevate to Administrator
net session >nul 2>&1
if %errorlevel% neq 0 (
  echo Requesting Administrator privileges...
  "%PS64%" -NoProfile -Command "Start-Process -FilePath '%~f0' -Verb RunAs"
  exit /b
)

cd /d "%~dp0"
title AMD UMD Swapper (DX12 / Vulkan / OpenGL + Adrenalin ReLive)
"%PS64%" -STA -NoProfile -ExecutionPolicy Bypass -File "%~dp0Tools\UMD_Swapper.ps1"
