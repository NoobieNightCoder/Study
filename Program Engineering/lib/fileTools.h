#pragma once

#include "settings.h"
#include <stdio.h>

#define LINE_BUFFER_SIZE 1024

int isFileEmptyOrWhitespace(FILE* file);
ProgrammCode ReadFile(FILE* file, int array[MAX_NUMBERS], int* count);
void WriteFile(char* answer[], int count, FILE* file);

#include "fileTools.c"