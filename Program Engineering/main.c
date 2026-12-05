#include <stdio.h>
#include <stdlib.h>
#include <ctype.h>
#include <math.h>
#include <limits.h>

#define MAX_NUMBERS 10
#define LINE_BUFFER_SIZE 1024

const char* readFileName = "input.txt";
const char* writeFileName = "output.txt";

typedef enum {
    OK,
    FILE_NOT_EXIST_ERROR,
    EMPTY_FILE_ERROR,
    INCORRECT_DATA_ERROR
} ProgrammCode;

int isEmptyOrWhitespace(FILE* file) {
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

int calcDigitSum(int num) {
    int result = 0;

    while(num > 0) {
        result += num % 10;
        num /= 10;
    }

    return result;
}

ProgrammCode ReadFile(FILE* file, int array[MAX_NUMBERS], int* count) {
    char line[LINE_BUFFER_SIZE];
    *count = 0;

    if (fgets(line, sizeof(line), file) == NULL) {
        *count = -1;
        return OK;
    }

    char *ptr = line;
    char *endptr;

    while (*ptr != '\0') {
        while (isspace((unsigned char)*ptr)) {
            ptr++;
        }
        if (*ptr == '\0') {
            break;
        }

        // Проверка 1: разрешены только цифры (отсеивает буквы, спецсимволы и знаки '-' или '+')
        if (!isdigit((unsigned char)*ptr)) {
            return INCORRECT_DATA_ERROR;
        }

        // Проверка 2: лимит количества чисел в строке
        if (*count >= MAX_NUMBERS) {
            return INCORRECT_DATA_ERROR;
        }

        long val = strtol(ptr, &endptr, 10);

        // Проверка 3: сразу после числа должен идти пробел или конец строки (отсеивает "123abc")
        if (!isspace((unsigned char)*endptr) && *endptr != '\0') {
            return INCORRECT_DATA_ERROR;
        }

        // Проверка 4: выход за пределы типа int (или переполнение long)
        if (errno == ERANGE || val > INT_MAX) {
            return INCORRECT_DATA_ERROR;
        }

        array[*count] = (int)val;
        (*count)++;
        ptr = endptr;
    }

    return OK;
}

int ConvertToBin(int num) {
    int result = 0;

    for(int i = 0; num > 0; i++) {
        result += pow(10, i) * (num % 2);
        num /= 2;
    }

    return result;
}

int ReverseNum(int num) {
    int result = 0;

    while(num > 0) {
        result = result * 10 + (num % 10);
        num /= 10;
    }

    return result;
}

void ConvertNums(int array[MAX_NUMBERS], int count, int answer[MAX_NUMBERS]) {
    for(int i = 0; i < count; i++) {
        int digitSum = calcDigitSum(array[i]);
        if(digitSum % 2 == 0) {
            answer[i] = ConvertToBin(array[i]);
        } else {
            answer[i] = ReverseNum(array[i]);
        }
    }
}

void WriteFile(int answer[MAX_NUMBERS], int count, FILE* file) {
    for (int i = 0; i < count; i++) {
        fprintf(file, "%d ", answer[i]);
    }
    fprintf(file, "\n");
}

int main() {
    ProgrammCode code = OK;

    printf("Test: %d\n", ConvertToBin(24));
    FILE* inputFile = fopen(readFileName, "r");

    if(!inputFile) {
        printf("Error: File does not exist");
        code = FILE_NOT_EXIST_ERROR;
    }

    if(code == OK && isEmptyOrWhitespace(inputFile)) {
        printf("Error: File is Empty.");
        code = EMPTY_FILE_ERROR;
    }

    printf("File has been read. Converting...\n");

    if(code == OK) {
        FILE* outputFile = fopen(writeFileName, "w");

        if(!outputFile) {
            printf("Error opening/creating output file\n");
            code == FILE_NOT_EXIST_ERROR;
        }
        int array[MAX_NUMBERS];
        int count = 0;
        while(count != -1 && code == OK) {
            code = ReadFile(inputFile, array, &count);
            if(code == OK && count != -1) {
                if (count == 0)
                    continue;

                int answer[MAX_NUMBERS];
                ConvertNums(array, count, answer);

                WriteFile(answer, count, outputFile);
            }
        }

        fclose(outputFile);
    }

    if(code == INCORRECT_DATA_ERROR) {
        printf("Error: Incorrect data.");
    } else if(code == OK) {
        printf("Program ended successfuly.");
    }

    fclose(inputFile);

    return code;
}