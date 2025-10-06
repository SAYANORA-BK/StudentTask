
using System.Collections.Generic;
using System.Threading.Tasks;
using StudentTask.Models;

public interface IStudentRepository
{
    Task<int> AddStudent(Student student);
    Task AddQualification(Qualification qualification);
    Task<Student> GetStudentById(int id);
    Task<IEnumerable<Student>> GetAllStudents();
    Task<Student> Login(string username, string passwordHash);
}
