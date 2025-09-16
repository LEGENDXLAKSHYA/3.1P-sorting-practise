int[] arr = new int[10];
int n = arr.Length;
bool swapped;

for (int i = 0; i < n - 1; i++)
{
    swapped = false;
    for (int j = 0; j < n - 1 - i; j++)
    {
        if (arr[j] > arr[j + 1])
        {
            int temp = arr[j+1];
            arr[j + 1] = arr[j];
            arr[j] = temp;
            swapped = true;
        }
        if (swapped == false)
            break;
    }    
    
}