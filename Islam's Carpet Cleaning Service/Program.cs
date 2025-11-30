Console.WriteLine("Islam's Carpet Cleaning Service.");
Console.WriteLine("Estimate for carpet cleaning service.");
Console.Write("Number of small carpets:");
int snumber = Convert.ToInt32(Console.ReadLine());
Console.Write("Number of large carpets:");
int lnumber = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Price per small room:" + 25+ "$");
Console.WriteLine("Price per large room:" + 35 +"$");
int Psmall = 25; 
int Plarge = 35;
double cost = (snumber * Psmall) + (Plarge * lnumber);
double tax = cost * 0.06;
Console.WriteLine("Cost : " + (snumber * Psmall + Plarge *lnumber )+"$");
Console.WriteLine("Tax: " + (cost * 0.06)+ "$");
Console.WriteLine("===============================");
Console.WriteLine("Total estimate:" + (cost + tax) + "$");
Console.WriteLine("This estimate is valid for 30 days");







