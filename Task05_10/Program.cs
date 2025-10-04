//Task1
//int a = Convert.ToInt32(Console.ReadLine());
//int b = Convert.ToInt32(Console.ReadLine());
//int c = Convert.ToInt32(Console.ReadLine());
//if (a > 0 && b > 0 && c > 0)
//{
//    if (a + b > c && a + c > b && b + c > a)
//    {
//        if ((a * a) + (b * b) == (c * c) || (a * a) + (c * c) == (b * b) || (b * b) + (c * c) == (a * a))
//        {
//            Console.WriteLine("duzbucaqli ucbucaqdir");
//        }
//        else
//        {
//            Console.WriteLine("deil");
//        }
//    }
//    else
//    {
//        Console.WriteLine("terefler duzgun deil");
//    }
//}
//else
//{
//    Console.WriteLine("terefler musbet olmalidi");
//}


//Task2
//string word = Console.ReadLine();
//if (word.Length % 2 == 0)
//{
//    char herf = word[word.Length / 2 - 1];
//    char herf2 = word[word.Length / 2];
//    Console.WriteLine(herf);
//    Console.WriteLine(herf2);
//}
//else
//{
//    char ortaherf = word[word.Length / 2];
//    Console.WriteLine(ortaherf);
//}



//Task3
//using System.Runtime.InteropServices.Marshalling;

//int num = Convert.ToInt32(Console.ReadLine());
//int sonreqem = 0;
//int sum = 0;
//while (num > 0)
//{
//    sonreqem = num % 10;
//    num /= 10;
//    int count = 0;
//    if(sonreqem!=1)
//    {
//        for (int i = 2; i * i <= sonreqem; i++)
//        {
//            if (sonreqem % i == 0)
//            {
//                count++;
//                break;
//            }

//        }
//        if (count == 0)
//        {
//            sum += sonreqem;
//        }
//    }

//}
//Console.WriteLine(sum);





//Task4
//int x = Convert.ToInt32(Console.ReadLine());
//int y = Convert.ToInt32(Console.ReadLine());
//int max = 0;
//if (x > y)
//{
//    for (int i = 0; i < x; i++)
//    {
//        if (i % y == 0)
//        {
//            if (i > max)
//            {
//                max = i;
//            }
//        }
//    }
//    Console.WriteLine(max);
//}
//else
//    Console.WriteLine(-1);
