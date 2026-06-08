using Microsoft.AspNetCore.Mvc;

namespace GLMS.Services.Contracts
{
    public class ContractFactory : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
