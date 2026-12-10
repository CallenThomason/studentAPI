

using studentAPI.Models;
using studentAPI.Repository;

namespace studentAPI.Services
{
    public class StudentServices : IStudentServices
    {
        private readonly IStudentRepository _repo; 
        public StudentServices(IStudentRepository repo)
        {
            _repo = repo; 
        }
        public async Task<Student> CreateAsync(Student student)
        {
            return await _repo.AddAsync(student); 
        }

        public async Task<List<Student>> GetAllAsync()
        {
           return await _repo.GetAllAsync(); 
        }
    }
}