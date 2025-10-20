using final_api.Data;
using final_api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace final_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegisterModelsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public RegisterModelsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/RegisterModels
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RegisterModel>>> GetRegisterModel()
        {
            return await _context.RegisterModel.ToListAsync();
        }

        // GET: api/RegisterModels/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RegisterModel>> GetRegisterModel(int id)
        {
            var registerModel = await _context.RegisterModel.FindAsync(id);

            if (registerModel == null)
            {
                return NotFound();
            }

            return registerModel;
        }

        // PUT: api/RegisterModels/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutRegisterModel(int id, RegisterModel registerModel)
        {
            if (id != registerModel.Id)
            {
                return BadRequest();
            }

            _context.Entry(registerModel).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RegisterModelExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/RegisterModels
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterModel model)
        {
            // تحقق من تكرار اسم المستخدم
            var exists = await _context.RegisterModel.AnyAsync(u => u.Username == model.Username);
            if (exists)
                return BadRequest("Username already exists.");

            // تشفير كلمة المرور
            var passwordHasher = new PasswordHasher<RegisterModel>();
            var hashedPassword = passwordHasher.HashPassword(model, model.Password);
            model.Password = hashedPassword;

            // حفظ المستخدم الجديد
            _context.RegisterModel.Add(model);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Registered successfully",
                model.Id,
                model.Username
            });
        }


        // DELETE: api/RegisterModels/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRegisterModel(int id)
        {
            var registerModel = await _context.RegisterModel.FindAsync(id);
            if (registerModel == null)
            {
                return NotFound();
            }

            _context.RegisterModel.Remove(registerModel);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool RegisterModelExists(int id)
        {
            return _context.RegisterModel.Any(e => e.Id == id);
        }
    }
}
