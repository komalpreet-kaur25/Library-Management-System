using System;

class LibraryProject {
    static void Main() {
        string studentName = "Komalpreet Kaur";
        string bookName = "C# Sikhan Wali Book";
        DateTime issue_date = DateTime.Today;
        DateTime return_date = issue_date.AddDays(20);
        
        int days_kept = (return_date - issue_date).Days;
        int fine = 0;
        
        if(days_kept > 14) {
            fine = (days_kept - 14) * 5;
        }
        
        Console.WriteLine("=== Library System ===");
        Console.WriteLine("Student: " + studentName);
        Console.WriteLine("Book: " + bookName);
        Console.WriteLine("Issue Date: " + issue_date.ToString("dd-MM-yyyy"));
        Console.WriteLine("Return Date: " + return_date.ToString("dd-MM-yyyy"));
        Console.WriteLine("Total Days: " + days_kept);
        Console.WriteLine("Fine: Rs " + fine);
        Console.WriteLine("Main C# developer haan 💪");
    }
}
