namespace Shop;

internal class Order
{
    private int number;
    private decimal total;
    private OrderStatus status;                       // одне поле замість кількох bool: isPaid, isShipped, isCancelled...

    public Order(int number, decimal total)
    {
        if (total <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(total), "Сума замовлення має бути більшою за 0");
        }
        this.number = number;
        this.total = total;
        this.status = OrderStatus.New;                // ім'я елемента — завжди через ім'я перелічування
    }

    public void Pay()
    {
        if (this.status != OrderStatus.New)
        {
            throw new InvalidOperationException($"Замовлення №{this.number} не можна оплатити: статус {this.status}");
        }
        this.status = OrderStatus.Paid;
    }

    public void Ship()
    {
        if (this.status != OrderStatus.Paid)
        {
            throw new InvalidOperationException($"Замовлення №{this.number} не можна відправити: статус {this.status}");
        }
        this.status = OrderStatus.Shipped;
    }

    public void PrintInfo()
    {
        // switch expression за перелічуванням: кожному статусу — свій текст для покупця
        string text = this.status switch
        {
            OrderStatus.New => "очікує оплати",
            OrderStatus.Paid => "оплачене, готується до відправлення",
            OrderStatus.Shipped => "у дорозі",
            OrderStatus.Delivered => "доставлене",
            OrderStatus.Cancelled => "скасоване",
            _ => this.status.ToString()               // без _ компілятор попередить: у змінній enum може бути будь-яке число
        };
        Console.WriteLine($"Замовлення №{this.number} на {this.total} грн: {text}");
    }
}
