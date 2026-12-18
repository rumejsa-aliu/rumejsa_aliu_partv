using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentMvcApp.Models;

namespace StudentMvcApp.Controllers;

public class StudentsController : Controller
{
    string cs = "Server=.;Database=PartVTrainingDB;Trusted_Connection=True;TrustServerCertificate=True;";

    public IActionResult Index()
    {
        var list = new List<Student>();
        using var conn = new SqlConnection(cs);
        conn.Open();
        using var cmd = new SqlCommand("SELECT StudentID, StudentNumber, FullName, IsActive FROM dbo.StudentsCSharp", conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(new Student
            {
                StudentID = (int)r["StudentID"],
                StudentNumber = r["StudentNumber"].ToString()!,
                FullName = r["FullName"].ToString()!,
                IsActive = (bool)r["IsActive"]
            });
        return View(list);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(Student s)
    {
        if (!ModelState.IsValid) return View(s);

        using var conn = new SqlConnection(cs);
        conn.Open();
        using var cmd = new SqlCommand("INSERT INTO dbo.StudentsCSharp (StudentNumber, FullName, IsActive) VALUES (@n, @f, 1)", conn);
        cmd.Parameters.AddWithValue("@n", s.StudentNumber);
        cmd.Parameters.AddWithValue("@f", s.FullName);
        cmd.ExecuteNonQuery();

        return RedirectToAction("Index");
    }
}