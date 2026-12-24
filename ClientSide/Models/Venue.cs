namespace ClientSide.Models
{
    // Площадка
    public class Venue : Entity
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Timezone { get; set; }
        public string Phone { get; set; }
        public string Status { get; set; }
    }
}
