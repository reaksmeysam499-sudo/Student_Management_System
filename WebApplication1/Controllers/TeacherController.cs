using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace StudentManagementSystem.Controllers;

[Authorize(Roles = "Teacher,Admin")]
public class TeacherController : Controller
{
    public IActionResult Index() => View();

    public IActionResult Students() => View();

    public IActionResult Grades() => View();

    public IActionResult Courses() => View();
}