
Console.Write("Введите n: ");
int n = int.Parse(Console.ReadLine());

int m = 0, g = 9;
int t = n;
while (t > 0)
{
    int d = t % 10;
    if (d > m) m = d;
    if (d < g) g = d;
    t /= 10;
}
Console.WriteLine($"{(m + g) % 2 == 0}");

//Console.WriteLine(b / a);
//+Console.WriteLine($"{RR(n)}");
/*for (int i = a; i >= b; i--)
{
    Console.WriteLine($"{Math.Sqrt(i)}");
}

/*int j = 100;
while (j >= 80)
{
    Console.WriteLine(j);
    j--;
}

int k = 100;
do
{
    Console.WriteLine(k);
    k--;
} while (k >= 80);
}
/*else
{
Console.WriteLine("uu");
}*/

/*if (g)
{
    bool w = true;
    foreach (int d in divisors)
    {
        if (d != n)
        {
            if (!w) Console.Write(" + ");
            Console.Write(d);
            w = false;
        }
    }
    Console.WriteLine();
}
else
{
    Console.WriteLine($"{p}");
}

/*if (y == 11)
{
    r = "Валет";
}
else if (y == 12)
{
    r = "Дама";
}
else if (y == 13)
{
    r = "Король";
}
else if (y == 14)
{
    r = "Туз";
}
else
{
    r = "0";
}

/*if (a < b & a < c)
{
    a = a;
}
else if (b < a & b < c)
{
    a = b;
}
else if (c < a & c < b)
{
    a = c;
}*/

/*if ((a < b & a > c) || (a < c & a > b))
{
    a = a;
}
else if ((b > a & b < c) || (b < a & b > c))
{
    a = b;
}
else if ((c > a & c < b) || (c < a & c > b))
{
    a = c;
}*/

/*if ((d < e & d > f) || (d < f & d > e))
{
    b = d;
}
else if ((e > d & e < f) || (e < d & e > f))
{
    b = e;
}
else if ((f > d & f < e) || (f < d & f > e))
{
    b = f;
}*/

//double min = (a + b) / 6;
//Console.WriteLine($"{r}, {e}.");

/*if (a < min)
{
    Console.WriteLine($"min = {a}.");
}
else
{
    Console.WriteLine($".");
}

Console.WriteLine($"{max}.");
Console.WriteLine($"{r}.");*/
