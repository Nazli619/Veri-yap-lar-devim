#include <stdio.h>
#include <stdlib.h>
#include <time.h>

using Microsoft.VisualBasic.Devices;

void insertionSort(int arr[], int n)
{
    int i, key, j;
    for (i = 1; i < n; i++)
    {
        key = arr[i];
        j = i - 1;
        while (j >= 0 && arr[j] > key)
        {
            arr[j + 1] = arr[j];
            j = j - 1;
        }
        arr[j + 1] = key;
    }
}

void selectionSort(int arr[], int n)
{
    int i, j, min_idx, temp;
    for (i = 0; i < n - 1; i++)
    {
        min_idx = i;
        for (j = i + 1; j < n; j++)
            if (arr[j] < arr[min_idx])
                min_idx = j;
        temp = arr[min_idx];
        arr[min_idx] = arr[i];
        arr[i] = temp;
    }
}

int main()
{
    int dizi1[500], dizi2[500];
    srand(time(NULL));

    for (int i = 0; i < 500; i++)
    {
        dizi1[i] = rand() % 1001;
        dizi2[i] = dizi1[i]; // İki algoritma için aynı diziyi kopyalıyoruz
    }

    clock_t start, end;

    start = clock();
    insertionSort(dizi1, 500);
    end = clock();
    printf("Insertion Sort suresi: %f saniye\n", (double)(end - start) / CLOCKS_PER_SEC);

    start = clock();
    selectionSort(dizi2, 500);
    end = clock();
    printf("Selection Sort suresi: %f saniye\n", (double)(end - start) / CLOCKS_PER_SEC);

    return 0;
}