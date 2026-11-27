public class Movie {
    public string Title;
    public int Year;
    public int Rating;
    public int MinutesWatched; // Новое поле
    public bool IsFinished;

    public Movie(string title, int year) {
        Title = title;
        Year = year;
        Rating = 0; 
        MinutesWatched = 0;
        IsFinished = false; 
    }

    public bool AddWatchTime(int minutes) {
        if (minutes <= 0) {
            return false; // Отклоняем недопустимое действие
        }
        MinutesWatched += minutes;
        return true;
    }

    public bool Rate(int rating) {
        if (rating < 0 || rating > 10) {
            return false;
        }
        Rating = rating;
        return true;
    }

    public bool IsWatched() {
        return IsFinished;
    }
}