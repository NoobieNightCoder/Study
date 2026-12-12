#pragma once

#include "settings.h"

int calcDigitSum(int num);

char* ConvertToBin(int num);
char* ReverseNum(int num);

ProgrammCode ConvertNums(const int array[], int count, char* answer[]);
void FreeNums(char* answer[], int count);

#include "convert.c"