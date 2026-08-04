using Microsoft.AspNetCore.Mvc;
using BankAppUsingController.Models;
namespace BankAppUsingController.Controllers
{
    [Controller]
    public class BankController : Controller
    {
        [Route("/")]
        public IActionResult Index()
        {
            return Content("<h1>Welcome to the Best Bank</h1>", "text/html");
        }

        [Route("/account-details")]
        public IActionResult AccountDetails()
        {
            Person person = new Person()
            {
                AccountNumber = 1001,
                AccountHolderName = "Smith",
                CurrentBalance = 5000
            };

            return Json(person);
        }

        [Route("/account-statment")]
        public IActionResult AccountStatment()
        {
            return File("/Quiz-Answer-Sheet.pdf","application/pdf");
        }

        [Route("/get-current-balance/{accountnumber:int?}")]
        public IActionResult GetBalance()
        {
            if (!Request.RouteValues.ContainsKey("accountnumber"))
            {
                return NotFound("The Account Number is not supplied");
            }

            Person person = new Person()
            {
                AccountNumber = 1001,
                AccountHolderName = "Smith",
                CurrentBalance = 5000
            };

            if(person.AccountNumber == 1001)
            {
                return Content($"{person.CurrentBalance}","text/plain");
            }
            else
            {
                return BadRequest("The Value must be 1001.");
            }
        }
    }
}
