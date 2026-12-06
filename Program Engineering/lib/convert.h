#pragma once

#include "settings.h"

int calcDigitSum(int num);

// Обе функции возвращают строку, выделенную через malloc (её нужно освободить через free / FreeNums).
// Возвращают NULL, если num < 0 или не хватило памяти.
char* ConvertToBin(int num);
char* ReverseNum(int num);

// Заполняет answer[0..count-1] строками. При ошибке всё уже выделенное освобождается.
// Возвращает OK, INCORRECT_DATA_ERROR (NULL-указатель, count < 0, отрицательное число) или MEMORY_ERROR.
ProgrammCode ConvertNums(const int array[], int count, char* answer[]);
void FreeNums(char* answer[], int count);

#include "convert.c"