public class FilmCollection {

    private List<Movie> _movies = new List<Movie>();
    private List<WatchSession> _sessions = new List<WatchSession>();

    public string Name { get; private set; }

    public int MovieCount {
        get { return _movies.Count; }
    }

    public FilmCollection(string name) {
        Name = name;
    }

    public bool AddMovie(Movie movie) {
        if (FindMovie(movie.Title) != null) {
            return false;
        }
        _movies.Add(movie);
        return true;
    }

    public Movie? FindMovie(string title) {
        if (string.IsNullOrWhiteSpace(title)) {
            return null;
        }

        string searchTitle = title.Trim();
        foreach (Movie movie in _movies) {
            if (string.Equals(movie.Title, searchTitle, StringComparison.OrdinalIgnoreCase)) {
                return movie;
            }
        }
        return null;
    }

    public List<Movie> GetMovies() {
        List<Movie> result = new List<Movie>();
        foreach (Movie movie in _movies) {
            result.Add(movie);
        }
        return result;
    }

    public bool AddSession(WatchSession session) {
        if (session.Status != WatchStatus.Open) {
            return false;
        }
        if (FindSession(session.Id) != null) {
            return false;
        }
        _sessions.Add(session);
        return true;
    }

    public WatchSession? FindSession(int id) {
        foreach (WatchSession session in _sessions) {
            if (session.Id == id) {
                return session;
            }
        }
        return null;
    }

    public bool IsBusy(Movie movie) {
        foreach (WatchSession session in _sessions) {
            if (session.Status == WatchStatus.Active && session.Movie == movie) {
                return true;
            }
        }
        return false;
    }

    public bool TryStartSession(int sessionId, string title) {
        WatchSession? session = FindSession(sessionId);
        if (session == null) {
            return false;
        }

        Movie? movie = FindMovie(title);
        if (movie == null) {
            return false;
        }

        if (IsBusy(movie)) {
            return false;
        }

        return session.TryStart(movie);
    }

    public bool TryFinishSession(int sessionId) {
        WatchSession? session = FindSession(sessionId);
        if (session == null) {
            return false;
        }
        return session.TryFinish();
    }

    public bool TryCancelSession(int sessionId) {
        WatchSession? session = FindSession(sessionId);
        if (session == null) {
            return false;
        }
        return session.TryCancel();
    }

    public bool TryRemoveMovie(string title) {
        Movie? movie = FindMovie(title);
        if (movie == null) {
            return false;
        }

        foreach (WatchSession session in _sessions) {
            if (session.Movie == movie) {
                return false;
            }
        }
        return _movies.Remove(movie);
    }

    public int CountByStatus(WatchStatus status) {
        int count = 0;
        foreach (WatchSession session in _sessions) {
            if (session.Status == status) {
                count++;
            }
        }
        return count;
    }

    public WatchSession? FindActiveSession(string title) {
        Movie? movie = FindMovie(title);
        if (movie == null) {
            return null;
        }

        foreach (WatchSession session in _sessions) {
            if (session.Status == WatchStatus.Active && session.Movie == movie) {
                return session;
            }
        }
        return null;
    }
}
