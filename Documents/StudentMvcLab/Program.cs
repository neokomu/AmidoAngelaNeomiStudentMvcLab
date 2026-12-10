using Microsoft.EntityFrameworkCore;
using StudentMvcLab.Data;
using StudentMvcLab.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ---------- Create DB + seed sample data (runs once) ----------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    if (!db.Departments.Any())
    {
        var it  = new Department { Name = "Information Technology" };
        var bus = new Department { Name = "Business" };
        var eng = new Department { Name = "Engineering" };
        var art = new Department { Name = "Arts" };   // no courses: used to test delete
        db.Departments.AddRange(it, bus, eng, art);
        db.SaveChanges();

        var courses = new[]
        {
            new Course { Title = "ADET",             DepartmentId = it.Id  },
            new Course { Title = "OOP",              DepartmentId = it.Id  },
            new Course { Title = "Accounting 101",   DepartmentId = bus.Id },
            new Course { Title = "Marketing Basics", DepartmentId = bus.Id },
            new Course { Title = "Circuits",         DepartmentId = eng.Id },
            new Course { Title = "Thermodynamics",   DepartmentId = eng.Id },
        };
        db.Courses.AddRange(courses);

        var students = new[]
        {
            new Student { Name = "Maria Santos", Age = 20, Course = "BSIT" },
            new Student { Name = "Juan Reyes",   Age = 21, Course = "BSBA" },
            new Student { Name = "Ana Cruz",     Age = 19, Course = "BSEE" },
            new Student { Name = "Mark Lopez",   Age = 22, Course = "BSIT" },
            new Student { Name = "Lea Garcia",   Age = 20, Course = "BSBA" },
        };
        db.Students.AddRange(students);
        db.SaveChanges();

        var pairs = new (int s, int c)[]
        {
            (0,0),(0,1),(0,2),(0,3),
            (1,0),(1,4),
            (2,1),(2,5),
            (3,2),(3,3),
        };
        foreach (var (s, c) in pairs)
        {
            db.Enrollments.Add(new Enrollment
            {
                StudentId = students[s].Id,
                CourseId  = courses[c].Id
            });
        }
        db.SaveChanges();
    }
}

app.Run();
