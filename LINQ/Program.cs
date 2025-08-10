//LINQ stands for language integrated query it has 13 categories it overload on 40 methods SQL=>DQL to view the data # functions
//Linq syntax has 2 which are fluent syntax anf query syntax
//call linq as static method class بجيب منه data type of local
using LINQ;

List<int> Numbers = new List<int>() { 1,2,3,4,5,6,7,8,9,10};
var OddNumbers = Enumerable.Where(Numbers, X => X % 2 == 1);
foreach(var number in OddNumbers)
{
    Console.WriteLine(number);
}
//Call Linq as extension method
var OddNumber = Enumerable.Where(Numbers, X => X % 2 == 1);
foreach(var number in OddNumber)
{
    Console.WriteLine(number);
}
//Query Syntax
var OddNumbers1 = from N in Numbers
                  where N % 2 == 1
                  select N;
//LINQ Execution Ways
//1:Deffered Execution
//2:Immediate Execution
//1:Example on deffered execution
List<int> Numbers1 = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
var Oddnumbers = Enumerable.Where(Numbers1, X => X % 2 == 1); // 1 3 5 7 9 where is a deffered execution late
Numbers.AddRange(new int[] { 11, 12, 13, 14, 15 });
foreach(var item in OddNumbers)
{
    Console.WriteLine(item);
}
//2:Immediate execution
List<int> Numbers2 = new List<int>() { 11,12,13,14,15,16,17,18,19,20};
var Oddnumbers3 = Enumerable.Where(Numbers2, X => X % 2 == 1).ToList(); //immediate casting عطلت مفعول ال where
Numbers2.AddRange(new int[] { 20, 21, 22, 23, 24, 25 });
foreach(var item in Oddnumbers3)
{
    Console.WriteLine(item);
}
//
Console.WriteLine(ListGenerator.ProductsList[0]);
//Assignment first question LINQ - Restriction Operators

var Result = ListGenerator.ProductsList.Where(X => X.UnitsInStock == 0);
foreach(var item in Result)
{
    Console.WriteLine(item);
}
Console.WriteLine("--------------------");
//Query Syntax

var Result1 = from P in ListGenerator.ProductsList
             where P.UnitsInStock == 0
             select P;
foreach(var item in Result1)
{
    Console.WriteLine(item);
}
Console.WriteLine("--------------------");
//2:
var Result2 = ListGenerator.ProductsList.Where(X => X.UnitsInStock > 0 && X.Category == "Meat/Poultry");
foreach(var item in Result2)
{
    Console.WriteLine(item);
}
Console.WriteLine("----------------------------");
//Query syntax
var Result4 = from P in ListGenerator.ProductsList
              where P.UnitsInStock > 0 && P.Category == "Meat/Poultry"
              select P;
 foreach(var item in Result4)
{
    Console.WriteLine(item);
}
//2:Assignment number 2 question
var Result5 = ListGenerator.ProductsList.Where(X => X.UnitsInStock > 0 && X.UnitPrice > 3);
foreach (var item in Result5) {
    Console.WriteLine(item);
}
//Query syntax
var Result6 = from P in ListGenerator.ProductsList
              where P.UnitsInStock > 0 && P.UnitPrice > 3
              select P;
foreach(var item in Result6)
{
    Console.WriteLine(item);
}
//Question 3 assignment
var Stock = ListGenerator.ProductsList.Where(X => X.ProductName.Length < X.ProductID);
foreach(var item in Stock)
{
    Console.WriteLine(item);
}
//Query syntax
var Stock1 = from P in ListGenerator.ProductsList
             where P.ProductName.Length < P.ProductID
             select P;
foreach(var item in Stock1)
{
    Console.WriteLine(item);
}
//