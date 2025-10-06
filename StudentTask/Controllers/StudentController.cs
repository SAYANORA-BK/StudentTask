// Controllers/StudentController.cs
using Microsoft.AspNetCore.Mvc;
using StudentTask.Models;
using System.Threading.Tasks;

public class StudentController : Controller
{
    private readonly IStudentService _studentService;

    public StudentController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(Student student)
    {
        if (!ModelState.IsValid)
            return View(student);

        int id = await _studentService.RegisterStudentAsync(student);
        TempData["Message"] = $"Student Registered with Id: {id}";
        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
        var student = await _studentService.AuthenticateAsync(username, password);
        if (student == null)
        {
            ModelState.AddModelError("", "Invalid credentials");
            return View();
        }
        return RedirectToAction("List");
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        var students = await _studentService.GetAllStudentsAsync();
        return View(students);
    }
}
