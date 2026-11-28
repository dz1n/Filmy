public class Movie {
    private string _title = "Без названия";

    public string Title {
        get { return _title; }
        private set {
            if (string.IsNullOrWhiteSpace(value)) {
                _title = "Без названия";
                return;
            }
            _title = value.Trim(); // Очистка от пробелов
        }
    }

    public int Year { get; private set; }
    public int Rating { get; private set; }
    public int MinutesWatched { get; private set; }
    public bool IsFinished { get; private set; }

    public Movie(string title, int year) {
        Title = title;
        
        Year = year;
        if (Year < 1888) Year = 1888; // Защита в конструкторе
        if (Year > 2100) Year = 2100;

        Rating = 0; 
        MinutesWatched = 0;
        IsFinished = false; 
    }

    public bool AddWatchTime(int minutes) {
        if (minutes <= 0 || IsFinished) return false;
        MinutesWatched += minutes;
        return true;
    }

    public bool Rate(int rating) {
        if (rating < 0 || rating > 10) return false;
        Rating = rating;
        return true;
    }

    public bool MarkFinished() {
        if (IsFinished) return false;
        IsFinished = true;
        return true;
    }

    public bool IsWatched() {
        return IsFinished;
    }
}