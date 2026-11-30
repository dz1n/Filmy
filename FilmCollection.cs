public class FilmCollection {
    private List<Movie> _movies = new List<Movie>();
    
    public string Name { get; private set; }
    
    // Вычисляемое свойство
    public int MovieCount { 
        get { return _movies.Count; } 
    }

    public FilmCollection(string name) {
        Name = name;
    }

    // Отказ при дубликате (без учета регистра и пробелов)
    public bool AddMovie(Movie movie) {
        if (FindMovie(movie.Title) != null) return false;
        _movies.Add(movie);
        return true;
    }

    // Поиск, может вернуть null
    public Movie? FindMovie(string title) {
        if (string.IsNullOrWhiteSpace(title)) return null;
        
        string searchTitle = title.Trim();
        foreach (Movie movie in _movies) {
            if (string.Equals(movie.Title, searchTitle, StringComparison.OrdinalIgnoreCase)) {
                return movie;
            }
        }
        return null;
    }

    // Копия списка для безопасности
    public List<Movie> GetMovies() {
        List<Movie> result = new List<Movie>();
        foreach (Movie movie in _movies) {
            result.Add(movie);
        }
        return result;
    }
}