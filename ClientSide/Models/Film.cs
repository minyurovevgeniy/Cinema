namespace ClientSide.Models
{
    public class Film: Entity
    {
        public string Title;
        public ushort DurationMinutes;
        public ushort ReleaseYear;
        public string Description;
        public string PosterPath;
        public ushort AgeRating;
    }
}
