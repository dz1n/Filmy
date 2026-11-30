public class WatchSession {
    public int Id { get; private set; }
    public Movie? Movie { get; private set; } // Ссылка на фильм
    public bool IsCompleted { get; private set; }

    public WatchSession(int id) {
        Id = id;
        Movie = null;
        IsCompleted = false;
    }

    public bool TryStart(Movie movie) {
        if (IsCompleted) return false;
        if (Movie != null) return false;
        if (movie.IsFinished) return false; // Фильм уже досмотрен

        Movie = movie;
        return true;
    }

    public bool TryFinish() {
        if (IsCompleted) return false;
        if (Movie == null) return false;
        
        Movie.MarkFinished(); // Меняем состояние оригинального фильма
        IsCompleted = true;
        return true;
    }
}