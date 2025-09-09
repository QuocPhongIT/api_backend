using _1721031008_BT1_4.Data;
using _1721031008_BT1_4.DTO;
using _1721031008_BT1_4.Helper;
using _1721031008_BT1_4.Models;
using _1721031008_BT1_4.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using Microsoft.Identity.Client;
using Microsoft.AspNetCore.Identity;

namespace _1721031008_BT1_4.Controllers
{
    [Route("[controller]/[action]"), ApiController]
    public class AccountController : ControllerBase
    {
        //Second approach (way 2) about Repository Patten in Powerpoint file
        private readonly IGenericRepository<Account> _AccountRepository;
        private readonly IMapper _mapper;
        private readonly ApiteachingContext _context;
        private readonly IConfiguration _configuration;
        private readonly GenerateAccessToken _tokenGenerator;


        public AccountController(IGenericRepository<Account> AccountRepository, IMapper mapper, ApiteachingContext context, IConfiguration configuration, GenerateAccessToken tokenGenerator)
        {
            _AccountRepository = AccountRepository;
            _mapper = mapper;
            _context = context;
            _configuration = configuration;
            _tokenGenerator = tokenGenerator;
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
                return Convert.ToBase64String(randomNumber);
            }
        }


        [HttpGet]
        //[Authorize]
        [EnableCors("Policy1")]
        public async Task<ActionResult<ResponseData>> Get(int id)
        {
            var entity = await _AccountRepository.GetAsync(id);
            var response = new ResponseData();

            if (entity != null)
            {
                var dto = new AccountDTO();
                _mapper.Map(entity, dto);
                response.data = dto;
                response.message = "Success";
                return Ok(response);
            }
            else
            {
                response.success = false;
                response.message = "No Content";
                response.error = "Account not found";
                return Ok(response); // Return Ok with ResponseData for No Content
            }
        }
        
        [HttpGet]
        public async Task<ActionResult<ResponseData>> GetFull(int id)
        {
            var entity = await _AccountRepository.GetAsync(id);
            var response = new ResponseData();

            if (entity != null)
            {
                response.data = entity;
                response.message = "Success";
                return Ok(response);
            }
            else
            {
                response.success = false;
                response.message = "No Content";
                response.error = "Account not found";
                return Ok(response); // Return Ok with ResponseData for No Content
            }
        }
        [HttpGet]
        //[Authorize]
        public async Task<ActionResult<ResponseData>> GetList()
        {
            var response = new ResponseData();

            if (ModelState.IsValid)
            {
                var entityList = await _AccountRepository.GetListAsync();
                if (entityList != null && entityList.Any())
                {
                    var dtoList = new List<AccountDTO>();
                    _mapper.Map(entityList, dtoList);
                    response.data = dtoList;
                    response.message = "Success";
                    return Ok(response);
                }
                else
                {
                    response.success = false;
                    response.message = "No Content";
                    response.error = "No accounts found";
                    return Ok(response);
                }
            }

            response.success = false;
            response.message = "Bad Request";
            response.error = "Invalid model state";
            return BadRequest(response);
        }
        
        [HttpGet]
        public async Task<ActionResult<ResponseData>> Search(string txtSearch)
        {
            var response = new ResponseData();

            if (ModelState.IsValid)
            {
                Expression<Func<Account, bool>> filter = a => a.Status != -1
                    && (a.UserName!.Contains(txtSearch) || a.Phone!.Contains(txtSearch) || a.Email!.Contains(txtSearch));

                var entityList = await _AccountRepository.SearchAsync(filter);
                if (entityList != null && entityList.Any())
                {
                    var dtoList = new List<AccountDTO>();
                    _mapper.Map(entityList, dtoList);
                    response.data = dtoList;
                    response.message = "Success";
                    return Ok(response);
                }
                else
                {
                    response.success = false;
                    response.message = "No Content";
                    response.error = "No matching accounts found";
                    return Ok(response);
                }
            }

            response.success = false;
            response.message = "Bad Request";
            response.error = "Invalid model state";
            return BadRequest(response);
        }
        [HttpPost]
        public async Task<IActionResult> ChangePassword(int accountId, string currentPassword, string newPassword)
        {
            var account = await _context.Accounts.FindAsync(accountId); // Tìm người dùng dựa trên accountId

            if (account == null)
            {
                return NotFound(new { Message = "Account not found" });
            }

            // Kiểm tra mật khẩu hiện tại
            if (account.Password != currentPassword)
            {
                return BadRequest(new { Message = "Current password is incorrect" });
            }

            // Cập nhật mật khẩu mới
            account.Password = newPassword; // Cập nhật mật khẩu mới mà không mã hóa
            _context.Accounts.Update(account);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Password changed successfully" });
        }


        [Authorize(Policy = "AdminOnly")]
        [HttpDelete]
        public async Task<ActionResult<ResponseData>> Delete(int id)
        {
            var response = new ResponseData();

            if (ModelState.IsValid)
            {
                var entity = await _AccountRepository.GetAsync(id);
                if (entity != null)
                {
                    var result = await _AccountRepository.DeleteAsync(entity);
                    if (result) // Check if the result is true or false
                    {
                        response.message = "Success";
                        response.data = "Record is deleted";
                        return Ok(response);
                    }
                }
            }

            response.success = false;
            response.message = "Not Found";
            response.error = "Account not found";
            return NotFound(response);
        }
        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<ResponseData>> Create([FromBody] AccountDTO model)
        {
            var response = new ResponseData();

            if (ModelState.IsValid)
            {
                Expression<Func<Account, int>> filter = (x => x.Id);
                model.Id = await _AccountRepository.MaxIdAsync(filter) + 1;

                var newModel = new Account();
                _mapper.Map(model, newModel);

                var createdEntity = await _AccountRepository.CreateAsync(newModel);
                if (createdEntity != null)
                {
                    response.message = "Created";
                    response.data = model;
                    return CreatedAtAction(nameof(Get), new { id = model.Id }, response);
                }
            }

            response.success = false;
            response.message = "Bad Request";
            response.error = "Invalid model state";
            return BadRequest(response);
        }


        [HttpPut]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<ResponseData>> Update([FromBody] AccountDTO model)
        {
            var response = new ResponseData();

            if (ModelState.IsValid)
            {
                var entity = await _AccountRepository.GetAsync(model.Id);
                if (entity != null)
                {
                    _mapper.Map(model, entity);
                    var updatedEntity = await _AccountRepository.UpdateAsync(entity);
                    if (updatedEntity != null)
                    {
                        response.message = "Success";
                        response.data = model;
                        return Ok(response);
                    }
                }
                else
                {
                    response.success = false;
                    response.message = "Not Found";
                    response.error = "Account not found";
                    return NotFound(response);
                }
            }

            response.success = false;
            response.message = "Bad Request";
            response.error = "Invalid model state";
            return BadRequest(response);
        }

        [HttpPost]
        public async Task<ActionResult<ResponseData>> Login([FromBody] LoginModel model)
        {
            var response = new ResponseData();
            // Lấy tài khoản từ cơ sở dữ liệu
            var account = await _context.Accounts
                .Include(a => a.RoleUsers) // Nếu cần lấy thông tin vai trò
                .ThenInclude(ru => ru.Role)
                .SingleOrDefaultAsync(a => a.UserName == model.UserName);

            if (account == null || account.Password != model.Password) // Kiểm tra tài khoản và mật khẩu
            {
                response.success = false;
                response.message = "Unauthorized";
                response.error = "Invalid username or password";
                return Unauthorized(response);
            }

            // Tạo token truy cập và refresh token
            var accessToken = _tokenGenerator.GenerateToken(account);
            var refreshToken = GenerateRefreshToken(); // Gọi phương thức tạo refresh token

            // Lưu refresh token vào cơ sở dữ liệu
            await _tokenGenerator.SaveRefreshToken(Guid.NewGuid().ToString(), refreshToken, account.Id);

            var loginResponse = new LoginResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };

            response.success = true;
            response.message = "Success";
            response.data = loginResponse;

            return Ok(response);
        }


        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<ResponseData>> RefreshToken(string refreshToken)
        {
            var response = new ResponseData(); // Không chỉ định kiểu dữ liệu
            var savedRefreshToken = await _context.RefreshTokens
                .SingleOrDefaultAsync(x => x.Token == refreshToken && !x.IsUsed && !x.IsRevoked);

            if (savedRefreshToken == null || savedRefreshToken.Expires < DateTime.UtcNow)
            {
                response.success = false;
                response.message = "Unauthorized";
                response.error = "Invalid or expired refresh token.";
                return Unauthorized(response);
            }

            var accountId = savedRefreshToken.AccountId;
            var user = await _context.Accounts.FindAsync(accountId);

            if (user == null)
            {
                response.success = false;
                response.message = "Unauthorized";
                response.error = "User not found.";
                return Unauthorized(response);
            }

            var newAccessToken = _tokenGenerator.GenerateToken(user);
            var newRefreshToken = _tokenGenerator.GenerateRefreshToken();

            savedRefreshToken.IsUsed = true;
            await _context.SaveChangesAsync();

            var newUserToken = new RefreshToken
            {
                JwtId = Guid.NewGuid().ToString(),
                Token = newRefreshToken,
                Expires = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow,
                AccountId = accountId,
                IsUsed = false,
                IsRevoked = false
            };

            await _context.RefreshTokens.AddAsync(newUserToken);
            await _context.SaveChangesAsync();

            var refreshTokenResponse = new LoginResponse
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            };

            response.success = true;
            response.message = "Success";
            response.data = refreshTokenResponse; // Gán dữ liệu mới vào response
            return Ok(response);
        }
        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> GenerateRefreshToken([FromBody] RefreshTokenRequest request)
        {
            // Kiểm tra tính hợp lệ của Refresh Token
            var savedRefreshToken = await _context.RefreshTokens
                .Include(rt => rt.Account) // Đảm bảo nạp thông tin tài khoản liên quan
                .SingleOrDefaultAsync(rt => rt.Token == request.RefreshToken && !rt.IsUsed && !rt.IsRevoked);

            if (savedRefreshToken == null || savedRefreshToken.Expires < DateTime.UtcNow)
            {
                return Unauthorized(new { Message = "Invalid refresh token" });
            }

            // Lấy thông tin người dùng từ tài khoản
            var user = savedRefreshToken.Account;
            if (user == null)
            {
                return Unauthorized(new { Message = "User not found." });
            }

            // Tạo Access Token mới
            var newAccessToken = GenerateAccessToken(user);

            // Tạo Refresh Token mới
            var newRefreshToken = GenerateNewRefreshToken(); // Đảm bảo bạn có phương thức này để tạo token mới

            // Đánh dấu refresh token cũ là đã sử dụng
            savedRefreshToken.IsUsed = true;
            await _context.SaveChangesAsync();

            // Tạo refresh token mới
            var newUserToken = new RefreshToken
            {
                JwtId = Guid.NewGuid().ToString(),
                Token = newRefreshToken,
                Expires = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow,
                AccountId = user.Id, // Gán AccountId từ user
                IsUsed = false,
                IsRevoked = false
            };

            await _context.RefreshTokens.AddAsync(newUserToken);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            });
        }

        private string GenerateAccessToken(Account user)
        {
            var roleId = user.RoleUsers.FirstOrDefault()?.RoleId ?? 1;
            var authoClaims = new List<Claim>
    {
        new Claim("Id", user.Id.ToString()),
        new Claim("UserName", user.UserName),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim(JwtRegisteredClaimNames.Email, user.Email),
        new Claim(ClaimTypes.Role, roleId == 1 ? "Admin" : "User")
    };
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"];
            var secretKeyBytes = Encoding.UTF8.GetBytes(secretKey);
            var securityKey = new SymmetricSecurityKey(secretKeyBytes);

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha512Signature);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: authoClaims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerateNewRefreshToken()
        {
            // Logic để tạo Refresh Token mới
            return Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        }
        [HttpGet]
        public IActionResult ValidateToken()
        {
            var userClaims = HttpContext.User;

            if (!userClaims.Identity.IsAuthenticated)
            {
                return Unauthorized(new { Message = "Token is not valid." });
            }

            return Ok(new { Message = "Token is valid." });
        }
        [HttpPost]
        public async Task<ActionResult<ResponseData>> ValidateRefreshToken([FromBody] RefreshTokenRequest request)
        {
            var response = new ResponseData();

            // Kiểm tra xem Refresh Token có tồn tại và hợp lệ hay không
            var savedRefreshToken = await _context.RefreshTokens
                .SingleOrDefaultAsync(rt => rt.Token == request.RefreshToken && !rt.IsUsed && !rt.IsRevoked);

            if (savedRefreshToken == null || savedRefreshToken.Expires < DateTime.UtcNow)
            {
                response.success = false;
                response.message = "Unauthorized";
                response.error = "Invalid or expired refresh token.";
                return Unauthorized(response);
            }

            // Nếu Refresh Token hợp lệ, bạn có thể trả về thông tin hoặc trạng thái thành công
            response.success = true;
            response.message = "Valid refresh token.";
            return Ok(response);
        }


        [HttpPost]
        public IActionResult Logout()
        {
            var response = new ResponseData
            {
                message = "Logout successful",
                data = new { message = "Logout successful" }
            };
            return Ok(response);
        }

        [HttpGet]
        public IActionResult SignInWithGoogle(string returnUrl = "/")
        {
            var redirectUrl = Url.Action("GoogleResponse", "Account", new { returnUrl });
            var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet]
        public async Task<IActionResult> GoogleResponse(string returnUrl = "/")
        {
            var result = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);
            if (result == null || !result.Succeeded)
            {
                return BadRequest(new { success = false, message = "Google authentication failed." });
            }

            var claims = result.Principal?.Identities.FirstOrDefault()?.Claims;
            var email = claims?.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

            if (string.IsNullOrEmpty(email))
            {
                return BadRequest(new { success = false, message = "Google email not found." });
            }

            var account = await _AccountRepository.GetByEmailAsync(email);

            if (account == null)
            {
                account = new Account
                {
                    UserName = email,
                    Email = email,
                };

                await _AccountRepository.CreateAsync(account);
            }

            var token = _tokenGenerator.GenerateToken(account);

            return Ok(new
            {
                success = true,
                token = token,
                message = "Login successful via Google"
            });
        }

        [HttpPost]
        public async Task<IActionResult> SignOutGoogle()
        {
            await HttpContext.SignOutAsync(GoogleDefaults.AuthenticationScheme);
            return Ok(new { message = "Signed out from Google successfully" });
        }
        


    }
    //[HttpPost]
    //[Authorize] // Bảo vệ hành động này với [Authorize], yêu cầu người dùng phải đăng nhập
    //public async Task<ActionResult<ResponseData>> Create(Account model)
    //{
    //    var res = new ResponseData(); // Giả sử bạn đã định nghĩa class `ResponseData`
    //    try
    //    {
    //        res = await _AccountRepository.CreateAsync(model); // Gọi tới `CreateAsync` của `_accountService`
    //    }
    //    catch (Exception ex)
    //    {
    //        res.result = 0; // Đặt giá trị của kết quả là 0 (có thể là không thành công)
    //        res.message = $"Exception: Xảy ra lỗi khi đọc dữ liệu {ex.Message}"; // Thông báo lỗi
    //    }
    //    return res; // Trả về kết quả của phương thức Create
    //}

}
