namespace Shop;

// readonly struct: усі поля readonly, значення не змінюється після створення — так пишуть більшість структур
internal readonly struct Dimensions
{
    private readonly int length;                      // см
    private readonly int width;
    private readonly int height;

    public Dimensions(int length, int width, int height)
    {
        if (length <= 0 || width <= 0 || height <= 0)
        {
            throw new ArgumentException("Розміри посилки мають бути більшими за 0");
        }
        this.length = length;
        this.width = width;
        this.height = height;
    }

    // Об'ємна вага, кг: так перевізники рахують легкі, але великі посилки — довжина × ширина × висота / 4000
    public decimal GetVolumetricWeight() => this.length * this.width * this.height / 4000m;

    public void PrintInfo() =>
        Console.WriteLine($"Посилка {this.length}×{this.width}×{this.height} см, об'ємна вага {this.GetVolumetricWeight()} кг");
}
