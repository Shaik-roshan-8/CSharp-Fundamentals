using System;
using System.Collections.Generic;
using System.Security.Cryptography;

class Customer
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string City { get; set; }
}

class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public double Price { get; set; }
}

class OrderLine
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public DateTime Date { get; set; }
    public List<OrderLine> Lines { get; set; } = new List<OrderLine>();
}

 class Program
{
    static List<Customer> customers = new List<Customer>();
    static List<Product> products = new List<Product>();
    static List<Order> orders = new List<Order>();
    static int nextOrderId = 1;

    static void AddOrder(int customerId, DateTime date, params (int productId, int quantity)[] items)
    {
        Order order = new Order
        {
            Id = nextOrderId++,
            CustomerId = customerId,
            Date = date
        };

        foreach (var item in items)
        {
            order.Lines.Add(new OrderLine
            {
                ProductId = item.productId,
                Quantity = item.quantity
            });
        }

        orders.Add(order);
    }
    static double OrderTotal(Order o)
    {
        return o.Lines.Sum(l => l.Quantity * products.First(p => p.Id == l.ProductId).Price);
    }

    static void Main()
    {
        // Customers
        customers.Add(new Customer { Id = 1, Name = "Asha", City = "Hyderabad" });
        customers.Add(new Customer { Id = 2, Name = "Ravi", City = "Hyderabad" });
        customers.Add(new Customer { Id = 3, Name = "Meena", City = "Hyderabad" });
        customers.Add(new Customer { Id = 4, Name = "Kiran", City = "Mumbai" });
        customers.Add(new Customer { Id = 5, Name = "Divya", City = "Mumbai" });
        customers.Add(new Customer { Id = 6, Name = "Farhan", City = "Mumbai" });
        customers.Add(new Customer { Id = 7, Name = "Sunil", City = "Delhi" });
        customers.Add(new Customer { Id = 8, Name = "Neha", City = "Delhi" });
        customers.Add(new Customer { Id = 9, Name = "Arjun", City = "Chennai" });
        customers.Add(new Customer { Id = 10, Name = "Lakshmi", City = "Chennai" });
        customers.Add(new Customer { Id = 11, Name = "Rohan", City = "Pune" });
        customers.Add(new Customer { Id = 12, Name = "Tara", City = "Pune" });

        // Products
        products.Add(new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 60000 });
        products.Add(new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 30000 });
        products.Add(new Product { Id = 3, Name = "Headphones", Category = "Electronics", Price = 3000 });
        products.Add(new Product { Id = 4, Name = "Pen", Category = "Stationery", Price = 10 });
        products.Add(new Product { Id = 5, Name = "Notebook", Category = "Stationery", Price = 50 });
        products.Add(new Product { Id = 6, Name = "Stapler", Category = "Stationery", Price = 120 });
        products.Add(new Product { Id = 7, Name = "Coffee", Category = "Grocery", Price = 400 });
        products.Add(new Product { Id = 8, Name = "Tea", Category = "Grocery", Price = 250 });

        // Asha (1): 6 orders, includes the biggest one
        AddOrder(1, new DateTime(2026, 9, 3), (4, 10), (5, 2));
        AddOrder(1, new DateTime(2026, 9, 20), (7, 2));
        AddOrder(1, new DateTime(2026, 10, 8), (3, 1));
        AddOrder(1, new DateTime(2026, 10, 25), (1, 3));
        AddOrder(1, new DateTime(2026, 11, 12), (8, 3));
        AddOrder(1, new DateTime(2026, 11, 27), (5, 4));

        // Ravi (2): 4 orders
        AddOrder(2, new DateTime(2026, 9, 5), (2, 1));
        AddOrder(2, new DateTime(2026, 10, 2), (4, 5), (5, 5));
        AddOrder(2, new DateTime(2026, 11, 3), (7, 1), (8, 1));
        AddOrder(2, new DateTime(2026, 11, 20), (3, 2));

        // Meena (3): 4 orders
        AddOrder(3, new DateTime(2026, 9, 12), (1, 1));
        AddOrder(3, new DateTime(2026, 10, 10), (5, 3));
        AddOrder(3, new DateTime(2026, 10, 30), (7, 2));
        AddOrder(3, new DateTime(2026, 11, 15), (4, 10));

        // Kiran (4): exactly 3 orders
        AddOrder(4, new DateTime(2026, 9, 18), (3, 1));
        AddOrder(4, new DateTime(2026, 10, 15), (8, 2));
        AddOrder(4, new DateTime(2026, 11, 8), (5, 2));

        // Divya (5) and Farhan (6): 1 order each
        AddOrder(5, new DateTime(2026, 10, 5), (2, 1));
        AddOrder(6, new DateTime(2026, 11, 1), (7, 1), (4, 3));

        // The other six customers: 2 orders each
        AddOrder(7, new DateTime(2026, 9, 25), (5, 2));
        AddOrder(7, new DateTime(2026, 11, 5), (1, 1));
        AddOrder(8, new DateTime(2026, 10, 12), (7, 1));
        AddOrder(8, new DateTime(2026, 11, 18), (3, 1), (8, 1));
        AddOrder(9, new DateTime(2026, 9, 9), (4, 6));
        AddOrder(9, new DateTime(2026, 10, 22), (2, 1));
        AddOrder(10, new DateTime(2026, 10, 18), (8, 4));
        AddOrder(10, new DateTime(2026, 11, 22), (5, 1));
        AddOrder(11, new DateTime(2026, 9, 28), (3, 2));
        AddOrder(11, new DateTime(2026, 11, 10), (7, 3));
        AddOrder(12, new DateTime(2026, 10, 28), (4, 2), (5, 1));
        AddOrder(12, new DateTime(2026, 11, 25), (2, 1));

        Console.WriteLine($"Customers: {customers.Count}, Products: {products.Count}, Orders: {orders.Count}.");

        var orderInfo = orders.Join(customers,
            o => o.CustomerId,
            c => c.Id,
            (o, c) => new
            {
                OrderId = o.Id,
                CustomerName = c.Name,
                City = c.City,
                Date = o.Date,
                Total = OrderTotal(o)

            }).ToList();

        var allLines = orders.SelectMany(o => o.Lines).ToList();

        // 1st query 
        // first group all cities sum the total of cities and arrange them
        var revenueByCity = orderInfo.
            GroupBy(x => x.City)
            .Select(g => new
            {
                city = g.Key,
                revenue = g.Sum(x => x.Total)
            }).OrderByDescending(r => r.revenue).ToList();

        Console.WriteLine("\nRevenue by city");
        Console.WriteLine($"{"City",-12} {"Revenue",14} ");
        Console.WriteLine(new string('-', 26));
        foreach( var r in revenueByCity)
        {
            Console.WriteLine($"{r.city,-12} generated {r.revenue,-14} ");
        };

        // 2nd query top 5 units sold
        // group by product id sum the total quantity of each product  , order in descending , select top 5 

        var topProducts = allLines
            .GroupBy(l => l.ProductId)
            .Select(g => new
            {
                productId = g.Key, units = g.Sum(l => l.Quantity),
            }).Join(products, u => u.productId,
            p => p.Id,
            (u, p) => new
            {
                Name = p.Name, Units = u.units
            })
            .OrderByDescending(x => x.Units)
            .Take(5)
            .ToList();

        Console.WriteLine("\nTop 5 products sold");
        Console.WriteLine($"{"Product",-14}{"Units",8}");
        Console.WriteLine(new string('-', 22));
        foreach (var t in topProducts)
            Console.WriteLine($"{t.Name,-14}{t.Units,8}");

        //3rd query 
        //Customer who ordered more then 3 times
        // group by customers , filter using count of groups 

        var frequentCustomers = orders
            .GroupBy(o => o.CustomerId)
            .Where(g => g.Count() > 3)
            .Join(customers,
            g => g.Key,
            c => c.Id,
            (g, c) => new
            {
                Name = c.Name,
                OrderCount = g.Count()
            })
            .OrderByDescending(x => x.OrderCount)
            .ToList();


        Console.WriteLine("\nCustomers with more than 3 orders");
        Console.WriteLine($"{"Customer",-12}{"Orders",8}");
        Console.WriteLine(new string('-', 20));
        foreach (var f in frequentCustomers)
            Console.WriteLine($"{f.Name,-12}{f.OrderCount,8}");


        // the average order  value per month
        // group by year + month , because only month gives you the pile of every year .

        var avgByMonth = orderInfo
            .GroupBy(x => new
            {
                x.Date.Year,
                x.Date.Month
            })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                AverageOrderValue = g.Average(x => x.Total)
            })
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToList();

        Console.WriteLine("\nAverage order value per month");
        Console.WriteLine($"{"Month",-10}{"Average",16}");
        Console.WriteLine(new string('-', 26));
        foreach (var m in avgByMonth)
        {
            string month = $"{m.Year}-{m.Month:00}";
            Console.WriteLine($"{month,-10}{m.AverageOrderValue,16:F2}");
        }


        //Products never ordered
        // creating a list and storing distinct product ids which are ordered and then checking does the id exist 

        var orderedProductIds = allLines
            .Select(l => l.ProductId)
            .Distinct()
            .ToList();

        var neverOrdered = products
            .Where(p => !orderedProductIds.Contains(p.Id)) 
            .ToList();

        Console.WriteLine("\nProducts never ordered");
        Console.WriteLine($"{"Product",-14}");
        Console.WriteLine(new string('-', 14));
        foreach (var p in neverOrdered)
            Console.WriteLine($"{p.Name,-14}");

        //the single highest-value order with its customer name
        // groupby customer name , sumup total , arrange ,== this works for most spent customer 
        // to get highest value order we just look for max order 

        var biggestOrder = orderInfo
            .OrderByDescending(x => x.Total)
            .First();

        Console.WriteLine("\nHighest-value order");
        Console.WriteLine($"{"Order",-8}{"Customer",-12}{"Total",12}");
        Console.WriteLine(new string('-', 32));
        Console.WriteLine($"{biggestOrder.OrderId,-8}{biggestOrder.CustomerName,-12}{biggestOrder.Total,12:F2}");


        //revenue split by product category with percentages of the total.
        //Grouping by category , summing the total revenue and finding percentage

        var grandTotal = orderInfo.Sum(x=> x.Total);
        
        var revenueByCategory = allLines
            .Join(products,
            l => l.ProductId,
            p => p.Id,
            (l,p) => new
            {
                Category = p.Category , LineTotal = l.Quantity * p.Price
            })
            .GroupBy(x => x.Category)
            .Select(g => new
            {
                Category = g.Key,
                Revenue = g.Sum(x => x.LineTotal),
                Percent = g.Sum(x => x.LineTotal) / grandTotal * 100 
            })
            .OrderByDescending(x => x.Revenue)
            .ToList();

        Console.WriteLine("\nRevenue by category");
        Console.WriteLine($"{"Category",-14}{"Revenue",14}{"Percent",10}");
        Console.WriteLine(new string('-', 38));
        foreach (var c in revenueByCategory)
        {
            string pct = $"{c.Percent:F2}%";
            Console.WriteLine($"{c.Category,-14}{c.Revenue,14:F2}{pct,10}");
        }

        // 3rd question
        int pageSize = 10;
        int pageNumber = 2;

        var page = orderInfo
            .OrderBy(x => x.OrderId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        Console.WriteLine($"\nOrders - page {pageNumber}");
        foreach (var o in page)
            Console.WriteLine($"Order {o.OrderId} | {o.CustomerName} | {o.Date:yyyy-MM-dd} | {o.Total}");

        //method syntax and query syntax 

        var frequentMethod = orders
            .GroupBy(o => o.CustomerId)
            .Where(g => g.Count() > 3)
            .Join(customers,
            g => g.Key,
            c => c.Id,
            (g, c) => new
            {
                Name = c.Name,
                OrderCount = g.Count()
            })
            .OrderByDescending(x => x.OrderCount) 
            .ToList();

        // query syntax

        var frequentQuery = (
            from  o in orders
            group o by o.CustomerId into g
            where g.Count() > 3 
            join c in customers on g.Key equals c.Id
            orderby g.Count() descending
            select new
            {
                Name = c.Name,
                OrderCount = g.Count()
            })
            .ToList();
    

        // here the query syntax is more readable because it looks like a sentence and also the syntax for join is clean to read and with
        //method syntax there is the chances of confusing like which letter belongs to which list .

                
    }
}