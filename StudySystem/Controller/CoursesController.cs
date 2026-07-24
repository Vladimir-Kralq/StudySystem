using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudySystem.data; // Увери се, че namespace-а е верен (твоят е StudySystem.data)
using StudySystem.Entity; // Увери се, че namespace-а е верен

[ApiController]
[Route("api/[controller]")] 
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CoursesController(AppDbContext context)
    {
        _context = context;
    }

    // --- READ (Всички) ---
    // GET: api/courses
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Course>>> GetCourses()
    {
        // Задължително .Include() за да зареди свързаните студенти
        return Ok(await _context.Courses.Include(c => c.Students).ToListAsync());
    }

    // --- READ (По ID) ---
    // GET: api/courses/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Course>> GetCourse(int id)
    {
        var course = await _context.Courses
            .Include(c => c.Students)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
        {
            return NotFound();
        }

        return Ok(course);
    }

    // --- CREATE ---
    // POST: api/courses
    [HttpPost]
    public async Task<ActionResult<Course>> PostCourse(Course course)
    {
        // Ако подадеш съществуващи ID-та на студенти в JSON-а, EF ще ги свърже
        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, course);
    }

    // --- UPDATE ---
    // PUT: api/courses/1
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCourse(int id, Course course)
    {
        if (id != course.Id)
        {
            return BadRequest();
        }

        _context.Entry(course).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent(); // Връща 204 OK, без съдържание
    }

    // --- DELETE ---
    // DELETE: api/courses/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null)
        {
            return NotFound();
        }

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();

        return NoContent(); // Връща 204 OK
    }
}
