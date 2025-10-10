using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

public class CustomerController(DataContext db) : Controller
{
    // this controller depends on the DataContext
    private readonly DataContext _dataContext = db;
    public IActionResult Register() => View(new Customer());
    public IActionResult CustomerDetail() => View(new CustomerViewModel
    {
        Customers = _dataContext.Customers.OrderBy(c => c.CompanyName)
    });
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddCustomer(Customer model)
    {
        if (ModelState.IsValid)
        {
            if (_dataContext.Customers.Any(c => c.CompanyName == model.CompanyName))
            {
                ModelState.AddModelError("", "Company name must be unique");
            }
            else
            {
                _dataContext.AddCustomer(model);
                return RedirectToAction("CustomerDetail");
            }
        }
        return View("Register");
    }
    public IActionResult DeleteCustomer(int id)
    {
        _dataContext.DeleteCustomer(_dataContext.Customers.FirstOrDefault(c => c.CustomerId == id));
        return RedirectToAction("CustomerDetail");
    }
}