using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudySystem.data; // Увери се, че namespace-а е верен
using StudySystem.Entity; // Увери се, че namespace-а е верен

[ApiController]
[Route("api/[controller]")] // Адрес: api/students
public class StudentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public StudentsController(AppDbContext context)
    {
        _context = context;
    }

    // --- READ (Всички) ---
    // GET: api/students
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
    {
        // Задължително .Include() за да зареди свързаните курсове
        return Ok(await _context.Students.Include(s => s.Courses).ToListAsync());
    }

    // --- READ (По ID) ---
    // GET: api/students/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Student>> GetStudent(int id)
    {
        var student = await _context.Students
            .Include(s => s.Courses)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student == null)
        {
            return NotFound();
        }

        return Ok(student);
    }

    // --- CREATE ---
    // POST: api/students
    [HttpPost]
    public async Task<ActionResult<Student>> PostStudent(Student student)
    {
        // Ако подадеш съществуващи ID-та на курсове в JSON-а, EF ще ги свърже
        _context.Students.Add(student);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
    }

    // --- UPDATE ---
    // PUT: api/students/1
    [HttpPut("{id}")]
    public async Task<IActionResult> PutStudent(int id, Student student)
    {
        if (id != student.Id)
        {
            return BadRequest();
        }

        _context.Entry(student).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent(); // Връща 204 OK
    }

    // --- DELETE ---
    // DELETE: api/students/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteStudent(int id)
    {
        var student = await _context.Students.FindAsync(id);
        if (student == null)
        {
            return NotFound();
        }

        _context.Students.Remove(student);
        await _context.SaveChangesAsync();

        return NoContent(); // Връща 204 OK
    }
}
