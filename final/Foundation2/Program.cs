using System;

class Program
{
    static void Main(string[] args)
    {
        // Call the methods to get the packing label, the shipping label, and the total price of the order, and display the results
        // of these methods.
        Product myProduct = new Product("Office Chair", "123", 10.0, 1);
        Product myProduct2 = new Product("Fish Tank", "FT-84", 50.0, 2);
        Product myProduct3 = new Product("Halloween mask", "Spook-12", 6.50, 5);
        Product myProduct4 = new Product("Pencils", "P3NC1L", 1.25, 12);
        Product myProduct5 = new Product("Flamethrower", "T18GQ", 260.0, 1);
        Product myProduct6 = new Product("Catnip", "PX-14-V", 25.95, 8);

        Address philAddress = new Address("85 Wallace St", "Gotham City", "New Jersey", "USA");
        Address jimmyAddress = new Address("End of the Rd", "Velo City", "Winchestertonfieldville", "Berlin");

        Customer phil = new Customer("Phil", philAddress);
        Customer jimmy = new Customer("Jimmy", jimmyAddress);
        Order theOrder = new Order(phil);
        Order theCoolerOrder = new Order(jimmy);
        
        theOrder.AddProduct(myProduct);
        theOrder.AddProduct(myProduct2);
        theOrder.AddProduct(myProduct3);
        theCoolerOrder.AddProduct(myProduct4);
        theCoolerOrder.AddProduct(myProduct5);
        theCoolerOrder.AddProduct(myProduct6);

        Console.Clear();
        Console.WriteLine("---- ORDER #1");
        theOrder.PrintPackingLabel();
        Console.WriteLine(theOrder.GetShippingLabel());
        Console.WriteLine($"TOTAL: ${theOrder.CalculateTotal()}");
        Console.WriteLine();
        Console.WriteLine("---- ORDER #2");
        theCoolerOrder.PrintPackingLabel();
        Console.WriteLine(theCoolerOrder.GetShippingLabel());
        Console.WriteLine($"TOTAL: ${theCoolerOrder.CalculateTotal()}");
    }
}