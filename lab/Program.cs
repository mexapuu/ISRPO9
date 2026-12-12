
Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);

yaroslav.Health = 75;

Console.WriteLine(">>> Герой 1 <<<");
Console.WriteLine($"Имя: {yaroslav.Name}");
Console.WriteLine($"Здоровье: {yaroslav.Health}");
Console.WriteLine($"Уровень: {yaroslav.Level}");
Console.WriteLine($"Опыт: {yaroslav.Experience}");

Console.WriteLine();

Console.WriteLine(">>> Герой 2 <<<");
Console.WriteLine($"Имя: {anastasia.Name}");
Console.WriteLine($"Здоровье: {anastasia.Health}");
Console.WriteLine($"Уровень: {anastasia.Level}");
Console.WriteLine($"Опыт: {anastasia.Experience}");

Console.WriteLine();

Console.WriteLine(">>> Герой 3 <<<");
Console.WriteLine($"Имя: {artem.Name}");
Console.WriteLine($"Здоровье: {artem.Health}");
Console.WriteLine($"Уровень: {artem.Level}");
Console.WriteLine($"Опыт: {artem.Experience}");

Console.WriteLine("");


Book book1 = new Book("Преступление и наказание", "Ф. М. Достоевский", 1866, 672);
Book book2 = new Book("Мастер и Маргарита", "М. А. Булгаков", 1967, 480);
Book book3 = new Book("Гарри Поттер и философский камень", "Дж. К. Роулинг", 1997, 432);

Console.WriteLine(">>> Книга 1 <<<");
Console.WriteLine($"Название: {book1.Title}");
Console.WriteLine($"Автор: {book1.Author}");
Console.WriteLine($"Год издания: {book1.Year}");
Console.WriteLine($"Количество страниц: {book1.Pages}");
Console.WriteLine($"Доступна в библиотеке: {book1.IsAvailable}");

Console.WriteLine();

Console.WriteLine(">>> Книга 2 <<<");
Console.WriteLine($"Название: {book2.Title}");
Console.WriteLine($"Автор: {book2.Author}");
Console.WriteLine($"Год издания: {book2.Year}");
Console.WriteLine($"Количество страниц: {book2.Pages}");
Console.WriteLine($"Доступна в библиотеке: {book2.IsAvailable}");

Console.WriteLine();

Console.WriteLine(">>> Книга 3 <<<");
Console.WriteLine($"Название: {book3.Title}");
Console.WriteLine($"Автор: {book3.Author}");
Console.WriteLine($"Год издания: {book3.Year}");
Console.WriteLine($"Количество страниц: {book3.Pages}");
Console.WriteLine($"Доступна в библиотеке: {book3.IsAvailable}");