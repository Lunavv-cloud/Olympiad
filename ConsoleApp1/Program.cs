var random  = new Random();

Console.Write("Введите количество продуктов: ");

var countOfProduct = Convert.ToInt64(Console.ReadLine());

List<double> priceOfProduct = new List<double>();
List<int> discountOfProduct = new List<int>{ };
List<double> priceAfterDiscountOfProduct  = new List<double> { };

for (int i = 0; i < countOfProduct; i++)
{
    priceOfProduct.Add(Convert.ToDouble(random.Next(100, 5000)));

    discountOfProduct.Add(random.Next(12, 30));
}

Console.Write("Цена продуктов: ");

foreach (var price in priceOfProduct)
{
    Console.Write(price + "руб; ");
}

Console.WriteLine();
Console.Write("Скидка: ");

foreach (var discount in discountOfProduct)
{
    Console.Write(discount + "%; ");
}

Console.WriteLine();
Console.Write("Цена после скидки: ");


for (int i = 0;i < countOfProduct;i++)
{
    priceAfterDiscountOfProduct.Add(priceOfProduct[i] * (1.0 - discountOfProduct[i] / 100.0));
}

foreach (var newPrice in priceAfterDiscountOfProduct)
{
    Console.Write(newPrice + "руб; ");
}