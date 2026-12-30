@echo off
setlocal
pushd "%~dp0"
where py >nul 2>&1
if errorlevel 1 (
 python Sakura.py
) else (
 py -3 Sakura.py
)
if errorlevel 1 pause
popd
