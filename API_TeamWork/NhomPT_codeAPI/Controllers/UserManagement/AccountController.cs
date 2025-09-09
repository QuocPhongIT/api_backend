
using AutoMapper;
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
using Microsoft.AspNetCore.Authentication.Cookies;
using NhomPT_codeAPI.DTO;
using NhomPT_codeAPI.Helpers;
using NhomPT_codeAPI.Models;
using NhomPT_codeAPI.Data;
using NhomPT_codeAPI.Repositories;
using NhomPT_codeAPI.Helper;
using NhomPT_codeAPI.Repositories.UserManagement;

namespace NhomPT_codeAPI.Controllers
{
    [Route("[controller]/[action]"), ApiController]
    public class AccountController : ControllerBase
    {
        //Second approach (way 2) about Repository Patten in Powerpoint file
        private readonly IGenericRepository<Account> _AccountRepository;
        private readonly IMapper _mapper;
        private readonly DbWebApibt2part3Context _context;
        private readonly IConfiguration _configuration;
        private readonly GenerateAccessToken _tokenGenerator;
        private readonly ICustomerService _CustomerService;

        public AccountController(IGenericRepository<Account> AccountRepository, IMapper mapper, DbWebApibt2part3Context context, IConfiguration configuration, GenerateAccessToken tokenGenerator, ICustomerService CustomerService)
        {
            _AccountRepository = AccountRepository;
            _mapper = mapper;
            _context = context;
            _configuration = configuration;
            _tokenGenerator = tokenGenerator;
            _CustomerService = CustomerService;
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


        //[Authorize]
        //[EnableCors("Policy1")]
        [HttpGet]

        public async Task<ActionResult<ResponseData>> Get(int id)
        {
            var response = new ResponseData();

            // Lọc sản phẩm có Status = 1
            var entity = await _AccountRepository.GetAsync(account => account.Status == 0 && account.Id == id);

            if (entity != null)
            {
                var dto = new AccountDTO();
                _mapper.Map(entity, dto);
                response.data = dto;
                response.message = "Thành công";
                return Ok(response);
            }
            else
            {
                response.success = false;
                response.message = "Không có nội dung";
                response.error = "Không tìm thấy tài khoản";
                return Ok(response); // Return Ok with ResponseData for No Content
            }
        }
        [HttpGet]
        public async Task<ActionResult<ResponseData>> GetFull(int id)
        {
            var response = new ResponseData();

            // Lọc sản phẩm có Status = 1
            var entity = await _AccountRepository.GetAsync(account => account.Status == 0 && account.Id == id);

            if (entity != null)
            {
                response.data = entity;
                response.message = "Thành công";
                return Ok(response);
            }
            else
            {
                response.success = false;
                response.message = "Không có nội dung";
                response.error = "Không tìm thấy tài khoản";
                return Ok(response); // Return Ok with ResponseData for No Content
            }
        }

        [HttpGet]
        //[Authorize]
        //[Authorize(Policy = "EmployeeOnly")]
        public async Task<ActionResult<ResponseData>> GetList()
        {
            var response = new ResponseData();

            if (ModelState.IsValid)
            {
                // Lọc các tài khoản có status = 1
                var entityList = await _AccountRepository.GetListAsync(account => account.Status == 0);

                if (entityList != null && entityList.Any())
                {
                    var dtoList = new List<AccountDTO>();
                    _mapper.Map(entityList, dtoList);
                    response.data = dtoList;
                    response.message = "Thành công";
                    return Ok(response);
                }
                else
                {
                    response.success = false;
                    response.message = "Không có nội dung";
                    response.error = "Không tìm thấy tài khoản";
                    return Ok(response);
                }
            }

            response.success = false;
            response.message = "Yêu cầu không hợp lệ";
            response.error = "Dữ liệu không hợp lệ";
            return BadRequest(response);
        }


        [HttpGet]
        public async Task<ActionResult<ResponseData>> Search(string txtSearch)
        {
            var response = new ResponseData();

            if (ModelState.IsValid)
            {
                // Lọc tài khoản có Status = 1 và tìm kiếm theo UserName, Phone, hoặc Email
                Expression<Func<Account, bool>> filter = a => a.Status == 0
                    && (a.Username!.Contains(txtSearch) || a.Phone!.Contains(txtSearch) || a.Email!.Contains(txtSearch));

                // Lấy danh sách các tài khoản thoả mãn điều kiện lọc
                var entityList = await _AccountRepository.SearchAsync(filter);

                if (entityList != null && entityList.Any())
                {
                    var dtoList = new List<AccountDTO>();
                    _mapper.Map(entityList, dtoList);
                    response.data = dtoList;
                    response.message = "Thành công";
                    return Ok(response);
                }
                else
                {
                    response.success = false;
                    response.message = "Không tìm thấy nội dung";
                    response.error = "Không tìm thấy tài khoản phù hợp";
                    return Ok(response);
                }
            }

            response.success = false;
            response.message = "Yêu cầu không hợp lệ";
            response.error = "Dữ liệu không hợp lệ";
            return BadRequest(response);
        }


        [HttpPost]
        public async Task<IActionResult> ChangePassword(int accountId, string currentPassword, string newPassword)
        {
            var account = await _context.Accounts.FindAsync(accountId); // Tìm người dùng dựa trên accountId

            if (account == null)
            {
                return NotFound(new { Message = "Không tìm thấy tài khoản" });
            }

            // Kiểm tra mật khẩu hiện tại bằng cách băm mật khẩu và so sánh
            var passwordHasher = new PasswordHasher<Account>();
            var verificationResult = passwordHasher.VerifyHashedPassword(account, account.PasswordHash, currentPassword);

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                return BadRequest(new { Message = "Mật khẩu hiện tại không chính xác" });
            }

            // Băm mật khẩu mới trước khi lưu
            account.PasswordHash = passwordHasher.HashPassword(account, newPassword); // Cập nhật mật khẩu mới đã băm

            _context.Accounts.Update(account);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Mật khẩu đã được thay đổi thành công" });
        }


        [Authorize(Policy = "AdminOnly")]
        [HttpPut]
        public async Task<ActionResult<ResponseData>> Delete(int id)
        {
            var response = new ResponseData();

            if (ModelState.IsValid)
            {
                var entity = await _AccountRepository.GetAsync(id);
                if (entity != null)
                {
                    var result = await _AccountRepository.DeactivateAsync(id); // Không cần kiểu generic nữa
                    if (result) // Kiểm tra kết quả trả về từ dịch vụ
                    {
                        response.message = "Thành công";
                        response.data = "Tài khoản đã bị vô hiệu hóa thành công";
                        return Ok(response);
                    }
                    else
                    {
                        response.success = false;
                        response.message = "Lỗi";
                        response.error = "Không thể vô hiệu hóa tài khoản";
                        return BadRequest(response);
                    }
                }
            }

            response.success = false;
            response.message = "Không tìm thấy";
            response.error = "Không tìm thấy tài khoản";
            return NotFound(response);
        }

        //[Authorize(Policy = "AdminOnly")]
        [HttpPut]
        public async Task<ActionResult<ResponseData>> Restore(int id)
        {
            var response = new ResponseData();

            if (ModelState.IsValid)
            {
                var entity = await _AccountRepository.GetAsync(id);
                if (entity != null)
                {
                    var result = await _AccountRepository.RestoreAsync(id); // Không cần kiểu generic nữa
                    if (result) // Kiểm tra kết quả trả về từ dịch vụ
                    {
                        response.message = "Thành công";
                        response.data = "Tài khoản đã được khôi phục thành công";
                        return Ok(response);
                    }
                    else
                    {
                        response.success = false;
                        response.message = "Lỗi";
                        response.error = "Không thể khôi phục tài khoản";
                        return BadRequest(response);
                    }
                }
            }

            response.success = false;
            response.message = "Không tìm thấy";
            response.error = "Không tìm thấy tài khoản";
            return NotFound(response);
        }


        [HttpPost]
        // [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<ResponseData>> Create([FromBody] AccountDTO model)
        {
            var response = new ResponseData();

            if (!ModelState.IsValid)
            {
                response.success = false;
                response.message = "Yêu cầu không hợp lệ";
                response.error = "Dữ liệu không hợp lệ";
                response.errors = ModelState.Values.SelectMany(v => v.Errors)
                                                   .Select(e => e.ErrorMessage)
                                                   .ToList();
                return BadRequest(response);
            }

            // Kiểm tra xem Username đã tồn tại chưa, không phân biệt chữ hoa và chữ thường
            var existingAccount = await _AccountRepository.AnyAsync(a =>
                a.Username.ToLower() == model.Username.ToLower());

            if (existingAccount)
            {
                response.success = false;
                response.message = "Tên người dùng đã được sử dụng";
                response.error = "Tên người dùng đã được sử dụng, vui lòng chọn tên khác";
                return Conflict(response);  // Trả về mã lỗi 409 - Conflict
            }

            // Tạo Id mới
            try
            {
                var filter = (Expression<Func<Account, int>>)(x => x.Id);
                model.Id = await _AccountRepository.MaxIdAsync(filter) + 1;
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = "Lỗi khi tạo Id mới";
                response.error = $"Chi tiết lỗi: {ex.Message}";
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }

            // Map từ DTO sang Entity
            var newModel = new Account();
            try
            {
                _mapper.Map(model, newModel);
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = "Lỗi khi ánh xạ dữ liệu";
                response.error = $"Chi tiết lỗi: {ex.Message}";
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }

            // Băm mật khẩu và lưu vào PasswordHash
            var passwordHasher = new PasswordHasher<Account>();
            try
            {
                newModel.PasswordHash = passwordHasher.HashPassword(newModel, model.PasswordHash);
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = "Lỗi khi băm mật khẩu";
                response.error = $"Chi tiết lỗi: {ex.Message}";
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }

            // Thực hiện tạo mới trong repository
            try
            {
                var createdEntity = await _AccountRepository.CreateAsync(newModel);
                if (createdEntity == null)
                {
                    response.success = false;
                    response.message = "Lỗi trong quá trình tạo";
                    response.error = "Không thể tạo tài khoản";
                    return StatusCode(StatusCodes.Status500InternalServerError, response);
                }
            }
            catch (Exception ex)
            {
                response.success = false;
                response.message = "Lỗi khi lưu tài khoản";
                response.error = $"Chi tiết lỗi: {ex.Message}";
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }

            // Trả về phản hồi thành công nếu tạo mới thành công
            response.success = true;
            response.message = "Tạo mới thành công";
            response.data = newModel; // Trả về entity đã tạo thay vì model DTO
            return CreatedAtAction(nameof(Get), new { id = newModel.Id }, response);
        }





        [HttpDelete("delete/{id}")]
        public async Task<ActionResult<ResponseData>> DeleteAccount(int id)
        {
            var response = new ResponseData();

            if (ModelState.IsValid)
            {
                var account = await _AccountRepository.GetAsync(id);
                if (account != null)
                {
                    // Xóa liên kết trong bảng Role nếu có
                    var roles = await _context.Roles.Where(r => r.AccountId == id).ToListAsync();
                    foreach (var role in roles)
                    {
                        _context.Roles.Remove(role); // Xóa các bản ghi liên quan trong bảng Role
                    }

                    var result = await _AccountRepository.DeleteAsync(account);
                    if (result)
                    {
                        response.success = true;
                        response.message = "Thành công";
                        response.data = "Xóa tài khoản thành công";
                        return Ok(response);
                    }
                    else
                    {
                        response.success = false;
                        response.message = "Lỗi xóa";
                        response.error = "Không thể xóa tài khoản";
                        return BadRequest(response);
                    }
                }
                else
                {
                    response.success = false;
                    response.message = "Không tìm thấy tài khoản";
                    response.error = "Tài khoản không tồn tại";
                    return NotFound(response);
                }
            }

            response.success = false;
            response.message = "Dữ liệu không hợp lệ";
            response.error = "Model không hợp lệ";
            return BadRequest(response);
        }



        [HttpPut]
        //[Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<ResponseData>> Update([FromBody] AccountDTO model)
        {
            var response = new ResponseData();

            // Kiểm tra trạng thái hợp lệ của model
            if (!ModelState.IsValid)
            {
                response.success = false;
                response.message = "Yêu cầu không hợp lệ";
                response.error = "Dữ liệu không hợp lệ";
                response.errors = ModelState.Values.SelectMany(v => v.Errors)
                                                   .Select(e => e.ErrorMessage)
                                                   .ToList();
                return BadRequest(response);
            }

            var entity = await _AccountRepository.GetAsync(model.Id);
            if (entity != null)
            {
                // Kiểm tra trạng thái của tài khoản, chỉ cho phép cập nhật nếu Status = 1
                if (entity.Status != 1)
                {
                    response.success = false;
                    response.message = "Không thể cập nhật";
                    response.error = "Tài khoản không có trạng thái hợp lệ để cập nhật";
                    return BadRequest(response);
                }

                // Kiểm tra giá trị các trường trong model
                if (string.IsNullOrEmpty(model.Username) || string.IsNullOrEmpty(model.PasswordHash))
                {
                    response.success = false;
                    response.message = "Thông tin không đầy đủ";
                    response.error = "Tên người dùng hoặc mật khẩu không được để trống";
                    return BadRequest(response);
                }

                // Cập nhật tài khoản nếu mọi điều kiện hợp lệ
                _mapper.Map(model, entity);
                var updatedEntity = await _AccountRepository.UpdateAsync(entity);
                if (updatedEntity != null)
                {
                    response.success = true;
                    response.message = "Cập nhật thành công";
                    response.data = model;
                    return Ok(response);
                }
                else
                {
                    response.success = false;
                    response.message = "Lỗi khi cập nhật";
                    response.error = "Không thể thực hiện cập nhật tài khoản";
                    return StatusCode(StatusCodes.Status500InternalServerError, response);
                }
            }
            else
            {
                response.success = false;
                response.message = "Không tìm thấy tài khoản";
                response.error = "Tài khoản không tồn tại";
                return NotFound(response);
            }
        }



        [HttpPost]
        public async Task<ActionResult<ResponseData>> Login([FromBody] LoginModel model)
        {
            var response = new ResponseData();

            // Lấy tài khoản từ cơ sở dữ liệu và bao gồm thông tin Roles (ICollection)
            var account = await _context.Accounts
                .Include(a => a.Roles)// Bao gồm thông tin Roles liên quan đến Account
                .Where(a => a.Username == model.UserName)
                .FirstOrDefaultAsync();

            if (account == null)
            {
                // Nếu không tìm thấy tài khoản, trả về lỗi
                response.success = false;
                response.message = "Không có quyền truy cập";
                response.error = "Đăng nhập không thành công";
                return Unauthorized(response);
            }

            // Kiểm tra mật khẩu đã băm
            var passwordHasher = new PasswordHasher<Account>();
            var verificationResult = passwordHasher.VerifyHashedPassword(account, account.PasswordHash, model.Password);

            if (verificationResult == PasswordVerificationResult.Failed) // Nếu mật khẩu không khớp
            {
                response.success = false;
                response.message = "Không có quyền truy cập";
                response.error = "Đăng nhập không thành công";
                return Unauthorized(response);
            }

            // Kiểm tra Roles của tài khoản (Lấy tên của tất cả các vai trò)
            var roleNames = account.Roles.Select(r => r.Name).ToList(); // Lấy tất cả tên vai trò của tài khoản

            // Nếu bạn cần kiểm tra một vai trò cụ thể, ví dụ kiểm tra xem tài khoản có vai trò "Admin"
            bool isAdmin = roleNames.Contains("Employee");

            // Tạo token truy cập và refresh token
            var accessToken = _tokenGenerator.GenerateToken(account);
            var refreshToken = GenerateRefreshToken(); // Gọi phương thức tạo refresh token

            // Lưu refresh token vào cơ sở dữ liệu
            await _tokenGenerator.SaveRefreshToken(Guid.NewGuid().ToString(), refreshToken, account.Id);

            var loginResponse = new LoginResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                Username = account.Username,
                Email = account.Email,
                Phone = account.Phone,
                Role = account.Role
            };

            response.success = true;
            response.message = "Thành công";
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
                response.message = "Không có quyền truy cập";
                response.error = "Mã thông báo làm mới không hợp lệ hoặc đã hết hạn";
                return Unauthorized(response);
            }

            var accountId = savedRefreshToken.AccountId;
            var user = await _context.Accounts.FindAsync(accountId);

            if (user == null)
            {
                response.success = false;
                response.message = "Không có quyền truy cập";
                response.error = "Người dùng không tồn tại.";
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
            response.message = "Thành công";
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
                return Unauthorized(new { Message = "Mã thông báo làm mới không hợp lệ" });
            }

            // Lấy thông tin người dùng từ tài khoản
            var user = savedRefreshToken.Account;
            if (user == null)
            {
                return Unauthorized(new { Message = "Người dùng không tồn tại" });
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
            var authoClaims = new List<Claim>
    {
        new Claim("Id", user.Id.ToString()),
        new Claim("UserName", user.Username),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim(JwtRegisteredClaimNames.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Id == 1 ? "Admin" : "User")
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
                return Unauthorized(new { Message = "Mã thông báo không hợp lệ" });
            }

            return Ok(new { Message = "Mã thông báo hợp lệ" });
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
                response.message = "Không có quyền truy cập";
                response.error = "Mã thông báo làm mới không hợp lệ hoặc đã hết hạn";
                return Unauthorized(response);
            }

            // Nếu Refresh Token hợp lệ, bạn có thể trả về thông tin hoặc trạng thái thành công
            response.success = true;
            response.message = "Mã thông báo làm mới hợp lệ";
            return Ok(response);
        }


        [HttpPost]
        public IActionResult Logout()
        {
            var response = new ResponseData
            {
                message = "Đăng xuất thành công",
                data = new { message = "Đăng xuất thành công" }
            };
            return Ok(response);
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

