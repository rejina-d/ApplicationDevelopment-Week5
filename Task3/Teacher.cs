public class Teacher
{
    public string Name { get; set; } = "";

    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English");
    }

    // This method cannot be overridden simply because it is NOT virtual.
    public void SalaryInfo()
    {
        Console.WriteLine("Salary is confidential.");
    }
}
