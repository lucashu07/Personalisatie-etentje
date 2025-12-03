using Microsoft.AspNetCore.Mvc;
using Personalisatie_etentje.Models;
using Personalisatie_etentje.Data;
using System.Text.Json;

namespace Personalisatie_etentje.Controllers
{
    public class ReservationController : Controller
    {

        private readonly AppDbContext _context;
        private readonly ILogger<ReservationController> _logger;

        public ReservationController(AppDbContext context, ILogger<ReservationController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult CuisineSelect()
        {
            return View("~/Views/Reservation/CuisineSelect.cshtml");
        }

        [HttpPost]
        public IActionResult CustomizeDiner(DinerOption model)
        {
            return View("~/Views/Reservation/CustomizeDiner.cshtml", model);
        }

        [HttpPost]
        public IActionResult AddToOverview(DinerOption diner)
        {

            var overview = GetOverviewFromSession();
            overview.Add(diner);
            HttpContext.Session.SetString("Overview", JsonSerializer.Serialize(overview));

            _context.DinerOptions.Add(diner);
            _context.SaveChanges();

            return RedirectToAction("Overview");
        }

        public IActionResult Overview()
        {
            var overview = GetOverviewFromSession();
            return View("~/Views/Reservation/Overview.cshtml", overview);
        }


        [HttpPost]
        public IActionResult RemoveFromOverview(Guid id)
        {
            var overview = GetOverviewFromSession();
            var item = overview.FirstOrDefault(d => d.Id == id);
            if (item != null)
            {
                overview.Remove(item);
                HttpContext.Session.SetString("Overview", JsonSerializer.Serialize(overview));
            }
            return RedirectToAction("Overview");
        }

        private List<DinerOption> GetOverviewFromSession()
        {
            var json = HttpContext.Session.GetString("Overview");
            return string.IsNullOrEmpty(json) ? new List<DinerOption>() : JsonSerializer.Deserialize<List<DinerOption>>(json)!;
        }

        public IActionResult FinalizeReservation()
        {
            var overview = GetOverviewFromSession();
            return View("~/Views/Reservation/FinalizeReservation.cshtml", overview);
        }
    }
}
