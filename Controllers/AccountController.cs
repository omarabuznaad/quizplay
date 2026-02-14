using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using quizplay3.Models;
using System;
using System.Threading.Tasks;

namespace quizplay3.Controllers
{
    [AllowAnonymous]
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _logger = logger;
        }

        // GET: /Account/auth_login_minimal
        [HttpGet]
        public IActionResult auth_login_minimal()
        {
            ViewBag.Message = TempData["Message"];
            return View("auth_login_minimal", new LoginViewModel());
        }

        // POST: /Account/auth_login_minimal
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> auth_login_minimal(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View("auth_login_minimal", model);

            var signInResult = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
            if (!signInResult.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "خطأ في بيانات الدخول");
                return View("auth_login_minimal", model);
            }

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                await _signInManager.SignOutAsync();
                ModelState.AddModelError(string.Empty, "حصل خطأ. حاول مرة أخرى.");
                return View("auth_login_minimal", model);
            }

            bool isAdmin = false;
            try
            {
                isAdmin = await _userManager.IsInRoleAsync(user, "Admin");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking roles for user {Email}", model.Email);
            }

            if (isAdmin)
                return RedirectToAction("index", "Admin");

            return RedirectToAction("Index", "Home");

        }

        // GET: /Account/auth_register_minimal
        [HttpGet]
        public IActionResult auth_register_minimal()
        {
            return View("auth_register_minimal", new RegisterViewModel());
        }

        // POST: /Account/auth_register_minimal
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> auth_register_minimal(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View("auth_register_minimal", model);

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                if (!await _roleManager.RoleExistsAsync("User"))
                    await _roleManager.CreateAsync(new IdentityRole("User"));

                await _userManager.AddToRoleAsync(user, "User");

                // توليد التوكن وعرضه في اللوج فقط (بدون إرسال إيميل)
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                var verifyLink = Url.Action("auth_verify_minimal", "Account", new { userId = user.Id, token }, Request.Scheme);
                _logger.LogInformation("Email verification link (Manual Copy): {Link}", verifyLink);

                TempData["Message"] = "Registration successful. Please contact admin to verify or check logs.";
                return RedirectToAction("auth_login_minimal");
            }

            foreach (var err in result.Errors)
                ModelState.AddModelError(string.Empty, err.Description);

            return View("auth_register_minimal", model);
        }

        // GET: /Account/auth_reset_minimal
        [HttpGet]
        public IActionResult auth_reset_minimal()
        {
            return View("auth_reset_minimal", new ResetPasswordViewModel());
        }

        // POST: /Account/ResetPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View("auth_reset_minimal", model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resetLink = Url.Action("auth_resetting_minimal", "Account", new { userId = user.Id, token }, Request.Scheme);
                _logger.LogInformation("Password reset link (Manual Copy): {Link}", resetLink);
            }

            // نظهر صفحة النجاح دائماً لأسباب أمنية
            return View("auth_resetting_minimal");
        }

        [HttpGet]
        public IActionResult auth_resetting_minimal(string userId, string token)
        {
            var vm = new ResetPasswordViewModel { Token = token ?? string.Empty, Email = string.Empty };
            return View("auth_resetting_minimal", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Resetting(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View("auth_resetting_minimal", model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return RedirectToAction("auth_login_minimal");

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (result.Succeeded)
            {
                TempData["Message"] = "Password reset successful. You can now log in.";
                return RedirectToAction("auth_login_minimal");
            }

            foreach (var err in result.Errors)
                ModelState.AddModelError(string.Empty, err.Description);

            return View("auth_resetting_minimal", model);
        }

        [HttpGet]
        public async Task<IActionResult> auth_verify_minimal(string userId, string token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token))
                return View("auth_404_minimal");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return View("auth_404_minimal");

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
            {
                TempData["Message"] = "Email confirmed. You can now log in.";
                return RedirectToAction("auth_login_minimal");
            }

            return View("auth_verify_minimal", new VerifyEmailViewModel { UserId = userId, Token = token, IsVerified = false });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("auth_login_minimal");
        }

        [HttpGet]
        public IActionResult auth_404_minimal() => View();
    }
}