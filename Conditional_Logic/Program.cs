
using System.ComponentModel.Design;
using System.Security.Cryptography.X509Certificates;

// ------- Enum --------------------
public enum Status
{
    delived,
    shipped,
    progress
}
/*
Console.WriteLine("Enter your average");
double average = double.Parse(Console.ReadLine());

if (average > 90) {
    Console.WriteLine("Admitted - Merit scholarship eligible");
}
else if (average >= 75) {
    Console.WriteLine("Admitted- Standard entry. congratulation");
}

else if (average >= 60) {
    Console.WriteLine("Conditional Admission- Standard entry. congratulation");
}
else { Console.WriteLine("Not admitted"); }
*/

/*
Console.WriteLine("Enter a day number: [1 - 7] ");
int day = int.Parse(Console.ReadLine());
switch (day)
{
    case 1:
        Console.WriteLine("Monday");
        break;
    case 2:
        Console.WriteLine("Tuesday");
        break;

    case 3:
        Console.WriteLine("Wednesday");
        break;
    case 4:
        Console.WriteLine("Thrusday");
        break;
    case 5:
        Console.WriteLine("Friday");
        break;

    default:
        Console.WriteLine("It's Weekend");
        break;
}
*/

//  ======= switch expression ======

Console.WriteLine("Enter a day number: [1 - 7] ");
int day = int.Parse(Console.ReadLine());

string name = day switch
{
    1 => "Monday",
    2 => "Tuesday",
    3 => "Wednesday",
    4 => "Thursday",
    5 => "Friday",
    6 or 7 => "Weekend",

    _ => "Enter  valid number "


};
Console.WriteLine($"Today is {name}");

// ------- Enum --------

//  ============ Type Parttern =====
Object value = 45;

object dataType = value switch
{
    int i => $"Integer: {i}",
    string s => $"String: {s}",
    bool b => $"Boolean: {b}",
    null => "Null value",
    _ => $"Unknown type:{value.GetType().Name}"
};
Console.WriteLine($"vaus is a  {dataType}");


//============  relational pattern =========

int temp = 28;
if (temp is > 30)
    Console.WriteLine($"warmning");
else if (temp is >= 20 and <= 30) ;
Console.WriteLine($"Confortable");

//============  Array  =========


int[] arr = {10,20,30,40,50};
Console.WriteLine($"the first elemen i {arr[0]}");

