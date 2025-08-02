using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PRELIM_LAB2.Models;

namespace PRELIM_LAB2.Controllers

{
    public class HomeController : Controller
    {
            public IActionResult Index()
            {
                Book myBook = new Book
                {
                    Id = 1,
                    Title = "The Great Gatsby",
                    Author = "F. Scott Fitzgerald"
                };

                Customer myCustomer = new Customer
                {
                    FirstName = "John",
                    LastName = "Doe",
                    MiddleName = "A.",
                    Title = "Mr",
                    Email = "john.doe@example.com"
                };

                var model = (Book: myBook, Customer: myCustomer);
                return View(model);
            }
        }
    }
