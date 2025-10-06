
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using StudentTask.Models;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;

    public StudentService(IStudentRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> RegisterStudentAsync(Student student)
    {
   
        student.PasswordHash = HashPassword(student.PasswordHash);
        return await _repository.AddStudent(student);
    }

    public async Task<Student> GetStudentAsync(int id)
    {
        return await _repository.GetStudentById(id);
    }

    public async Task<IEnumerable<Student>> GetAllStudentsAsync()
    {
        return await _repository.GetAllStudents();
    }

    public async Task<Student> AuthenticateAsync(string username, string password)
    {
        string hash = HashPassword(password);
        return await _repository.Login(username, hash);
    }

    private string HashPassword(string password)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        return BitConverter.ToString(bytes).Replace("-", "").ToLower();
    }
}
