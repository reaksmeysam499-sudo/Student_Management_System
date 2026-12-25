using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace StudentManagementSystem.Controllers;

[Authorize(Roles = "Student,Admin")]
public class StudentController : Controller
{
    public IActionResult Index() => View();

    public IActionResult Profile() => View();

    public IActionResult Grades() => View();

    public IActionResult Courses() => View();
}