using Dapper;
using StudentTask.Models;
using System.Data;
using Microsoft.Data.SqlClient;

public class StudentRepository : IStudentRepository
{
    private readonly string _connectionString;

    public StudentRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    private IDbConnection Connection => new SqlConnection(_connectionString);

   
    public async Task<int> AddStudent(Student student)
    {
        string sql = @"INSERT INTO Students 
                       (FirstName, LastName, Age, DOB, Gender, Email, PhoneNumber, Username, PasswordHash)
                       VALUES 
                       (@FirstName, @LastName, @Age, @DOB, @Gender, @Email, @PhoneNumber, @Username, @PasswordHash);
                       SELECT CAST(SCOPE_IDENTITY() as int)";

        using var conn = Connection;
        int studentId = await conn.ExecuteScalarAsync<int>(sql, student);

        if (student.Qualifications != null && student.Qualifications.Any())
        {
            foreach (var qual in student.Qualifications)
            {
                qual.StudentId = studentId; 
                await AddQualification(qual);
            }
        }

        return studentId;
    }

    public async Task AddQualification(Qualification qualification)
    {
        string sql = @"INSERT INTO Qualifications 
                       (StudentId, CourseName, University, YearOfPassing, Percentage)
                       VALUES (@StudentId, @CourseName, @University, @YearOfPassing, @Percentage)";
        using var conn = Connection;
        await conn.ExecuteAsync(sql, qualification);
    }

    public async Task<Student> GetStudentById(int id)
    {
        string sql = @"SELECT * FROM Students WHERE StudentId = @Id;
                       SELECT * FROM Qualifications WHERE StudentId = @Id";
        using var conn = Connection;
        using var multi = await conn.QueryMultipleAsync(sql, new { Id = id });

        var student = await multi.ReadFirstOrDefaultAsync<Student>();
        if (student != null)
        {
            student.Qualifications = (await multi.ReadAsync<Qualification>()).ToList();
        }
        return student;
    }

    public async Task<IEnumerable<Student>> GetAllStudents()
    {
        string sql = @"SELECT * FROM Students;
                   SELECT * FROM Qualifications";

        using var conn = Connection;
        using var multi = await conn.QueryMultipleAsync(sql);

        var students = (await multi.ReadAsync<Student>()).ToList();
        var qualifications = (await multi.ReadAsync<Qualification>()).ToList();

      
        foreach (var student in students)
        {
            student.Qualifications = qualifications
                .Where(q => q.StudentId == student.StudentId)
                .ToList();
        }

        return students;
    }


    public async Task<Student> Login(string username, string passwordHash)
    {
        string sql = "SELECT * FROM Students WHERE Username = @Username AND PasswordHash = @PasswordHash";
        using var conn = Connection;
        return await conn.QueryFirstOrDefaultAsync<Student>(sql, new { Username = username, PasswordHash = passwordHash });
    }
}
