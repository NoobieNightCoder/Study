@echo off
del input.txt 2>nul
main.exe >nul
if %errorlevel%==1 (echo Test nofile: PASSED) else (echo Test nofile: FAILED)