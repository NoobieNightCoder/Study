@echo off
copy /Y in_%1.txt input.txt >nul
main.exe >nul
if %errorlevel%==%2 (echo Test %1: PASSED) else (echo Test %1: FAILED)