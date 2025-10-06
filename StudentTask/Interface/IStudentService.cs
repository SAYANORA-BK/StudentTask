// Services/IStudentService.cs
using System.Collections.Generic;
using System.Threading.Tasks;
using StudentTask.Models;

public interface IStudentService
{
    Task<int> RegisterStudentAsync(Student student);
    Task<Student> GetStudentAsync(int id);
    Task<IEnumerable<Student>> GetAllStudentsAsync();
    Task<Student> AuthenticateAsync(string username, string password);
}
