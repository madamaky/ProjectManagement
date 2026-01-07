using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.DTOs.Users;
using TaskFlow.Application.Interfaces.Services;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : Controller
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserDto>> GetById(int id) => Ok(await _userService.GetByIdAsync(id));

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetAll() => Ok(await _userService.GetAllAsync());
        
        [HttpPost]
        public async Task<ActionResult<UserDto>> Create(CreateUserDto dto)
        {
            var user = await _userService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }

        //[HttpGet("{id}")]
        //public async Task<ActionResult<User>> GetById(int id)
        //{
        //    var user = await _context.Users.FindAsync(id);
        //    if (user == null)
        //        return NotFound();

        //    return user;
        //}

        //[HttpPut("{id}")]
        //public async Task<IActionResult> Update(int id, User updatedUser)
        //{
        //    if (id != updatedUser.Id)
        //        return BadRequest();

        //    var user = await _context.Users.FindAsync(id);
        //    if (user == null)
        //        return NotFound();

        //    user.Name = updatedUser.Name;
        //    user.Email = updatedUser.Email;

        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}

        //[HttpDelete("{id}")]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    var user = await _context.Users.FindAsync(id);
        //    if (user == null)
        //        return NotFound();

        //    _context.Users.Remove(user);
        //    await _context.SaveChangesAsync();

        //    return NoContent();
        //}
    }
}
