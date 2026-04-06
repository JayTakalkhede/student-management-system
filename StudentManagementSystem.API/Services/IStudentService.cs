using StudentManagementSystem.API.Models;
using StudentManagementSystem.API.Models.DTOs;

namespace StudentManagementSystem.API.Services
{
    public interface IStudentService
    {
        Task<IEnumerable<Student>> GetAllStudentsAsync();
        Task<Student> GetStudentByIdAsync(int id);
        Task<Student> AddStudentAsync(StudentDto studentDto);
        Task<Student> UpdateStudentAsync(int id, StudentDto studentDto);
        Task DeleteStudentAsync(int id);
    }
}
