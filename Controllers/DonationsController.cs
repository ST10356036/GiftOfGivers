using Microsoft.AspNetCore.Mvc;
using GiftOfGivers.Web.Models;
using System.Collections.Generic;

namespace GiftOfGivers.Web.Controllers
{
    public class DonationsController : Controller
    {
        public IActionResult Index()
        {
            var donations = new List<Donation>
            {
                new Donation { Id = 1, DonorName = "John Doe", Amount = 500, Date = "2025-03-01" },
                new Donation { Id = 2, DonorName = "Mary Jane", Amount = 1200, Date = "2025-03-15" }
            };
            return View(donations);
        }
    }
}
