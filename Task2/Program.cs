class Program
{
    static void Main(string[] args)
    {
        Car car = new Car
        {
            Brand = "Toyota",
            Speed = 120,
            Seats = 5
        };

        Motorcycle bike = new Motorcycle
        {
            Brand = "Yamaha",
            Speed = 90,
            HasBackSeat = true
        };

        // Demonstrating code reusability
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();

        bike.Start();
        bike.DisplayInfo();
        bike.Stop();
    }
}
