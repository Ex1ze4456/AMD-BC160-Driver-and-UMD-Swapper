@echo off
setlocal EnableExtensions

:: Auto-elevate to Administrator
net session >nul 2>&1
if %errorlevel% neq 0 (
  echo Requesting Administrator privileges...
  powershell -NoProfile -Command "Start-Process -FilePath '%~f0' -Verb RunAs"
  exit /b
)

cd /d "%~dp0"
title AMD UMD Swapper (DX12 / Vulkan / OpenGL + Adrenalin ReLive)
powershell -STA -NoProfile -ExecutionPolicy Bypass -File "%~dp0Tools\UMD_Swapper.ps1"
