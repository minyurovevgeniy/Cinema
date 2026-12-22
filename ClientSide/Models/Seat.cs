using Microsoft.EntityFrameworkCore;

namespace ClientSide.Models
{
    public class Seat : Entity
    {
        public int AuditoriumId { get; set; }
        public Auditorium Auditorium { get; set; }
        public int Row {  get; set; }
        public int Place {  get; set; }
    }    
}