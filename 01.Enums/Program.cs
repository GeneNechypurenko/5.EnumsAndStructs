/*
    ======================================================================================================================================
                                                             ПЕРЕЛІЧУВАННЯ (ENUM)
    ======================================================================================================================================

                                                            ЩО ТАКЕ ПЕРЕЛІЧУВАННЯ

    Перелічування (enum) — тип з фіксованим набором іменованих значень: статус замовлення, спосіб доставки, категорія товару.
    Замість «магічних» чисел (status = 2) і рядків (status = "shipped") код працює з іменами (OrderStatus.Shipped): помилку
    в імені знаходить компілятор, а VS підказує всі можливі значення. Одне поле enum замінює кілька bool-прапорців.

    --------------------------------------------------------------------------------------------------------------------------------------

                                                                ЯК ПРАЦЮЄ ENUM

    Кожне ім'я — це ціле число: перше — 0, далі по порядку. До елемента звертаються через ім'я перелічування: OrderStatus.Paid.
    ToString() повертає ім'я елемента, тому Console.WriteLine виводить Paid. Число отримують явним приведенням (int).
    Рядок перетворюють на елемент через Enum.TryParse — так само, як int.TryParse: результат записується в out-змінну.

    ======================================================================================================================================
*/

using Shop;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

// ===== Змінна перелічування =====
OrderStatus status = OrderStatus.Paid;
Console.WriteLine(status);                            // Paid — ToString() повертає ім'я елемента
Console.WriteLine((int)status);                       // 1 — число лише через явне приведення
if (status == OrderStatus.Paid)
{
    Console.WriteLine("Можна відправляти");
}

// ===== Перелічування в класі =====
Order order = new Order(5, 1200);
order.PrintInfo();                                    // очікує оплати
try
{
    order.Ship();                                     // ще не оплачене — InvalidOperationException
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);                    // ... не можна відправити: статус New
}
order.Pay();
order.Ship();
order.PrintInfo();                                    // у дорозі

// ===== Enum.TryParse =====
//Console.Write("Новий статус (New, Paid, Shipped, Delivered, Cancelled): ");
Console.Write($"Новий статус: {string.Join(" ", Enum.GetNames<OrderStatus>())}");

// Як int.TryParse: true / false — чи вдалося, а сам статус — в out-змінну; true посередині — не зважати на регістр
if (Enum.TryParse(Console.ReadLine(), ignoreCase: false, out OrderStatus newStatus))
{
    Console.WriteLine($"Ви обрали статус {newStatus}");
}
else
{
    Console.WriteLine("Такого статусу немає");
}

/*
    ======================================================================================================================================
                                                     ІНСАЙТИ / ЛАЙФХАКИ / BEST PRACTICES
    ======================================================================================================================================

    1. Порівняння з C++: enum у C# поводиться як enum class — імена лише через тип (OrderStatus.Paid, а не Paid), неявного
       перетворення в int немає. Новим є те, що ToString() дає ім'я елемента.

    2. У switch expression за enum компілятор просить гілку _, навіть якщо всі імена перелічено: у змінній enum може опинитися
       будь-яке число (Enum.TryParse пропустить і введене «7»). Тому гілка _ зазвичай кидає виняток.

    3. Коли класів багато, їх розкладають по папках проєкту, і VS для класу в папці Orders генерує namespace Shop.Orders;
       — вкладений простір імен.


    ======================================================================================================================================
                                                                   ПРАКТИКА
    ======================================================================================================================================

    Завдання 1 «Спосіб доставки»:
    1. Додайте файл DeliveryMethod.cs з namespace Shop; і перелічуванням DeliveryMethod: Pickup, NovaPoshta, Courier.
    2. Додайте файл Shipment.cs з класом Shipment і приватними полями int orderNumber, DeliveryMethod method. Конструктор
       Shipment(int orderNumber, DeliveryMethod method).
    3. Метод decimal GetCost() — switch expression: Pickup — 0, NovaPoshta — 70, Courier — 150, гілка _ кидає
       InvalidOperationException «Невідомий спосіб доставки».
    4. Метод void PrintInfo() — «Замовлення №7: Courier, доставка 150 грн».
    5. У Program.cs створіть три відправлення — №7 (Courier), №8 (NovaPoshta), №9 (Pickup) — і для кожного викличте PrintInfo.

    Завдання 2 «Звернення в підтримку»:
    1. Додайте перелічування TicketPriority: Low, Normal, High.
    2. Додайте клас Ticket з приватними полями int number, TicketPriority priority і конструктором з двома параметрами.
    3. Метод int GetResponseHours() — switch expression: Low — 48, Normal — 24, High — 4, гілка _ кидає InvalidOperationException.
    4. Метод void PrintInfo() — «Звернення №12 (High): відповідь протягом 4 год».
    5. У Program.cs створіть три звернення з різним пріоритетом і виведіть інформацію про кожне.

    Завдання 3 «Категорії товарів»:
    1. Додайте перелічування Category: Laptops, Phones, Accessories.
    2. Додайте клас Product з приватними полями string name, decimal price, Category category. Конструктор з трьома параметрами,
       метод Category GetCategory() тілом-виразом і метод void PrintInfo() — «Мишка: 600 грн».
    3. У Program.cs створіть масив з п'яти товарів різних категорій.
    4. Через foreach виведіть лише аксесуари: product.GetCategory() == Category.Accessories.

*/
