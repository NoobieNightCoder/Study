@echo off
cls

echo === Tests with errors ===
call test_nofile.bat
for %%i in (1) do call test_err.bat %%i 2
for %%i in (2 3 4 5 6) do call test_err.bat %%i 3

echo.
echo === Tests with correct data ===
for %%i in (7 8 9 10 11 12 13) do call test_ok.bat %%i

pause