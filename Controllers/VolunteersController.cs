using Microsoft.AspNetCore.Mvc;
using GiftOfGivers.Web.Models;
using System.Collections.Generic;

namespace GiftOfGivers.Web.Controllers
{
    public class VolunteersController : Controller
    {
        public IActionResult Index()
        {
            var volunteers = new List<Volunteer>
            {
                new Volunteer { Id = 1, Name = "Alice", Role = "Medic" },
                new Volunteer { Id = 2, Name = "Bob", Role = "Logistics" }
            };
            return View(volunteers);
        }
    }
}
