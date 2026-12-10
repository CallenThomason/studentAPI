using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using studentAPI.Models;

namespace studentAPI.Services
{
    public interface IStudentServices
    {
        Task<List<Student>> GetAllAsync(); 
        Task<Student> CreateAsync(Student student); 
        
    }
}