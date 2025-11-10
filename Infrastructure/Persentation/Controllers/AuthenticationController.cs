using Microsoft.AspNetCore.Mvc;
using ServiceAbstraction;
using Shared.DTOS.IdentityDtos;
using System;
using System.Collections.Generic;
using System.Linq;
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

        }
}
