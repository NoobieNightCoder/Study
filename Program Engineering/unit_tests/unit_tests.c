#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <errno.h>
#include <limits.h>
#include "../lib/convert.h"
#include "../lib/fileTools.h"

// Создает временный файл с заданным текстом и перематывает его в начало.
// Если tmpfile() не сработал (на Windows он может требовать прав на запись в корень диска),
// используем обычный файл в текущей папке.
static FILE* make_file(const char *text) {
    FILE *f = tmpfile();
    if (!f)
        f = fopen("unit_tests_tmp.txt", "w+");
    if (!f) {
        printf("Cannot create temporary file, tests aborted\n");
        exit(2);
    }
    fputs(text, f);
    rewind(f);
    return f;
}

// Сравнивает строку из функции с ожидаемой и освобождает её. Возвращает 1, если НЕ совпало.
static int strMismatch(char *got, const char *expected) {
    int bad = (got == NULL || strcmp(got, expected) != 0);
    free(got);
    return bad;
}

int testCalcDigitSum() {
    int err_cnt = 0;

    if (calcDigitSum(0) != 0) err_cnt++;
    if (calcDigitSum(7) != 7) err_cnt++;
    if (calcDigitSum(123) != 6) err_cnt++;
    if (calcDigitSum(999) != 27) err_cnt++;
    if (calcDigitSum(INT_MAX) != 46) err_cnt++;

    printf("%s: %s\n", __func__, err_cnt ? "FAILED" : "OK");
    return err_cnt;
}

int testConvertToBin() {
    int err_cnt = 0;

    err_cnt += strMismatch(ConvertToBin(0), "0");
    err_cnt += strMismatch(ConvertToBin(1), "1");
    err_cnt += strMismatch(ConvertToBin(5), "101");
    err_cnt += strMismatch(ConvertToBin(13), "1101");
    err_cnt += strMismatch(ConvertToBin(24), "11000");
    err_cnt += strMismatch(ConvertToBin(42), "101010");
    err_cnt += strMismatch(ConvertToBin(123), "1111011");
    err_cnt += strMismatch(ConvertToBin(1024), "10000000000");                 // 11 цифр: раньше переполнялся int
    err_cnt += strMismatch(ConvertToBin(INT_MAX), "1111111111111111111111111111111"); // 31 единица

    // Отрицательные числа не допускаются
    char *neg = ConvertToBin(-1);
    if (neg != NULL) { free(neg); err_cnt++; }

    printf("%s: %s\n", __func__, err_cnt ? "FAILED" : "OK");
    return err_cnt;
}

int testReverseNum() {
    int err_cnt = 0;

    err_cnt += strMismatch(ReverseNum(0), "0");
    err_cnt += strMismatch(ReverseNum(5), "5");
    err_cnt += strMismatch(ReverseNum(12), "21");
    err_cnt += strMismatch(ReverseNum(45), "54");
    err_cnt += strMismatch(ReverseNum(123), "321");
    err_cnt += strMismatch(ReverseNum(135), "531");
    err_cnt += strMismatch(ReverseNum(320), "23");        // пример из спецификации: 0 опускается
    err_cnt += strMismatch(ReverseNum(100), "1");         // несколько нулей подряд
    err_cnt += strMismatch(ReverseNum(1999999992), "2999999991"); // результат больше INT_MAX: раньше переполнялся
    err_cnt += strMismatch(ReverseNum(INT_MAX), "7463847412");

    char *neg = ReverseNum(-1);
    if (neg != NULL) { free(neg); err_cnt++; }

    printf("%s: %s\n", __func__, err_cnt ? "FAILED" : "OK");
    return err_cnt;
}

int testConvertNums() {
    int err_cnt = 0;
    char *out[MAX_NUMBERS];

    // Примеры из спецификации: 24 -> 11000, 12 -> 21, 320 -> 23, 0 -> 0
    int in1[] = {24, 12, 320, 0};
    const char *exp1[] = {"11000", "21", "23", "0"};
    if (ConvertNums(in1, 4, out) != OK) {
        err_cnt++;
    } else {
        for (int i = 0; i < 4; i++)
            err_cnt += strMismatch(out[i], exp1[i]);
    }

    // 11 12 24 135 -> 1011 21 11000 531
    int in2[] = {11, 12, 24, 135};
    const char *exp2[] = {"1011", "21", "11000", "531"};
    if (ConvertNums(in2, 4, out) != OK) {
        err_cnt++;
    } else {
        for (int i = 0; i < 4; i++)
            err_cnt += strMismatch(out[i], exp2[i]);
    }

    // 42 45 13 -> 101010 54 1101
    int in3[] = {42, 45, 13};
    const char *exp3[] = {"101010", "54", "1101"};
    if (ConvertNums(in3, 3, out) != OK) {
        err_cnt++;
    } else {
        for (int i = 0; i < 3; i++)
            err_cnt += strMismatch(out[i], exp3[i]);
    }

    // Максимальное число (сумма цифр 46 - четная -> двоичная запись из 31 цифры)
    int in4[] = {INT_MAX};
    if (ConvertNums(in4, 1, out) != OK)
        err_cnt++;
    else
        err_cnt += strMismatch(out[0], "1111111111111111111111111111111");

    // Максимальное количество чисел
    int in5[MAX_NUMBERS] = {1, 2, 3, 4, 5, 6, 7, 8, 9, 10};
    if (ConvertNums(in5, MAX_NUMBERS, out) != OK)
        err_cnt++;
    else
        FreeNums(out, MAX_NUMBERS);

    // Некорректные параметры
    if (ConvertNums(NULL, 1, out) != INCORRECT_DATA_ERROR) err_cnt++;
    if (ConvertNums(in1, 1, NULL) != INCORRECT_DATA_ERROR) err_cnt++;
    if (ConvertNums(in1, -1, out) != INCORRECT_DATA_ERROR) err_cnt++;
    int in6[] = {5, -3};
    if (ConvertNums(in6, 2, out) != INCORRECT_DATA_ERROR) err_cnt++;

    printf("%s: %s\n", __func__, err_cnt ? "FAILED" : "OK");
    return err_cnt;
}

int testReadFile() {
    int err_cnt = 0;
    int arr[MAX_NUMBERS];
    int count;
    FILE *f;

    // Корректная строка
    f = make_file("1 22 333\n");
    if (ReadFile(f, arr, &count) != OK || count != 3 || arr[0] != 1 || arr[1] != 22 || arr[2] != 333) {
        printf("%s: FAILED (correct data)\n", __func__);
        err_cnt++;
    }
    fclose(f);

    // Число 0 - корректное
    f = make_file("0\n");
    if (ReadFile(f, arr, &count) != OK || count != 1 || arr[0] != 0) {
        printf("%s: FAILED (zero)\n", __func__);
        err_cnt++;
    }
    fclose(f);

    // Максимальное допустимое число
    f = make_file("2147483647\n");
    if (ReadFile(f, arr, &count) != OK || count != 1 || arr[0] != INT_MAX) {
        printf("%s: FAILED (INT_MAX)\n", __func__);
        err_cnt++;
    }
    fclose(f);

    // Конец файла
    f = make_file("");
    if (ReadFile(f, arr, &count) != OK || count != -1) {
        printf("%s: FAILED (end of file)\n", __func__);
        err_cnt++;
    }
    fclose(f);

    // Пустая строка и строка из одних пробелов игнорируются (count == 0)
    f = make_file("\n");
    if (ReadFile(f, arr, &count) != OK || count != 0) {
        printf("%s: FAILED (empty line)\n", __func__);
        err_cnt++;
    }
    fclose(f);

    f = make_file("   \t \n");
    if (ReadFile(f, arr, &count) != OK || count != 0) {
        printf("%s: FAILED (whitespace line)\n", __func__);
        err_cnt++;
    }
    fclose(f);

    // Несколько строк подряд: "11 12 24\n135\n"
    f = make_file("11 12 24\n135\n");
    if (ReadFile(f, arr, &count) != OK || count != 3 || arr[2] != 24 ||
        ReadFile(f, arr, &count) != OK || count != 1 || arr[0] != 135 ||
        ReadFile(f, arr, &count) != OK || count != -1) {
        printf("%s: FAILED (several lines)\n", __func__);
        err_cnt++;
    }
    fclose(f);

    // Старое значение errno не должно влиять на чтение корректного числа
    f = make_file("5\n");
    errno = ERANGE;
    if (ReadFile(f, arr, &count) != OK || count != 1 || arr[0] != 5) {
        printf("%s: FAILED (stale errno)\n", __func__);
        err_cnt++;
    }
    fclose(f);

    // Некорректные данные (из спецификации и граничные случаи)
    const char *bad[] = {
        "привет 12\n",                       // буквы
        "1 a 3\n",                           // латинские буквы
        "12.2\n",                            // дробное число
        "-24\n",                             // отрицательное
        "+7\n",                              // знак плюс
        "123abc\n",                          // мусор после числа
        "1 2 3 4 5 6 7 8 9 10 11\n",         // 11 чисел
        "1 2 3 4 5 6 7 8 9 10 11 12 13\n",   // 13 чисел (пример из спецификации)
        "2147483648\n",                      // INT_MAX + 1
        "2147483660\n",                      // пример из спецификации
        "99999999999\n"                      // сильно больше INT_MAX
    };
    for (size_t i = 0; i < sizeof(bad) / sizeof(bad[0]); i++) {
        f = make_file(bad[i]);
        if (ReadFile(f, arr, &count) != INCORRECT_DATA_ERROR) {
            printf("%s: FAILED (no error for line #%zu)\n", __func__, i);
            err_cnt++;
        }
        fclose(f);
    }

    // Граница: ровно 10 чисел
    f = make_file("1 2 3 4 5 6 7 8 9 10\n");
    if (ReadFile(f, arr, &count) != OK || count != 10 || arr[0] != 1 || arr[9] != 10) {
        printf("%s: FAILED (10 num array)\n", __func__);
        err_cnt++;
    }
    fclose(f);

    // Некорректные параметры
    if (ReadFile(NULL, arr, &count) != FILE_NOT_EXIST_ERROR) err_cnt++;
    f = make_file("1\n");
    if (ReadFile(f, NULL, &count) != INCORRECT_DATA_ERROR) err_cnt++;
    if (ReadFile(f, arr, NULL) != INCORRECT_DATA_ERROR) err_cnt++;
    fclose(f);

    printf("%s: %s\n", __func__, err_cnt ? "FAILED" : "OK");
    return err_cnt;
}

int testWriteFile() {
    int err_cnt = 0;
    char line[256];

    char *answer[] = {"1011", "21", "11000", "531"};
    FILE *f = make_file("");
    WriteFile(answer, 4, f);
    rewind(f);
    if (!fgets(line, sizeof(line), f) || strcmp(line, "1011 21 11000 531\n") != 0)
        err_cnt++;
    fclose(f);

    char *single[] = {"0"};
    f = make_file("");
    WriteFile(single, 1, f);
    rewind(f);
    if (!fgets(line, sizeof(line), f) || strcmp(line, "0\n") != 0)
        err_cnt++;
    fclose(f);

    printf("%s: %s\n", __func__, err_cnt ? "FAILED" : "OK");
    return err_cnt;
}

int testisFileEmptyOrWhitespace() {
    int err_cnt = 0;
    FILE *f;

    f = make_file("");
    if (!isFileEmptyOrWhitespace(f)) err_cnt++;
    fclose(f);

    f = make_file(" \n\t \n");
    if (!isFileEmptyOrWhitespace(f)) err_cnt++;
    fclose(f);

    f = make_file("  5 \n");
    if (isFileEmptyOrWhitespace(f)) err_cnt++;
    fclose(f);

    printf("%s: %s\n", __func__, err_cnt ? "FAILED" : "OK");
    return err_cnt;
}

int main() {
    int err_cnt = 0;

    err_cnt += testCalcDigitSum();
    err_cnt += testConvertToBin();
    err_cnt += testReverseNum();
    err_cnt += testConvertNums();
    err_cnt += testReadFile();
    err_cnt += testWriteFile();
    err_cnt += testisFileEmptyOrWhitespace();

    printf("\nTotal errors: %d\n", err_cnt);
    return err_cnt ? 1 : 0;
}
