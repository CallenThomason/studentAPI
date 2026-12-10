using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using studentAPI.Models;
using studentAPI.Services;

namespace studentAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentServices _services;
        public StudentController(IStudentServices services)
        {
            _services = services; 
        }
        [HttpGet]
        public async Task<ActionResult<List<Student>>> GetAll()
        {
            return Ok(await _services.GetAllAsync()); 
        }
        [HttpPost("create")]
        public async Task<ActionResult<Student>> Create([FromBody] Student student)
        {
        
         return Ok(await _services.CreateAsync(student));  
        }
    }
}