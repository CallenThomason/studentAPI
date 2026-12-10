using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using studentAPI.Models;

namespace studentAPI.Repository
{
    public interface IStudentRepository
    {
        //Task means "a T that will be ready later", once the Db answers
        Task<List<Student>> GetAllAsync(); 
        Task<Student> AddAsync(Student student);
         


    }
}