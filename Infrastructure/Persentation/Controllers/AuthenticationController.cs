using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service;
using ServiceAbstraction;
using Shared.Dtos.OrderModule;
using Shared.DTOS.IdentityDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Persentation.Controllers
{
    
    public class AuthenticationController(IServiceManger _serviceManger):APIBaseController
    {
        #region Login
        [HttpPost("Login")]
        public async Task<ActionResult<UserDto>>Login(LoginDtos loginDtos)
        {
            var User = await _serviceManger.AuthonticationService.LoginAsync(loginDtos);
            return Ok(User);
        }

        #endregion

        #region Register
        [HttpPost("Register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
        {
            var User = await _serviceManger.AuthonticationService.RegisterAsync(registerDto);
            return Ok(User);
        }
        #endregion

        #region CheckEmail
        [HttpGet("emailexists")]
        public async Task<ActionResult<bool>> CheckEmail(string Email)
        {
            var Result = await _serviceManger.AuthonticationService.CheckEmailAsync(Email);
            return Ok(Result);
        }
        #endregion

        #region GetCurrentUser
        [Authorize]
        [HttpGet("CurrentUser")]
        public async Task<ActionResult<UserDto>> GetCurrentUser()
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var AppUser = await _serviceManger.AuthonticationService.GetCurrentUser(Email);
            return Ok(AppUser);

        }
        #endregion

        #region GetCurrentUserAddress
        [Authorize]
        [HttpGet("address")]
        public async Task<ActionResult<AddressDto>> GetCurrentUserAddress()
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var Address = await _serviceManger.AuthonticationService.GetCurrentUserAddress(Email);
            return Ok(Address);
        }

        #endregion

        #region  UpdateCurrentUserAddress
        [Authorize]
        [HttpPut("Address")]

        public async Task<ActionResult<AddressDto>> UpdateCurrentUserAddress(AddressDto addressDto)
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var UpdatedAddress = await _serviceManger.AuthonticationService.UpdateCurrentUserAddress(addressDto, Email);
            return Ok(UpdatedAddress);
        }
        #endregion
    }
}
