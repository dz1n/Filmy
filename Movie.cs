public class Movie {
    public string Title;
    public int Year;
    public int Rating;
    public bool IsFinished;

    public Movie(string title, int year) {
        Title = title;
        Year = year;
        Rating = 0;       
        IsFinished = false; 
    }
}