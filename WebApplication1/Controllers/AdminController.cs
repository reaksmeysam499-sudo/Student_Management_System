using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace StudentManagementSystem.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    public IActionResult Index() => View();

    [Authorize(Policy = "CanManageStudents")]
    public IActionResult Manage() => View();

    public IActionResult Users() => View();

    public IActionResult Courses() => View();

    public IActionResult Reports() => View();
}