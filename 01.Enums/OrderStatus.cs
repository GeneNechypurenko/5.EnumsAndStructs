namespace Shop;

// Перелічування — окремий тип, тому, як і клас, лежить в окремому файлі з таким самим ім'ям
internal enum OrderStatus
{
    New,                                              // 0
    Paid,                                             // 1
    Shipped,                                          // 2
    Delivered,                                        // 3
    Cancelled                                         // 4
}
