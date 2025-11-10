using Domain.Exceptions;
using Domain.Identity_Module;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ServiceAbstraction;
using Shared.DTOS.IdentityDtos;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
//using System.IdentityModule.Taken;

namespace Service
{
    public class AuthenticationService: IAuthonticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IConfiguration _config;
        private readonly RoleManager<IdentityRole> _roleManager;
        public AuthenticationService(
           UserManager<ApplicationUser> userManager,
           SignInManager<ApplicationUser> signInManager,
           IConfiguration config,
           RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _config = config;
            _roleManager = roleManager;
        }

        public async Task<UserDto> LoginAsync(LoginDtos loginDtos)
        {
           //check if email is exists
           var User =await _userManager.FindByEmailAsync( loginDtos.Email);
            if (User is null) 
                throw new UserNotFoundException(loginDtos.Email);
            //check Password
            var IsPasswordValid = await _userManager.CheckPasswordAsync(User, loginDtos.Password);
            if (IsPasswordValid)
            {
                return new UserDto()
                {
                    DisplayName = User.DisplayName,
                    Email = User.Email,
                    Token=await CreateTokenAsync(User)
                };
            }
            else
            {
                throw new UnauthorizedException();
            }
        }

        public async Task<UserDto> RegisterAsync(RegisterDto registerDto)
        {
            //mapping register dto=>application user
            var user = new ApplicationUser()
            {
                Email=registerDto.Email,
                DisplayName=registerDto.DisplayName,
                PhoneNumber=registerDto.PhoneNumber,
                UserName=registerDto.UserName
            };
            //create user
            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (result.Succeeded)
            {
                return new UserDto()
                {
                    DisplayName = user.DisplayName,
                    Email = user.Email,
                    Token =await CreateTokenAsync(user)
                };
            }
            else
            {
                var Errors=result.Errors.Select(E=>E.Description).ToList();
                throw new BadRequestException(Errors); 
            }
        }
        private  async Task<string> CreateTokenAsync(ApplicationUser User)
        {
            var Claims = new List<Claim>()
            {
                new(ClaimTypes.Email,User.Email),
                new(ClaimTypes.Name,User.UserName),
                new(ClaimTypes.NameIdentifier,User.Id)
            };
            var Roles = await _userManager.GetRolesAsync(User);
            foreach (var Role in Roles) Claims.Add(new Claim(ClaimTypes.Role,Role));
            //-----------------------
            var secretKey = _config.GetSection("JWTOptions")["SecretKey"] ;
            var Key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var Creds=new SigningCredentials(Key,SecurityAlgorithms.HmacSha256);
            //------------------------------------
            var Token = new JwtSecurityToken
            (
                issuer: _config["JWTOptions , Issure"],
                audience: _config["JWTOptions , Audience"],
                claims: Claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: Creds
            );
            return new JwtSecurityTokenHandler().WriteToken(Token);
        } 
    }
}
 