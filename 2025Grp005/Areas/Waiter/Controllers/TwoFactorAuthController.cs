using _2025Grp005.Controllers;
using _2025Grp005.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _2025Grp005.Areas.Waiter.Controllers
{
    [Authorize(Roles = "Waiter")]
    public class TwoFactorAuthController : Controller
    {
        private Db db = new Db();
        
        // GET: Waiter/TwoFactorAuth/Setup
        public ActionResult Setup(string returnUrl)
        {
            // Check if user is authenticated
            if (User == null || User.Identity == null || !User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }
            
            try
            {
                // Get current user
                string email = User.Identity.Name;
                User user = db.Users.FirstOrDefault(u => u.Email == email);
                
                if (user == null)
                {
                    return RedirectToAction("Login", "Account", new { area = "" });
                }
                
                // Check if 2FA is already enabled
                if (user.TwoFactorEnabled)
                {
                    ViewBag.Message = "Two-factor authentication is already enabled for your account.";
                    return View("Status");
                }
                
                // Generate a new secret key if one doesn't exist
                TwoFactorAuth tfa = db.TwoFactorAuth.FirstOrDefault(t => t.UserId == user.Id && t.IsActive);
                
                if (tfa == null)
                {
                    // Generate a new secret key using the helper method
                    string secretKey = GenerateSecretKey();
                    
                    tfa = new TwoFactorAuth
                    {
                        UserId = user.Id,
                        SecretKey = secretKey,
                        CreatedDate = DateTime.Now,
                        IsActive = true
                    };
                    
                    db.TwoFactorAuth.Add(tfa);
                    db.SaveChanges();
                }
                
                // Generate QR code for the secret key
                string qrCodeData = GenerateQrCodeData(user.Email, tfa.SecretKey);
                string qrCodeImageBase64 = GenerateQrCodeImage(qrCodeData);
                
                ViewBag.QrCodeImage = qrCodeImageBase64;
                ViewBag.SecretKey = FormatSecretKey(tfa.SecretKey);
                
                // Store the return URL in ViewBag to use it after setup
                ViewBag.ReturnUrl = returnUrl;
                
                return View();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while setting up two-factor authentication: " + ex.Message;
                return RedirectToAction("Index", "Waiter");
            }
        }
        
        // POST: Waiter/TwoFactorAuth/Verify
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Verify(string verificationCode, string returnUrl)
        {
            try
            {
                // Check if user is authenticated
                if (User == null || User.Identity == null || !User.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Login", "Account", new { area = "" });
                }
                
                // Get current user
                string email = User.Identity.Name;
                User user = db.Users.FirstOrDefault(u => u.Email == email);
                
                if (user == null)
                {
                    return RedirectToAction("Login", "Account", new { area = "" });
                }
                
                // Get the user's 2FA record
                TwoFactorAuth tfa = db.TwoFactorAuth.FirstOrDefault(t => t.UserId == user.Id && t.IsActive);
                
                if (tfa == null)
                {
                    TempData["Error"] = "Two-factor authentication is not set up for your account.";
                    return RedirectToAction("Setup");
                }
                
                // Verify the code using our helper method
                bool isValid = ValidateVerificationCode(tfa.SecretKey, verificationCode);
                
                if (isValid)
                {
                    // Enable 2FA for the user
                    user.TwoFactorEnabled = true;
                    tfa.LastUsedDate = DateTime.Now;
                    db.SaveChanges();
                    
                    // Store validation in session
                    Session["2FAValidated"] = true;
                    Session["2FAValidatedTime"] = DateTime.Now;
                    
                    TempData["Success"] = "Two-factor authentication has been successfully enabled for your account.";
                    
                    // Redirect to the return URL if provided
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    
                    return RedirectToAction("Status");
                }
                else
                {
                    TempData["Error"] = "Invalid verification code. Please try again.";
                    return RedirectToAction("Setup", new { returnUrl = returnUrl });
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while verifying: " + ex.Message;
                return RedirectToAction("Index", "Waiter");
            }
        }
        
        // GET: Waiter/TwoFactorAuth/Status
        public ActionResult Status()
        {
            try
            {
                // Check if user is authenticated
                if (User == null || User.Identity == null || !User.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Login", "Account", new { area = "" });
                }
                
                // Get current user
                string email = User.Identity.Name;
                User user = db.Users.FirstOrDefault(u => u.Email == email);
                
                if (user == null)
                {
                    return RedirectToAction("Login", "Account", new { area = "" });
                }
                
                ViewBag.TwoFactorEnabled = user.TwoFactorEnabled;
                
                return View();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred: " + ex.Message;
                return RedirectToAction("Index", "Waiter");
            }
        }
        
        // POST: Waiter/TwoFactorAuth/Disable
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Disable()
        {
            try
            {
                // Check if user is authenticated
                if (User == null || User.Identity == null || !User.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Login", "Account", new { area = "" });
                }
                
                // Get current user
                string email = User.Identity.Name;
                User user = db.Users.FirstOrDefault(u => u.Email == email);
                
                if (user == null)
                {
                    return RedirectToAction("Login", "Account", new { area = "" });
                }
                
                // Disable 2FA for the user
                user.TwoFactorEnabled = false;
                
                // Deactivate all 2FA records for the user
                var tfaRecords = db.TwoFactorAuth.Where(t => t.UserId == user.Id && t.IsActive);
                foreach (var tfa in tfaRecords)
                {
                    tfa.IsActive = false;
                }
                
                db.SaveChanges();
                
                TempData["Success"] = "Two-factor authentication has been disabled for your account.";
                return RedirectToAction("Status");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while disabling 2FA: " + ex.Message;
                return RedirectToAction("Status");
            }
        }
        
        // GET: Waiter/TwoFactorAuth/Validate
        public ActionResult Validate(string returnUrl)
        {
            try
            {
                // Check if user is authenticated
                if (User == null || User.Identity == null || !User.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Login", "Account", new { area = "" });
                }
                
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred: " + ex.Message;
                return RedirectToAction("Index", "Waiter");
            }
        }
        
        // POST: Waiter/TwoFactorAuth/Validate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Validate(string verificationCode, string returnUrl)
        {
            try
            {
                // Check if user is authenticated
                if (User == null || User.Identity == null || !User.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Login", "Account", new { area = "" });
                }
                
                // Get current user
                string email = User.Identity.Name;
                User user = db.Users.FirstOrDefault(u => u.Email == email);
                
                if (user == null)
                {
                    return RedirectToAction("Login", "Account", new { area = "" });
                }
                
                // Get the user's 2FA record
                TwoFactorAuth tfa = db.TwoFactorAuth.FirstOrDefault(t => t.UserId == user.Id && t.IsActive);
                
                if (tfa == null)
                {
                    TempData["Error"] = "Two-factor authentication is not set up for your account.";
                    return RedirectToAction("Setup");
                }
                
                // Verify the code
                bool isValid = ValidateVerificationCode(tfa.SecretKey, verificationCode);
                
                if (isValid)
                {
                    // Update last used date
                    tfa.LastUsedDate = DateTime.Now;
                    db.SaveChanges();
                    
                    // Store validation in session
                    Session["2FAValidated"] = true;
                    Session["2FAValidatedTime"] = DateTime.Now;
                    
                    // Redirect to the return URL or default page
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    else
                    {
                        return RedirectToAction("Index", "Waiter");
                    }
                }
                else
                {
                    TempData["Error"] = "Invalid verification code. Please try again.";
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = "An error occurred while validating: " + ex.Message;
                return RedirectToAction("Index", "Waiter");
            }
        }
        
        #region Helper Methods
        
        private string GenerateSecretKey()
        {
            // Generate a random 20-byte secret key
            byte[] secretKeyBytes = new byte[20];
            using (var rng = new System.Security.Cryptography.RNGCryptoServiceProvider())
            {
                rng.GetBytes(secretKeyBytes);
            }
            
            // Convert to Base32 for use with authenticator apps
            return Base32Encode(secretKeyBytes);
        }
        
        private string Base32Encode(byte[] data)
        {
            const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
            var bits = new System.Collections.BitArray(data.Length * 8, false);
            
            // Convert bytes to bits
            for (int i = 0; i < data.Length; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    bits[i * 8 + j] = (data[i] & (1 << (7 - j))) != 0;
                }
            }
            
            // Convert 5 bits at a time to base32
            var result = new System.Text.StringBuilder();
            for (int i = 0; i < bits.Length; i += 5)
            {
                int value = 0;
                for (int j = 0; j < 5; j++)
                {
                    if (i + j < bits.Length && bits[i + j])
                    {
                        value |= 1 << (4 - j);
                    }
                }
                result.Append(alphabet[value]);
            }
            
            return result.ToString();
        }
        
        private string GenerateQrCodeData(string email, string secretKey)
        {
            // Format: otpauth://totp/Label:user@example.com?secret=JBSWY3DPEHPK3PXP&issuer=YourAppName
            string appName = "TheFeastHouse";
            string label = HttpUtility.UrlEncode($"{appName}:{email}");
            string parameters = $"secret={secretKey}&issuer={HttpUtility.UrlEncode(appName)}";
            
            return $"otpauth://totp/{label}?{parameters}";
        }
        
        private string GenerateQrCodeImage(string data)
        {
            using (var qrGenerator = new QRCoder.QRCodeGenerator())
            {
                var qrCodeData = qrGenerator.CreateQrCode(data, QRCoder.QRCodeGenerator.ECCLevel.Q);
                using (var qrCode = new QRCoder.QRCode(qrCodeData))
                {
                    using (var bitmap = qrCode.GetGraphic(6))
                    {
                        using (var ms = new System.IO.MemoryStream())
                        {
                            bitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                            byte[] byteImage = ms.ToArray();
                            return "data:image/png;base64," + Convert.ToBase64String(byteImage);
                        }
                    }
                }
            }
        }
        
        private string FormatSecretKey(string secretKey)
        {
            // Format the secret key in groups of 4 for easier reading
            var result = new System.Text.StringBuilder();
            for (int i = 0; i < secretKey.Length; i += 4)
            {
                if (i > 0)
                {
                    result.Append(" ");
                }
                result.Append(secretKey.Substring(i, Math.Min(4, secretKey.Length - i)));
            }
            return result.ToString();
        }
        
        private bool ValidateVerificationCode(string secretKey, string verificationCode)
        {
            // Clean up the verification code
            verificationCode = verificationCode.Replace(" ", "").Replace("-", "");
            
            if (string.IsNullOrWhiteSpace(verificationCode) || verificationCode.Length != 6)
            {
                return false;
            }
            
            try
            {
                // Parse the verification code
                int code = int.Parse(verificationCode);
                
                // Get the current counter value (based on current time)
                long counter = GetCurrentCounter();
                
                // Check the code against the current counter and the previous/next counters
                // to account for clock skew
                for (int i = -2; i <= 2; i++)
                {
                    int expectedCode = CalculateCode(secretKey, counter + i);
                    if (expectedCode == code)
                    {
                        return true;
                    }
                }
                
                return false;
            }
            catch
            {
                return false;
            }
        }
        
        private long GetCurrentCounter()
        {
            // TOTP uses time-based counters (30-second intervals since Unix epoch)
            return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds / 30;
        }
        
        private int CalculateCode(string secretKey, long counter)
        {
            // Convert the counter to a byte array
            byte[] counterBytes = BitConverter.GetBytes(counter);
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(counterBytes);
            }
            
            // Pad to 8 bytes
            byte[] paddedCounter = new byte[8];
            Array.Copy(counterBytes, paddedCounter, counterBytes.Length);
            
            // Convert the secret key from Base32 to a byte array
            byte[] secretKeyBytes = Base32Decode(secretKey);
            
            // Compute the HMAC-SHA1 of the counter using the secret key
            using (var hmac = new System.Security.Cryptography.HMACSHA1(secretKeyBytes))
            {
                byte[] hash = hmac.ComputeHash(paddedCounter);
                
                // Get the offset into the hash
                int offset = hash[hash.Length - 1] & 0x0F;
                
                // Extract 4 bytes from the hash starting at the offset
                int binary = ((hash[offset] & 0x7F) << 24) |
                             ((hash[offset + 1] & 0xFF) << 16) |
                             ((hash[offset + 2] & 0xFF) << 8) |
                             (hash[offset + 3] & 0xFF);
                
                // Compute the 6-digit code
                return binary % 1000000;
            }
        }
        
        private byte[] Base32Decode(string input)
        {
            const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
            
            // Remove any whitespace or separators
            input = input.Trim().Replace(" ", "").Replace("-", "").ToUpper();
            
            // Calculate the output length
            int outputLength = input.Length * 5 / 8;
            byte[] result = new byte[outputLength];
            
            // Process 8 characters (40 bits) at a time to produce 5 bytes
            for (int i = 0; i < input.Length; i += 8)
            {
                int buffer = 0;
                int bitsLeft = 0;
                
                // Process up to 8 characters
                for (int j = 0; j < 8 && i + j < input.Length; j++)
                {
                    char c = input[i + j];
                    int value = alphabet.IndexOf(c);
                    
                    if (value < 0)
                    {
                        throw new ArgumentException("Invalid Base32 character: " + c);
                    }
                    
                    // Add 5 bits to the buffer
                    buffer <<= 5;
                    buffer |= value;
                    bitsLeft += 5;
                    
                    // If we have at least 8 bits, extract a byte
                    if (bitsLeft >= 8)
                    {
                        bitsLeft -= 8;
                        int index = (i * 5 + j * 5 - bitsLeft) / 8;
                        if (index < result.Length)
                        {
                            result[index] = (byte)((buffer >> bitsLeft) & 0xFF);
                        }
                    }
                }
            }
            
            return result;
        }
        
        #endregion
    }
} 