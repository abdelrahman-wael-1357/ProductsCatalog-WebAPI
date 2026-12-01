using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebAPI_Project.Configurations;
using SignInResult = Microsoft.AspNetCore.Identity.SignInResult;

namespace WebAPI_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly JwtSettings _jwtSettings;

        public AccountController(UserManager<ApplicationUser> userManager,
                                 SignInManager<ApplicationUser> signInManager, 
                                 IOptions<JwtSettings> jwtOptions)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtSettings = jwtOptions.Value;
        }

        [HttpPost("Register")]
        public async Task<ActionResult<GeneralResponse>> Register(RegisterDTO registerDTO)
        {
            GeneralResponse generalResponse = new GeneralResponse();
            // 1. Guard Clause للـ ModelState
            if (!ModelState.IsValid)
            {
                generalResponse.IsSuccess = false;
                generalResponse.Data = ModelState;
                return BadRequest(generalResponse);
            }

            ApplicationUser applicationUser = new ApplicationUser
            {
                UserName = registerDTO.UserName,
                Email = registerDTO.Email
            };

            IdentityResult result = await _userManager.CreateAsync(applicationUser, registerDTO.Password);
            // 2. Guard Clause لو حصل خطأ في إنشاء الحساب (مثلاً الباسورد ضعيف أو الإيميل متسجل قبل كده)
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                generalResponse.IsSuccess = false;
                generalResponse.Data = ModelState;
                return BadRequest(generalResponse);
            }
            // 3. حالة النجاح
            generalResponse.IsSuccess = true;
            generalResponse.Data = "User registered successfully.";
            return StatusCode(StatusCodes.Status201Created, generalResponse);
        }

        [HttpPost("Login")]
        public async Task<ActionResult<GeneralResponse>> Login(LoginDTO loginDTO)
        {
            GeneralResponse generalResponse = new GeneralResponse();
            // 1. Guard Clause للـ ModelState
            if (!ModelState.IsValid)
            {
                generalResponse.IsSuccess = false;
                generalResponse.Data = ModelState;
                return BadRequest(generalResponse);
            }


            ApplicationUser? userFromDB = await _userManager.FindByNameAsync(loginDTO.UserName);

            SignInResult signInResult;

            // 2. Guard Clause لو المستخدم مش موجود أو الباسورد غلط
            if ((userFromDB == null) || 
                (!(signInResult = await _signInManager.CheckPasswordSignInAsync(userFromDB,
                                                                 loginDTO.Password,
                                                                 lockoutOnFailure:true)).Succeeded))
            {
                ModelState.AddModelError(string.Empty, "Invalid User Name or Password");
                generalResponse.IsSuccess = false;
                generalResponse.Data = ModelState;
                return Unauthorized(generalResponse); // الأفضل هنا نرجع 401 بدل 400 لأن دي محاولة دخول فاشلة
            }

            // 3. حالة النجاح - إنشاء التوكن
            // Create claims for the user
            List<Claim> _claims = new List<Claim>()
            {
                (new Claim(ClaimTypes.NameIdentifier, userFromDB.Id)),
                (new Claim(ClaimTypes.Name, userFromDB.UserName ?? "")),
                (new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()))
            };

            foreach (var userRole in await _userManager.GetRolesAsync(userFromDB))
            {
                _claims.Add(new Claim(ClaimTypes.Role, userRole));
            }

            // Create a symmetric security key using the secret key from JwtSettings
            SymmetricSecurityKey _securityKey =
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));

            // Create signing credentials using the security key and HMAC SHA256 algorithm
            SigningCredentials _signingCredentials =
                new SigningCredentials(_securityKey, SecurityAlgorithms.HmacSha256);

            // Design the token with issuer, audience, expiration, claims, and signing credentials
            JwtSecurityToken token = new JwtSecurityToken(issuer: _jwtSettings.Issuer,
                                                          audience: _jwtSettings.Audience,
                                                          expires: DateTime.UtcNow.AddMinutes(30),
                                                          claims: _claims,
                                                          signingCredentials: _signingCredentials);

            #region Test Jwt Token Claims Names
            //string generatedToken = new JwtSecurityTokenHandler().WriteToken(token);
            //string[] tokenParts = generatedToken.Split('.');

            //string payload = tokenParts[1]
            //    .Replace('-', '+')
            //    .Replace('_', '/');

            //payload = payload.PadRight(
            //    payload.Length + (4 - payload.Length % 4) % 4,
            //    '='
            //);

            //byte[] payloadBytes = Convert.FromBase64String(payload);

            //string decodedPayload = Encoding.UTF8.GetString(payloadBytes);
            #endregion
            generalResponse.IsSuccess = true;
            generalResponse.Data = new
            {
                // Generate the token string and return it along with the expiration time
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expires = token.ValidTo.ToLocalTime()
            };
            return Ok(generalResponse);
        }
    }
}
