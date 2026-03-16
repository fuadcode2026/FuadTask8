using System;

class Program
{
    static void Main()
    {
        // 1. Hazır numbers array-i yazriq
        int[] numbers = [1, 2, 3];

        Console.WriteLine("elave olunmazdan evvelki ededimiz: " + string.Join(", ", numbers));

        // 2. Metodu çağıraq 

        ArrayResize(ref numbers, 4, 5, 6, 7);

        Console.WriteLine("elave olundugdan sonraki ededimiz " + string.Join(", ", numbers));
    }

    // Taskda telebb olunan metod
    public static void ArrayResize(ref int[] numbers, params int[] additionalNumbers)
    {
        // elave edilcelk reqem yoxdursa metodu dayandir, metodu dayandır
        if (additionalNumbers == null || additionalNumbers.Length == 0) //
        {
            return;
        }

        // Mövcud array-in ec]vvelki uzunlugunu yadda saxlayiriq
        int oldLength = numbers.Length;

        // 
        Array.Resize(ref numbers, oldLength + additionalNumbers.Length);

        // 2-ci parametr ilə gelen ededleri numbers array-inin sonuna elave edirik
        for (int i = 0; i < additionalNumbers.Length; i++)
        {
            numbers[oldLength + i] = additionalNumbers[i];
        }
    }
}
