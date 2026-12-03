Console.Write("Zadejte počet čísel: ");
    
    int length;
    while (!int.TryParse(Console.ReadLine(), out length) || length <= 0)
    {
        Console.WriteLine("Neplatný vstup. Zadejte prosím kladné celé číslo.");
        Console.Write("Zadejte počet čísel: ");
    }

    Console.Write("Zadejte minimální hodnotu: ");

    int min;
    while (!int.TryParse(Console.ReadLine(), out min))
    {
        Console.WriteLine("Neplatný vstup. Zadejte prosím celé číslo.");
        Console.Write("Zadejte minimální hodnotu: ");
    }

    Console.Write("Zadejte maximální hodnotu: ");

    int max;
    while (!int.TryParse(Console.ReadLine(), out max) || max <= min)
    {
        Console.WriteLine("Neplatný vstup. Zadejte prosím celé číslo větší než minimální hodnota.");
        Console.Write("Zadejte maximální hodnotu: ");
    }

    int [] numbers = new int[length];
    Random random = new Random();

    for (int i = 0; i < length; i++)
    {
        numbers[i] = random.Next(min, max + 1);

    }


    for (int i = 0; i < length; i++)
    {
        Console.Write(numbers[i] + " ");
    }

    int maxValue = numbers[0];
    int positionOfMaxValue = 0;
    int minValue = numbers[0];
    int positionOfMinValue = 0;

    for (int i = 1; i < length; i++)
    {
        if (numbers[i] > maxValue)
        {
            maxValue = numbers[i];
            positionOfMaxValue = i;
            
        }

         if (numbers[i] < minValue)
        {
            minValue = numbers[i];
            positionOfMinValue = i;
            
        }
    }
    Console.WriteLine("Maximální hodnota: " + maxValue + "  na pozici: " + positionOfMaxValue + ".");
    Console.WriteLine("Minimální hodnota: " + minValue + "  na pozici: " + positionOfMinValue + ".");

   if (maxValue == 0)
    {
        Console.WriteLine($"Binární hodnota čísla ({maxValue}): 0");
    }else if (maxValue < 0)
    {
        Console.WriteLine($"Číslo je záporné (nebudeme převádět) ({maxValue}):)");
    }
    else
    {

        int tempMaxValue = maxValue;
        int[] remainders = new int[32];
        int count = 0;

        for (int i = 0; tempMaxValue > 0; i++)
        {
            remainders[i] = tempMaxValue % 2;
            tempMaxValue /= 2;
            count++;
        }   

        for (int i = count - 1; i >= 0; i--)
        {
            Console.Write(remainders[i]);
        }

    }