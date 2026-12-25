
using System.Text.Json;
using productTry.Model;

var builder = WebApplication.CreateBuilder(args);

// CORS configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactClient", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("ReactClient");

// JSON file path
var folderPath = Path.Combine(
    app.Environment.ContentRootPath,
    "Data"
);

Directory.CreateDirectory(folderPath);

var filePath = Path.Combine(folderPath, "Student.json");

// Create JSON file if not exists
if (!File.Exists(filePath))
{
    await File.WriteAllTextAsync(filePath, "[]");
}

var options = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true,
    WriteIndented = true
};

// GET - Get all students
app.MapGet("/api/students", async () =>
{
    var json = await File.ReadAllTextAsync(filePath);

    var students = JsonSerializer.Deserialize<List<Student>>(
        json, options
    ) ?? new List<Student>();

    return Results.Ok(students);
});

// POST - Register student
app.MapPost("/api/students", async (Student student) =>
{
    var json = await File.ReadAllTextAsync(filePath);

    var students = JsonSerializer.Deserialize<List<Student>>(
        json, options
    ) ?? new List<Student>();

    student.StudentId = students.Count == 0
        ? 1
        : students.Max(s => s.StudentId) + 1;

    students.Add(student);

    var updatedJson = JsonSerializer.Serialize(
        students, options
    );

    await File.WriteAllTextAsync(filePath, updatedJson);

    return Results.Created(
        $"/api/students/{student.StudentId}",
        new
        {
            message = "Student registered successfully",
            data = student
        }
    );
});

app.Run();
