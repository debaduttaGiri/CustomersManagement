using System.Diagnostics;
using HandlingDataUsingNetCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace HandlingDataUsingNetCore.Controllers
{
    public class HomeController : Controller
    {
        //private readonly ILogger<HomeController> _logger;
        private readonly MVCCoreDbContext _context;
        public HomeController(MVCCoreDbContext context)
        {
            _context = context;
        }

        public IActionResult Customers_Select()
        {
            var customers = _context.Customers.Where(C => C.Status == true).ToList();
            return View(customers);
        }
        public ViewResult Customer_Edit(int id)
        {
            var customer = _context.Customers.Find(id);//.Where(C => C.Custid ==id);
            return View(customer);
        }
        [HttpPost]
        public RedirectToActionResult Customer_Update(Customer customer)
        {
            var Oldcustomer = _context.Customers.Find(customer.Custid);
            if (Oldcustomer != null)
            {
                Oldcustomer.Custid = customer.Custid;
                Oldcustomer.Name = customer.Name;
                Oldcustomer.Balance = customer.Balance;
                Oldcustomer.Status = customer.Status;
            }
            _context.SaveChanges();

            return RedirectToAction("Customers_Select");
        }
        public ViewResult AddCustomer()
        {
            return View();
        }
        [HttpPost]
        public RedirectToActionResult Customer_Insert(Customer customer)
        {
            if (ModelState.IsValid)
            {
                _context.Customers.Add(customer);
                _context.SaveChanges();
                return RedirectToAction("Customers_Select");
            }
            else
              return  RedirectToAction("AddCustomer");
        }
        public IActionResult CustomerDelete(int id)
        {
            var customer = _context.Customers.Find(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer); 
                _context.SaveChanges();              
            }
            
            return RedirectToAction("Customers_Select");
        }
        public IActionResult Index()
        {
            return View();
        }

        //public IActionResult Privacy()
        //{
        //    return View();
        //}

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
