@echo off
setlocal DisableDelayedExpansion
call "%SAKURA_BATCH%" %SAKURA_ARCH% 1>&2
if errorlevel 1 exit /b 1
"%SAKURA_PY%" -I "%~dp0vs_setup.py"
exit /b %errorlevel%
