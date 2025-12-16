// // Praktik Task

// public class Student
// {
//     public int Id;

//     public string Name;

//     public int Age;

    

//     public double Avarage;


//     public void GetInfo()
//     {
//         Console.WriteLine ($"{Id=1} {Name}, Age:  {Age} Average Grade: {Avarage}");
//     }

//     public string GetName()
//     {
//         return Name;
//     }

//     public bool IsExcellentStudent()
//     {
//         if (Avarage > 4.0)
//         {
//             return true;
//         }

//         return false;
//     }


    


// }



//////////////////////


//Task 1

public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public string GetInfo()
    {
        return $"Title: {Title}, Author: {Author}, Year: {Year}";
    }

    public bool IsPublishedRecently()
    {
        return Year > 2010;
    }
}


