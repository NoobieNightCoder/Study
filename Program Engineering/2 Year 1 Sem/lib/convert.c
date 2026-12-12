#include "convert.h"

#include <assert.h>
#include <stdlib.h>
#include <string.h>
#include <limits.h>

#define BIN_BUFFER_SIZE (sizeof(int) * CHAR_BIT + 1)
#define DEC_BUFFER_SIZE (sizeof(int) * 3 + 1)

static char* copyString(const char* src) {
    assert(src != NULL);

    size_t len = strlen(src);
    char* result = malloc(len + 1);

    if(result) {
        memcpy(result, src, len + 1);
    }

    return result;
}

int calcDigitSum(int num) {
    assert(num >= 0);

    int result = 0;

    while(num > 0) {
        result += num % 10;
        num /= 10;
    }

    return result;
}

char* ConvertToBin(int num) {
    if(num < 0) {
        return NULL;
    }

    char buf[BIN_BUFFER_SIZE];
    size_t pos = sizeof(buf) - 1;
    buf[pos] = '\0';

    do {
        assert(pos > 0);
        buf[--pos] = (char)('0' + num % 2);
        num /= 2;
    } while(num > 0);

    return copyString(buf + pos);
}

char* ReverseNum(int num) {
    if(num < 0) {
        return NULL;
    }

    char buf[DEC_BUFFER_SIZE];
    size_t len = 0;

    do {
        assert(len < sizeof(buf) - 1);
        buf[len++] = (char)('0' + num % 10);
        num /= 10;
    } while(num > 0);
    buf[len] = '\0';

    assert(len > 0);

    size_t start = 0;
    while(start < len - 1 && buf[start] == '0') {
        start++;
    }

    return copyString(buf + start);
}

void FreeNums(char* answer[], int count) {
    assert(count >= 0);
    assert(answer != NULL || count == 0);

    for(int i = 0; i < count; i++) {
        free(answer[i]);
        answer[i] = NULL;
    }
}

ProgrammCode ConvertNums(const int array[], int count, char* answer[]) {
    ProgrammCode code = OK;

    if(array == NULL || answer == NULL || count < 0)
        code = INCORRECT_DATA_ERROR;

    for(int i = 0; i < count && code == OK; i++) {
        if(array[i] < 0) {
            code = INCORRECT_DATA_ERROR;
        } else {
            int digitSum = calcDigitSum(array[i]);
            answer[i] = (digitSum % 2 == 0) ? ConvertToBin(array[i]) : ReverseNum(array[i]);

            if(!answer[i]) {
                code = MEMORY_ERROR;
            }
        }

        if(code != OK) {
            FreeNums(answer, i);
        }
    }

    return code;
}