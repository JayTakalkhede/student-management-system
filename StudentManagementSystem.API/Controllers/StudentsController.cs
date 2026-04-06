using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.API.Models;
using StudentManagementSystem.API.Models.DTOs;
using StudentManagementSystem.API.Services;

namespace StudentManagementSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(IStudentService studentService, ILogger<StudentsController> logger)
        {
            _studentService = studentService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IEnumerable<Student>>>> GetAllStudents()
        {
            _logger.LogInformation("GET request received for all students");
            var students = await _studentService.GetAllStudentsAsync();
            return Ok(ApiResponse<IEnumerable<Student>>.SuccessResponse(students, "Students retrieved successfully"));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<Student>>> GetStudent(int id)
        {
            _logger.LogInformation("GET request received for student ID: {StudentId}", id);
            var student = await _studentService.GetStudentByIdAsync(id);
            return Ok(ApiResponse<Student>.SuccessResponse(student, "Student retrieved successfully"));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<Student>>> CreateStudent([FromBody] StudentDto studentDto)
        {
            _logger.LogInformation("POST request received to create new student");
            
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponse<Student>.ErrorResponse("Validation failed", errors));
            }

            var student = await _studentService.AddStudentAsync(studentDto);
            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, 
                ApiResponse<Student>.SuccessResponse(student, "Student created successfully"));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<Student>>> UpdateStudent(int id, [FromBody] StudentDto studentDto)
        {
            _logger.LogInformation("PUT request received to update student ID: {StudentId}", id);
            
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage).ToList();
                return BadRequest(ApiResponse<Student>.ErrorResponse("Validation failed", errors));
            }

            var student = await _studentService.UpdateStudentAsync(id, studentDto);
            return Ok(ApiResponse<Student>.SuccessResponse(student, "Student updated successfully"));
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<object?>>> DeleteStudent(int id)
        {
            _logger.LogInformation("DELETE request received for student ID: {StudentId}", id);
            await _studentService.DeleteStudentAsync(id);
            return Ok(ApiResponse<object?>.SuccessResponse(null, "Student deleted successfully"));
        }
    }
}
