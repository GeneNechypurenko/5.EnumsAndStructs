namespace Shop;

internal class Product
{
    private string name;
    private decimal price;
    private decimal? salePrice;                       // null — акції немає (0 означало б «безкоштовно»)

    public Product(string name, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Назва товару не може бути порожньою", nameof(name));
        }
        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Ціна має бути більшою за 0");
        }
        this.name = name;
        this.price = price;                           // salePrice не присвоюємо: за замовчуванням null
    }

    public void StartSale(decimal salePrice)
    {
        if (salePrice <= 0 || salePrice >= this.price)
        {
            throw new ArgumentOutOfRangeException(nameof(salePrice), "Акційна ціна має бути від 0 до звичайної ціни");
        }
        this.salePrice = salePrice;                   // decimal → decimal? перетворюється неявно
    }

    public void EndSale() => this.salePrice = null;

    // Якщо акційна ціна є — вона, інакше звичайна
    public decimal GetPrice() => this.salePrice ?? this.price;

    public void PrintInfo()
    {
        if (this.salePrice.HasValue)
        {
            // .Value — саме число; без перевірки HasValue для null кинуло б InvalidOperationException
            Console.WriteLine($"{this.name}: {this.salePrice.Value} грн замість {this.price} грн");
        }
        else
        {
            Console.WriteLine($"{this.name}: {this.price} грн");
        }
    }
}
