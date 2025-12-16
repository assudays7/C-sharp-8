

Date date = new Date();

Console.Write("day: ");
int day = Convert.ToInt32(Console.ReadLine());


Console.Write("month: ");
int month = Convert.ToInt32(Console.ReadLine());

Console.Write("year: ");
int year = Convert.ToInt32(Console.ReadLine());

date.SetDate(day, month, year);

int getDay = date.GetDay();
System.Console.WriteLine(getDay);

int getMonth = date.GetMonth();
System.Console.WriteLine(getMonth);

int getYear = date.GetYear();
System.Console.WriteLine(getYear);

string toString = date.ToString();
System.Console.WriteLine(toString);