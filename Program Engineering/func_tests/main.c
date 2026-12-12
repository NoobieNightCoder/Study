#include <stdio.h>

#include "../lib/fileTools.h"
#include "../lib/convert.h"
#include "../lib/settings.h"

int main() {
    ProgrammCode code = OK;

    FILE* inputFile = fopen(readFileName, "r");

    if(!inputFile) {
        printf("Error: File does not exist");
        code = FILE_NOT_EXIST_ERROR;
    }

    if(code == OK && isFileEmptyOrWhitespace(inputFile)) {
        printf("Error: File is Empty.");
        code = EMPTY_FILE_ERROR;
    }

    if(code == OK) {
        FILE* outputFile = fopen(writeFileName, "w");

        if(!outputFile) {
            printf("Error opening/creating output file\n");
            code = FILE_NOT_EXIST_ERROR;
        }
        int array[MAX_NUMBERS];
        int count = 0;
        while(count != -1 && code == OK) {
            code = ReadFile(inputFile, array, &count);
            if(code == OK && count != -1) {
                if (count == 0)
                    continue;

                char* answer[MAX_NUMBERS];
                code = ConvertNums(array, count, answer);

                if(code == OK) {
                    WriteFile(answer, count, outputFile);
                    FreeNums(answer, count);
                }
            }
        }

        if(outputFile)
            fclose(outputFile);
    }

    if(code == INCORRECT_DATA_ERROR) {
        printf("Error: Incorrect data.");
    } else if(code == MEMORY_ERROR) {
        printf("Error: Not enough memory.");
    } else if(code == OK) {
        printf("Program ended successfuly.");
    }

    if(inputFile)
        fclose(inputFile);

    return code;
}