using Microsoft.AspNetCore.Mvc;
using GiftOfGivers.Web.Models;
using System.Collections.Generic;

namespace GiftOfGivers.Web.Controllers
{
    public class DisasterReportsController : Controller
    {
        public IActionResult Index()
        {
            var disasters = new List<Disaster>
            {
                new Disaster { Id = 1, Title = "Floods in Durban", Date = "March 2025", Description = "Heavy rains caused flooding in Durban." },
                new Disaster { Id = 2, Title = "Fire in Cape Town", Date = "February 2025", Description = "Wildfire damaged several homes." }
            };
            return View(disasters);
        }
    }
}
