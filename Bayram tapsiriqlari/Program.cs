#region tapsiriq 1 
//for (int r = 0; r <= 16; r++ )     
//{
//    int g = 32- 2 * r;
//    Console.WriteLine($"{r} dovsanlar , {g} qazlar ");  
//}
#endregion


#region tapsiriq 2
//Console.Write("Ededi daxil edin: ");
//int eded = int.Parse(Console.ReadLine());

//int reqem = eded;
//int cem = 1;

//while (eded > 0)
//{
//    int qaliq = eded % 10;
//    cem = cem * qaliq;
//    eded = eded / 10;
//}
//Console.WriteLine($"{reqem} reqemlerin cemi = {cem}");  
#endregion



#region tapsiriq 3
//Console.Write("qiymeti daxil edin : "); 
//int qiymet = int.Parse(Console.ReadLine());


//int qepik = qiymet % 100;
//int manat = qiymet / 100;
//Console.WriteLine($"{manat} manat , {qepik} qepik");
#endregion



#region tapsiriq 4
//Console.Write("eded daxil edin: ");
//int eded = int.Parse(Console.ReadLine());
//int sifir = 0;
//while (eded > 0)
//{
//    int qaliq = eded % 10;
//    if (qaliq == 0)
//    {
//        sifir++;
//    }
//    eded = eded / 10;
//}
//Console.WriteLine($"ededde {sifir} dene sifir var");
#endregion


#region tapsiriq 5
//Console.Write("5 reqemli eded daxil edin: ");
//int eded = int.Parse(Console.ReadLine());

//int birincihisse = eded / 1000;
//int ikincihisse = eded % 100;
//int ortahisse = birincihisse + ikincihisse;
//int ortasiz = birincihisse * 100 + ikincihisse;
//Console.WriteLine($"{ortasiz} ");
#endregion


#region tapsiriq 6
//Console.Write("A ededi daxil edin: ");
//int a = int.Parse(Console.ReadLine());
//Console.Write("B ededi daxil edin: ");
//int b = int.Parse(Console.ReadLine());


//for (int i = a; i <= b; i++)
//{
//int axirinci = i % 10;
//    Console.WriteLine(axirinci);
//}
#endregion




#region tapsiriq 7
//Console.Write("eded daxil edin: "); 
//int eded = int.Parse(Console.ReadLine());
//int max = 0;
//int min = 9;

//while (eded > 0)
//{
//    int ededsayi = eded % 10;
//    if (ededsayi > max)
//    {
//        max = ededsayi;
//    }
//    if (ededsayi < min)
//    {
//        min = ededsayi;
//    }
//    eded = eded / 10;
//}
//Console.WriteLine($"max = {max} , min = {min} ");
#endregion




#region tapsiriq 8
 //Console.Write("Nomreni daxil edin: ");
 //string nomre = Console.ReadLine().Trim(); 

 //       int result = 0;   
 //       int i = 0;       

 //       while (i < nomre.Length)
 //       {
 //           char c = nomre[i]; 
 //           if (c == '0' || c == '1') 
 //           {
 //               int digit = c - '0';  
 //               result = result * 2 + digit; 
 //           }
 //           else
 //           {
 //               Console.WriteLine("duzgun deyil");
 //               return; 
 //           }

 //           i++; 
 //       }

 //       Console.WriteLine(result);


#endregion