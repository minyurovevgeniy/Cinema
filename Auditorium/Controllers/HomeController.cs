using AuditoriumManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Text.Json.Serialization;

namespace AuditoriumManagement.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ChooseSeat()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        public IActionResult ChooseSeat(string[] selectedSeats)
        {
            ApplicationDbContext db = new ApplicationDbContext(new DbContextOptions<ApplicationDbContext>());
            int auditoriumId = 0;
            var seats = db.Seats.Where(x => x.AuditoriumId == 9).ToList<Seat>();
            if (seats.Count>0)
            {
                auditoriumId = seats[0].AuditoriumId;
            }
            db.Seats.RemoveRange(seats);

            Seat seatToAdd;

            /*
            var room = new Auditorium();
            room.AuditoriumNumber = 1;

            room.RowsCount = 2;
            room.PlacesCount = 3;
            */

            foreach (string seat in selectedSeats)
            {
                seatToAdd = new Seat();

                seatToAdd.Row = int.Parse(seat.Split('_')[0]);
                seatToAdd.Place = int.Parse(seat.Split('_')[1]);

                seatToAdd.AuditoriumId = auditoriumId;

                db.Seats.Add(seatToAdd);
            }

            

            db.SaveChanges();

            return ChooseSeat();
        }

        [HttpGet]
        public ActionResult<Auditorium> GetSeats()
        {
            ApplicationDbContext db = new ApplicationDbContext(new DbContextOptions<ApplicationDbContext>());

            int rowsCount = db.Auditoriums.Where(a => a.Id == 9).FirstOrDefault<Auditorium>().RowsCount;
            int seatsCount = db.Auditoriums.Where(a => a.Id == 9).FirstOrDefault<Auditorium>().PlacesCount;

            List<Auditorium> auditoriums = db.Auditoriums.Where(a => a.Id == 9).ToList<Auditorium>();

            return Ok(auditoriums);
        }

        [HttpGet]
        public ActionResult<Seat> GetOccupiedSeats()
        {
            ApplicationDbContext db = new ApplicationDbContext(new DbContextOptions<ApplicationDbContext>());

            List<Seat> occipiedSeats = db.Seats.Where(a => a.AuditoriumId == 9).ToList<Seat>();

            return Ok(occipiedSeats);
        }
    }
}
