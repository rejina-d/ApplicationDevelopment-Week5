using System;

class Program
{
    static void Main(string[] args)
    {
        ElectronicsStore store = new ElectronicsStore();

        Laptop laptop = new Laptop("Dell", 75000);
        Smartphone mobile = new Smartphone("Samsung", 45000);

        store.AddDevice(laptop);
        store.AddDevice(mobile);

        store.ShowAllDeviceDetails();
    }
}
