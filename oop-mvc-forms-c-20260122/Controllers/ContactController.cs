using Microsoft.AspNetCore.Mvc;
using oop_mvc_forms_c_20260122.Models;

namespace oop_mvc_forms_c_20260122.Controllers
{
    public class ContactController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Submit(ContactFormModel contactData)
        {
            return View(contactData);
        }
    }
}
