using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace StudentManagementSystem.Controllers;

[Authorize]
public class DashboardController : Controller
{
    public IActionResult Index()
    {
        if (User.IsInRole("Admin")) return RedirectToAction("Index", "Admin");
        if (User.IsInRole("Teacher")) return RedirectToAction("Index", "Teacher");
        if (User.IsInRole("Student")) return RedirectToAction("Index", "Student");

        return RedirectToAction("Login", "Account");
    }
}