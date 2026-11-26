// ================== ЛИЧНЫЙ ПРОЕКТ (Лаба 1) ==================
Movie realsteel = new Movie("Живая сталь", 2011);
Movie matrix = new Movie("Матрица", 1999);
Movie oneone = new Movie("1+1", 2011);

Console.WriteLine(">>> Фильмы <<<");
Console.WriteLine($"Название: {realsteel.Title}, Год: {realsteel.Year}, Рейтинг: {realsteel.Rating}, Просмотрен: {realsteel.IsFinished}");
Console.WriteLine($"Название: {matrix.Title}, Год: {matrix.Year}, Рейтинг: {matrix.Rating}, Просмотрен: {matrix.IsFinished}");
Console.WriteLine($"Название: {oneone.Title}, Год: {oneone.Year}, Рейтинг: {oneone.Rating}, Просмотрен: {oneone.IsFinished}");
