using System;

class TeacherProgram
{
    static void Main(string[] args)
    {
        // Nepali teacher object
        NepaliTeacher nt = new NepaliTeacher();
        nt.Name = "Hari Sir";
        Console.WriteLine("Name: " + nt.Name);
        nt.Teaching();
        nt.SalaryInfo();

        Console.WriteLine();

        // English teacher object
        EnglishTeacher et = new EnglishTeacher();
        et.Name = "John Sir";
        Console.WriteLine("Name: " + et.Name);
        et.Teaching();   // uses parent's Teaching()
        et.SalaryInfo();
    }
}
