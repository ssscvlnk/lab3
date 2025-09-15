// for (int i = 0, j = 0; i < 10; i++, j++) {
//   Console.WriteLine($"{i * j} ");
//}
//int sum = 0;
//for (int i = 1; i <= 10; i++) {
// sum += i;
//}
//Console.Write($"Summa - {sum}");
//int k = 10;
//do {
//Console.WriteLine(k);
//k--;
//}
//while (k > 0);
//string text = "Hello world";
//foreach (char symbol in text) {
//Console.WriteLine(symbol);
//}
//for (int i = 1; i < 10; i++) {
//for (int j = 1; j < 10; j++) {
//Console.Write($"{j * i}\t");
//}
//Console.WriteLine();
//}
//for (int i = 0; i < 10; i++) {
//if (i == 5) break;
//Console.WriteLine(i);
//}
//while (true) {
//string str = Console.ReadLine();
//if (str == "exit") break;
//Console.WriteLine(str);
//}
Console.ForegroundColor = ConsoleColor.Red;
DayOfWeek day = DayOfWeek.Понедельник;
Console.WriteLine(day);
TaskPriority priority = TaskPriority.high;
Console.WriteLine((int)priority);
switch (day) {
    case DayOfWeek.Суббота:
    case DayOfWeek.Воскресенье:
        Console.WriteLine("Выходной");
        break;
    default:
        Console.WriteLine("Будний день");
        break;
}
enum TaskPriority {
    low = 1,
    medium = 2,
    high = 3}
enum DayOfWeek { Понедельник = 1, Вторник, Среда, Четверг, Пятница, Суббота, Воскресенье }