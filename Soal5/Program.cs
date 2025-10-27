//Soal5
//iliya alizadeh


bool isfound = false;
Console.WriteLine("please enter a number");
int input = Convert.ToInt32(Console.ReadLine());
if (IsEven(input))
{
    Console.WriteLine(Goldbach(input));
}
else
{
    Console.WriteLine(Lemoin(input));
}
    bool IsPrime(int inp)
    {
        if (inp <= 1)
        {
            return false;
        }
        int i = 2;
        while (i < inp)
        {
            if (inp % i == 0)
            {
                return false;
            }
            else
            {
                i++;
            }
        }

        return true;

    }
bool IsEven(int inp)
{
    if ((inp % 2) == 0)
    {
        return true;
    }
    else
    {
        return false;
    }
}
string Goldbach(int inp)
{
    if (input <= 2 || input % 2 != 0)
    {
        return "0";
    }
    else
    {
        int p = 2;
        bool found = false;
        while (p <= input / 2)
        {
            bool isprime = IsPrime(p);
            if (isprime == true)
            {
                int m = input - p;
                bool isprimeM = IsPrime(m);
                if (isprimeM == true)
                {
                    return $"{m} + {p} = {inp}";
                }
            }
            p++;
        }
        return "0";
    }
}
string Lemoin(int inp)
{
    bool found = false;
    if (input % 2 == 0 || IsPrime(input))
    {
        return "0";
    }
    else
    {
        int p = 2;
        int m = 2;
        for (p = 2; p < input; p++)
        {
            if (!IsPrime(p))
            {
                continue;
            }
            for (m = 2; m < input; m++)
            {
                if (!IsPrime(m))
                {
                    continue;
                }
                if (input == p + (m * m))
                {
                    found = true;
                    return ($"{input} = {p} + {m}*{m}");
                }
            }
        }
        return "0";
    }
}