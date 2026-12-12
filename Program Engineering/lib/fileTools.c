#include "fileTools.h"

#include <stdlib.h>
#include <ctype.h>
#include <limits.h>
#include <errno.h>

int isFileEmptyOrWhitespace(FILE* file) {
    int result = 1;

    int ch;
    while(result && (ch = fgetc(file)) != EOF) {
        if(!isspace((unsigned char)ch)) {
            result = 0;
        }
    }
    rewind(file);

    return result;
}

ProgrammCode ReadFile(FILE* file, int array[MAX_NUMBERS], int* count) {
    ProgrammCode result = OK;
    char line[LINE_BUFFER_SIZE];
    char *ptr = line;
    char *endptr = NULL;

    if (file == NULL) {
        result = FILE_NOT_EXIST_ERROR;
    }
    if (result == OK && (array == NULL || count == NULL)) {
        result = INCORRECT_DATA_ERROR;
    }

    if (result == OK) {
        *count = 0;

        if (fgets(line, sizeof(line), file) == NULL) {
            *count = -1;
            line[0] = '\0';
        }
    }

    while (result == OK && *ptr != '\0') {
        while (isspace((unsigned char)*ptr)) {
            ptr++;
        }

        if (*ptr != '\0') {
            long val = 0;

            if (!isdigit((unsigned char)*ptr)) {
                result = INCORRECT_DATA_ERROR;
            }

            if (result == OK && *count >= MAX_NUMBERS) {
                result = INCORRECT_DATA_ERROR;
            }

            if (result == OK) {
                errno = 0;
                val = strtol(ptr, &endptr, 10);
            }

            if (result == OK && !isspace((unsigned char)*endptr) && *endptr != '\0') {
                result = INCORRECT_DATA_ERROR;
            }

            if (result == OK && (errno == ERANGE || val > INT_MAX)) {
                result = INCORRECT_DATA_ERROR;
            }

            if (result == OK) {
                array[*count] = (int)val;
                (*count)++;
                ptr = endptr;
            }
        }
    }

    return result;
}

void WriteFile(char* answer[], int count, FILE* file) {
    for (int i = 0; i < count; i++) {
        fprintf(file, i == 0 ? "%s" : " %s", answer[i]);
    }
    fprintf(file, "\n");
}