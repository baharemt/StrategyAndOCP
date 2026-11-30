
var strategies = new IDiscountService[]
{
    new RegularDiscountService(),
    new PremiumDiscountService(),
    new VIPDiscountService()
};

var discountService = new DiscountService(
    strategies,
    new UnknownDiscountService());

var orders = new[]
{
    new Order(1000m, "Regular"),
    new Order(1000m, "Premium"),
    new Order(1000m, "VIP"),
    new Order(1000m, "Bronze")
};

foreach (var order in orders)
{
    var discount = discountService.CalculateDiscount(order);

    Console.WriteLine($"{order.CustomerType}: {discount}");

    //Console.WriteLine(
    //    $"{order.CustomerType}: {service.CalculateDiscount(order)}");
}

public record Order(decimal Amount, string CustomerType);

//public class DiscountService
//{
//    public decimal CalculateDiscount(Order order)
//    {
//        if (order.CustomerType == "Regular")
//            return order.Amount * 0.05m;

//        if (order.CustomerType == "Premium")
//            return order.Amount * 0.10m;

//        if (order.CustomerType == "VIP")
//            return order.Amount * 0.20m;

//        return 0m;
//    }
//}

public class DiscountService
{
    private readonly IReadOnlyCollection<IDiscountService> _strategies;
    private readonly IDiscountService _defaultStrategy;

    public DiscountService(
        IEnumerable<IDiscountService> strategies,
        IDiscountService defaultStrategy)
    {
        _strategies = strategies.ToArray();
        _defaultStrategy = defaultStrategy;
    }

    public decimal CalculateDiscount(Order order)
    {
        var discountService = _strategies.FirstOrDefault(x => x.CustomerType.Equals(order.CustomerType, StringComparison.OrdinalIgnoreCase)) 
            ?? _defaultStrategy;
        return discountService.CalculateDiscount(order);
    }
}

public interface IDiscountService
{
    decimal CalculateDiscount(Order order);
    public string CustomerType { get; }
}

public class RegularDiscountService : IDiscountService
{
    public string CustomerType => "Regular";

    public decimal CalculateDiscount(Order order)
    {
        return order.Amount * 0.05m;
    }
}

public class PremiumDiscountService : IDiscountService
{
    public string CustomerType => "Premium";
    public decimal CalculateDiscount(Order order)
    {
        return order.Amount * 0.10m;
    }
}

public class VIPDiscountService : IDiscountService
{
    public string CustomerType => "VIP";
    public decimal CalculateDiscount(Order order)
    {
        return order.Amount * 0.20m;
    }
}

public class UnknownDiscountService : IDiscountService
{
    public string CustomerType => "Unknown";
    public decimal CalculateDiscount(Order order)
    {
        return 0;
    }
}