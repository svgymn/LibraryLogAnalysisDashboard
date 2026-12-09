using LibrayManagementApi.Business.Security;
using LibrayManagementApi.Common.Model;
using LibrayManagementApi.DataAccess.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibrayManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IGenericRepository<USERS> _userService;
        private readonly IPasswordHasher _passwordHasher;

        public UserController(IGenericRepository<USERS> userService, IPasswordHasher passwordHasher)
        {
            _userService = userService;
            _passwordHasher = passwordHasher;
        }

        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var userList = await _userService.GetAllAsync();

            return Ok(userList.OrderBy(p => p.ID));
        }
        [HttpGet("GetUserById/{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            return Ok(user);
        }
        [HttpGet("GetUserByName/{name}")]
        public async Task<IActionResult> GetUserByName(string name)
        {
            var user = await _userService.GetWhere(p => p.USERNAME == name);
            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> InsertUser(USERS user)
        {
            // G2: Şifre veritabanına düz metin olarak değil, hash'lenerek yazılır.
            if (!_passwordHasher.IsHashed(user.PASSWORD))
                user.PASSWORD = _passwordHasher.Hash(user.PASSWORD);

            var status = await _userService.InsertAsync(user);

            return Ok(status);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteUSer(int id)
        {
            var status = await _userService.DeleteAsync(id);

            return Ok(status);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateUser(USERS user)
        {
            if (!_passwordHasher.IsHashed(user.PASSWORD))
                user.PASSWORD = _passwordHasher.Hash(user.PASSWORD);

            var status = await _userService.UpdateAsync(user);

            return Ok(status);
        }
    }
}
