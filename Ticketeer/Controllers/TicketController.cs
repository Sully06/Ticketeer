using Microsoft.AspNetCore.Mvc;
using TicketSystem.Models;

namespace TicketSystem.Controllers
{
    public class TicketController : Controller
    {
        //displays the blank ticket form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        //submits the ticket and validates it
        [HttpPost]
        public IActionResult Create(Ticket ticket)
        {
            //checks if all Data Annotations in the Model were met
            if (ModelState.IsValid)
            {
                //in a real application you would save the ticket to a database here

                TempData["Success"] = "Ticket submitted successfully!";
                return RedirectToAction("Create"); //redirect to clear the form
            }

            //if validation fails, return the View along with the user's data and error messages
            return View(ticket);
        }
    }
}
