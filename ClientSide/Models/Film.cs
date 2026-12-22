namespace ClientSide.Models
{
    public class Film : Entity
    {
        public string Title  { get; set; }
        public int DurationMinutes { get; set; }
        public int ReleaseYear { get; set; }
        public string Description { get; set; }
        public string PosterPath { get; set; }
        public int AgeRating { get; set; }
    }
}
