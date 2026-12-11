namespace Shop;

internal class ReturnRequest
{
    // Рівень 1
    private string productName;
    private decimal price;
    private ReturnReason reason;
    private int daysSincePurchase;

    // Рівень 2
    //  4. (Рівень 2) Чому manualRefund має тип decimal?, а не decimal, де 0 означав би «менеджер суму не змінював»?
    private decimal? manualRefund;                    // null — менеджер суму не змінював

    // Рівень 1
    public ReturnRequest(string productName, decimal price, ReturnReason reason, int daysSincePurchase)
    {
        this.productName = productName;
        this.price = price;
        this.reason = reason;
        this.daysSincePurchase = daysSincePurchase;
    }

    public decimal GetRefund()
    {
        // Товар, який просто не підійшов, приймають лише протягом 14 днів
        if (this.reason == ReturnReason.ChangedMind && this.daysSincePurchase > 14)
        {
            return 0;
        }
        return this.reason switch
        {
            ReturnReason.Defective => this.price,
            ReturnReason.WrongItem => this.price + 70,                // магазин помилився — компенсує доставку
            ReturnReason.ChangedMind => this.price,
            //  3. Навіщо в switch expression гілка _, якщо всі три причини вже перелічені?
            _ => throw new InvalidOperationException("Невідома причина повернення")
        };
    }

    // Рівень 2
    public void SetManualRefund(decimal amount)
    {
        if (amount < 0 || amount > this.price)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), $"Сума має бути від 0 до {this.price} грн");
        }
        this.manualRefund = amount;
    }

    //  5. (Рівень 2) Звідки GetFinalRefund бере суму, якщо менеджер нічого не встановлював?
    public decimal GetFinalRefund() => this.manualRefund ?? this.GetRefund();

    public void PrintInfo()
    {
        //  2. Чому PrintInfo виводить причину словом WrongItem, а не числом?
        Console.Write($"{this.productName}, причина {this.reason}, {this.daysSincePurchase} дн. — " +
                      $"до повернення {this.GetFinalRefund()} грн");
        if (this.manualRefund is not null)
        {
            Console.Write(" (змінено менеджером)");
        }
        Console.WriteLine();
    }
}
