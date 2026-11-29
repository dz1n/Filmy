public class FilmCollection {
    private List<Movie> _movies = new List<Movie>();
    
    public string Name { get; private set; }

    public FilmCollection(string name) {
        Name = name;
    }

    public void AddMovie(Movie movie) {
        _movies.Add(movie);
    }

    public List<Movie> GetMovies() {
        return _movies; // Пока возвращаем как есть
    }
}