using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using studentAPI.Data;
using studentAPI.Models;

namespace studentAPI.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _db; 
        public StudentRepository(AppDbContext db)
        {
            _db = db; 
        }
        public async Task<Student> AddAsync(Student student)
        {
            _db.Students.Add(student); 
           await _db.SaveChangesAsync(); 
           return student; 
        }

        public async Task<List<Student>> GetAllAsync()
        {
            // SELECT * FROM Students table, return as a list
            return await _db.Students.ToListAsync(); 
        }
    }
}