class Order
{
    private List<Product> _products = new List<Product>();
    private Customer _customer;

    public Order(Customer person)
    {
        _customer = person;
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }
    
    public double CalculateTotal()
    {
        double total = 0.0;
        foreach(Product product in _products)
        {
            total += product.CalculateTotal();
        }

        if (_customer.LivesInUSA())
        {
            total += 5;
        }
        else
        {
            total += 35;
        }

        return total;
    }

    public void PrintPackingLabel()
    {
        foreach(Product thingy in _products)
        {
            Console.WriteLine(thingy.GetPackingLabelInfo());
        }
    }

    public string GetShippingLabel()
    {
        return $"{_customer.GetName()} - {_customer.GetAddress()}";
    }
}