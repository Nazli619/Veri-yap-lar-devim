#include <stdio.h>

void ozelSirala(int arr[], int n)
{
   
    for (int i = 0; i < n - 1; i++)
    {
        int min = i;
        for (int j = i + 1; j < n; j++)
            if (arr[j] < arr[min]) min = j;
        int temp = arr[min];
        arr[min] = arr[i];
        arr[i] = temp;
    }

    int sonuc[n];
    int sol = 0, sag = n - 1, k = 0;

    while (sol <= sag)
    {
        if (sag >= sol) sonuc[k++] = arr[sag--]; 
        if (sol <= sag) sonuc[k++] = arr[sol++]; 
    }

    for (int i = 0; i < n; i++) printf("%d ", sonuc[i]);
}

int main()
{
    int dizi[] = { 60, 80, 3, 9, 57, 11 };
    ozelSirala(dizi, 6);
    return 0;
}