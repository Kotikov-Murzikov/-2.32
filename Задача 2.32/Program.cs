
Console.Write("Введите стоимость монитора: ");
double x = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите стоимость системного блока: ");
double y = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите стоимость клавиатуры: ");
double s = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите стоимость мыши: ");
double i = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите количество купленных компьютеров: ");
double q = Convert.ToDouble(Console.ReadLine());

double g;
g = (x + y + s + i) * q;
double r = Math.Round(g, 2);

Console.WriteLine($"Стоимость всей покупки равна: {r}");