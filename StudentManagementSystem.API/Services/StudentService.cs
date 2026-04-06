using StudentManagementSystem.API.Models;
using StudentManagementSystem.API.Models.DTOs;
using StudentManagementSystem.API.Repositories;

namespace StudentManagementSystem.API.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;
        private readonly ILogger<StudentService> _logger;

        public StudentService(IStudentRepository repository, ILogger<StudentService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            _logger.LogInformation("Service: Getting all students");
            return await _repository.GetAllStudentsAsync();
        }

        public async Task<Student> GetStudentByIdAsync(int id)
        {
            _logger.LogInformation("Service: Getting student with ID: {StudentId}", id);
            var student = await _repository.GetStudentByIdAsync(id);
            
            if (student == null)
            {
                _logger.LogWarning("Student with ID {StudentId} not found", id);
                throw new KeyNotFoundException($"Student with ID {id} not found");
            }

            return student;
        }

        public async Task<Student> AddStudentAsync(StudentDto studentDto)
        {
            _logger.LogInformation("Service: Adding new student with email: {Email}", studentDto.Email);

            var existingStudent = await _repository.GetStudentByEmailAsync(studentDto.Email);
            if (existingStudent != null)
            {
                _logger.LogWarning("Student with email {Email} already exists", studentDto.Email);
                throw new InvalidOperationException($"Student with email {studentDto.Email} already exists");
            }

            var student = new Student
            {
                Name = studentDto.Name,
                Email = studentDto.Email,
                Age = studentDto.Age,
                Course = studentDto.Course,
                CreatedDate = DateTime.UtcNow
            };

            return await _repository.AddStudentAsync(student);
        }

        public async Task<Student> UpdateStudentAsync(int id, StudentDto studentDto)
        {
            _logger.LogInformation("Service: Updating student with ID: {StudentId}", id);

            var existingStudent = await _repository.GetStudentByIdAsync(id);
            if (existingStudent == null)
            {
                _logger.LogWarning("Student with ID {StudentId} not found", id);
                throw new KeyNotFoundException($"Student with ID {id} not found");
            }

            var emailExists = await _repository.GetStudentByEmailAsync(studentDto.Email);
            if (emailExists != null && emailExists.Id != id)
            {
                _logger.LogWarning("Email {Email} is already in use by another student", studentDto.Email);
                throw new InvalidOperationException($"Email {studentDto.Email} is already in use");
            }

            existingStudent.Name = studentDto.Name;
            existingStudent.Email = studentDto.Email;
            existingStudent.Age = studentDto.Age;
            existingStudent.Course = studentDto.Course;

            return await _repository.UpdateStudentAsync(existingStudent);
        }

        public async Task DeleteStudentAsync(int id)
        {
            _logger.LogInformation("Service: Deleting student with ID: {StudentId}", id);

            var deleted = await _repository.DeleteStudentAsync(id);
            if (!deleted)
            {
                _logger.LogWarning("Student with ID {StudentId} not found", id);
                throw new KeyNotFoundException($"Student with ID {id} not found");
            }
        }
    }
}
