using Microsoft.AspNetCore.Mvc;
using _1721031008_BT1_4.Security;

namespace YourNamespace.Controllers  // Thay thế YourNamespace bằng tên không gian của bạn
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class EncryptionController : ControllerBase
    {
        private readonly Security _security;

        public EncryptionController()
        {
            _security = new Security();
        }

        [HttpPost]
        public IActionResult Encrypt([FromBody] EncryptRequest request)
        {
            if (string.IsNullOrEmpty(request.PlainText) || string.IsNullOrEmpty(request.Key))
            {
                return BadRequest("Plain text and key cannot be empty.");
            }

            var encryptedText = _security.Encrypt(request.PlainText, request.Key);
            return Ok(new { EncryptedText = encryptedText });
        }

        [HttpPost]
        public IActionResult Decrypt([FromBody] DecryptRequest request)
        {
            if (string.IsNullOrEmpty(request.CipherText) || string.IsNullOrEmpty(request.Key))
            {
                return BadRequest("Cipher text and key cannot be empty.");
            }

            var decryptedText = _security.Decrypt(request.CipherText, request.Key);
            return Ok(new { DecryptedText = decryptedText });
        }
    }

    public class EncryptRequest
    {
        public string PlainText { get; set; }
        public string Key { get; set; }
    }

    public class DecryptRequest
    {
        public string CipherText { get; set; }
        public string Key { get; set; }
    }
}
