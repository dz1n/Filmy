Movie realsteel = new Movie("Живая сталь", 2011);

Console.WriteLine($"До просмотра: {realsteel.MinutesWatched} мин.");

realsteel.AddWatchTime(120); 
realsteel.AddWatchTime(-10);  
realsteel.Rate(8);            
realsteel.Rate(11);           

Console.WriteLine($"После просмотра: {realsteel.MinutesWatched} мин., Рейтинг: {realsteel.Rating}");
Console.WriteLine($"Фильм просмотрен полностью: {realsteel.IsWatched()}");
Movie empty = new Movie("   ", 1800);
Console.WriteLine($"Очищенное имя: [{realsteel.Title}]");
Console.WriteLine($"Пустое имя: [{empty.Title}], год: {empty.Year}");

Movie matrix = new Movie("Матрица", 1999);
Movie oneone = new Movie("1+1", 2011);

Console.WriteLine(">>> Фильмы <<<");
Console.WriteLine($"Название: {realsteel.Title}, Год: {realsteel.Year}, Рейтинг: {realsteel.Rating}, Просмотрен: {realsteel.IsFinished}");
Console.WriteLine($"Название: {matrix.Title}, Год: {matrix.Year}, Рейтинг: {matrix.Rating}, Просмотрен: {matrix.IsFinished}");
Console.WriteLine($"Название: {oneone.Title}, Год: {oneone.Year}, Рейтинг: {oneone.Rating}, Просмотрен: {oneone.IsFinished}");

FilmCollection collection = new FilmCollection("Моя коллекция");
collection.AddMovie(new Movie("Живая сталь", 2011));
collection.AddMovie(new Movie("Матрица", 1999));

List<Movie> movies = collection.GetMovies();
Console.WriteLine($">>> {collection.Name} <<<");

foreach (Movie movie in movies) {
    Console.WriteLine($"Фильм: {movie.Title} ({movie.Year})");
}

Console.WriteLine($"Добавлен дубликат: {collection.AddMovie(new Movie("ЖИВАЯ СТАЛЬ", 2011))}");
Console.WriteLine($"Всего фильмов: {collection.MovieCount}");

Movie? found = collection.FindMovie("  матрица ");
if (found != null) {
    Console.WriteLine($"Найден фильм: {found.Title}");
} else {
    Console.WriteLine("Фильм не найден");
}

WatchSession session = new WatchSession(1);

Console.WriteLine($"Назначен фильм: {session.TryStart(realsteel)}");
realsteel.AddWatchTime(120);
Console.WriteLine($"Сеанс завершен: {session.TryFinish()}");
Console.WriteLine($"Повторное завершение: {session.TryFinish()}"); 

Console.WriteLine($"Фильм досмотрен: {realsteel.IsFinished}"); 


collection.AddMovie(new Movie("realsteel", 2011));
collection.AddSession(new WatchSession(1));
collection.AddSession(new WatchSession(2));

Console.WriteLine($"Старт сеанса 1 (Живая сталь): {collection.TryStartSession(1, "Живая сталь")}"); 
Console.WriteLine($"Старт сеанса 2 (Живая сталь): {collection.TryStartSession(2, "Живая сталь")}"); 