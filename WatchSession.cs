public class WatchSession {
    public int Id { get; private set; }
    public Movie? Movie { get; private set; }
    public WatchStatus Status { get; private set; }

    public WatchSession(int id) {
        Id = id;
        Movie = null;
        Status = WatchStatus.Open;
    }

    public bool TryStart(Movie movie) {
        if (Status != WatchStatus.Open) return false;
        if (movie.IsFinished) return false; 

        Movie = movie;
        Status = WatchStatus.Active;
        return true;
    }

    public bool TryFinish() {
        if (Status != WatchStatus.Active) return false;
        if (Movie == null) return false;
        if (Movie.MinutesWatched <= 0) return false; // Нельзя завершить пустой сеанс
        
        Movie.MarkFinished();
        Status = WatchStatus.Finished;
        return true;
    }
     public bool TryCancel() {
        if (Status != WatchStatus.Open && Status != WatchStatus.Active) {
            return false;
        }

        Status = WatchStatus.Cancelled;
        return true;
        }
    } 