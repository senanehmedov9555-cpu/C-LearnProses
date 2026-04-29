#region Conditions
//int a = 19;
//int b = 19;
//if (a > b)
//{
//    Console.WriteLine(a);
//}
//else if (a < b)
//{
//    Console.WriteLine(b);
//}
//else 
//{
//    Console.WriteLine(10);
//}

//int a = 15;
//int b = 16;
//switch (a)
//{
//    case 15:
//        Console.WriteLine(a);
//        break;
//    case 16:
//        Console.WriteLine(b);
//        break;
//    default:
//        Console.WriteLine(5);
//        break;
//}
#endregion

#region loops
//int a = 12;
//int b = 19;
//do
//{

//    Console.WriteLine("s");
//    a++;
//}
//while (a != b);
//Console.ReadLine();

//int a = 12;
//int b = 19;
//while (a != b) 
//{
//    Console.WriteLine("s");
//    a++;
//}

#endregion

#region Methods
//using System.Numerics;
//int a = 0;
//int b = 9;
//Console.WriteLine(Sum(5, 6));
//int total = a + b;
//Print(total);

//int Sum(int a, int b)
//{

//    return a + b;
//}
//void Print(int total)
//{ Console.WriteLine(total); 
//}
//string ProductName = "Alma";
//double ProductPrice = 1.7;
//double ProductWeight = 5;
//string ProductCity = "Quba";
//string ProductNameP = "Pomidor";
//double ProductPriceP = 3.5;
//double ProductWeightP = 2.5;
//string ProductCityP = "Göyçay";
//double TotalP = TotalCost(Discount(ProductPriceP, 10), ProductWeightP);
//double Total = TotalCost(Discount(ProductPrice, 40), ProductWeight);

//Print(ProductNameP, Discount(ProductPriceP, 10), ProductWeightP, TotalP, ProductCityP);
//Print(ProductName, Discount(ProductPrice, 40), ProductWeight, Total, ProductCity);

//void Print(string Name, double Price, double Weight, double Total, string City)
//{
//    Console.WriteLine(Name + " " + City + " " + Price + " " + Weight + " " + Total);
//}

//double TotalCost(double Price, double Weight)
//{
//    return Price * Weight;
//}
//double Discount(double Price, int Discount)
//{
//    return (Price - (Price * Discount / 100));
//}
#endregion

#region Values and References
//int[] nums1 = [1, 2, 3, 4 , 5];
//int[] nums2 = nums1;
//nums2[0] = 9;
//Console.WriteLine(nums1[0]);
//Console.WriteLine($"nums2={nums2[0]}");

//int[] nums1 = [1, 9, 0, 5];
//Console.WriteLine(nums1[3]);
//ChangeNum(nums1);
//Console.WriteLine(nums1[3]);

//void ChangeNum (int[] nums1)
//{
//    nums1[3] = 7;
//    Console.WriteLine(nums1[3]);

//}
int[] nums = { 1, 2, 1 ,4,5,6,7,8};
int[] newnums = new int[nums.Length + 5];
nums.CopyTo(newnums, 5);
foreach (int i in newnums)
{
    Console.WriteLine(i);
}
#endregion

Console.ReadLine();

