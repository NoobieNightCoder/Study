#pragma once

#define MAX_NUMBERS 10

typedef enum {
    OK,
    FILE_NOT_EXIST_ERROR,
    EMPTY_FILE_ERROR,
    INCORRECT_DATA_ERROR,
    MEMORY_ERROR
} ProgrammCode;

const char* readFileName = "input.txt";
const char* writeFileName = "output.txt";