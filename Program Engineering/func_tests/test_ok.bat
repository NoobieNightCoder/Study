@echo off
copy /Y in_%1.txt input.txt >nul
del output.txt 2>nul
main.exe >nul
fc /W output.txt out_%1.txt >nul && (echo Test %1: PASSED) || (echo Test %1: FAILED)