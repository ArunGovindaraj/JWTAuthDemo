using JWTAuthDemo.Models;
using JWTAuthDemo.Services;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace JWTAuthDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly JWTService _jwtService;

        private static Dictionary<string, string> RefreshTokens = new();

        public AuthController(UserService userService, JWTService jwtService)
        {
            _userService = userService;
            _jwtService = jwtService;
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            var user = _userService.ValidateUser(request.Username, request.Password);

            if (user == null)
                return Unauthorized("Invalid credentials");

            var accessToken = _jwtService.GenerateAccessToken(user);
            var refreshToken = _jwtService.GenerateRefreshToken();

            RefreshTokens[user.Username] = refreshToken;

            return Ok(new TokenResponse(accessToken, refreshToken));
        }

        [HttpPost("refresh")]
        public IActionResult Refresh(TokenResponse token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token.AccessToken);
            var username = jwtToken.Claims.First(x => x.Type == ClaimTypes.Name).Value;

            if (!RefreshTokens.ContainsKey(username) ||
                RefreshTokens[username] != token.RefreshToken)
                return Unauthorized("Invalid refresh token");

            var user = new User(username, "", jwtToken.Claims.First(x => x.Type == ClaimTypes.Role).Value);

            var newAccessToken = _jwtService.GenerateAccessToken(user);
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            RefreshTokens[username] = newRefreshToken;

            return Ok(new TokenResponse(newAccessToken, newRefreshToken));
        }
    }
}
