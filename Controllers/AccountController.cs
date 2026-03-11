using Dashboard.Data;
using Dashboard.Models;
using Dashboard.Services;
using Dashboard.ViewModels.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System.Security.Claims;

namespace Dashboard.Controllers
{
    [Authorize]
    [Route("Account/[action]")]
    public class AccountController : Controller
    {
        private readonly IUserSessionService _sessionService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IStringLocalizer<AccountController> _localizer;
        private readonly ILogger<AccountController> _logger;
        

        public AccountController(
           IUserSessionService sessionService,
              UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            RoleManager<IdentityRole> roleManager,
            IStringLocalizer<AccountController> localizer,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _localizer = localizer;
            _logger = logger;
            _sessionService = sessionService;

        }

        #region Authentication Actions
[Authorize(Roles = "Admin")]
[HttpGet]
public async Task<IActionResult> Index(string searchString, string sortOrder, 
    string roleFilter, string statusFilter, int? pageNumber)
{
    ViewData["CurrentSort"] = sortOrder;
    ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
    ViewData["EmailSortParm"] = sortOrder == "email" ? "email_desc" : "email";
    ViewData["DateSortParm"] = sortOrder == "date" ? "date_desc" : "date";
    ViewData["CurrentFilter"] = searchString;
    ViewData["RoleFilter"] = roleFilter;
    ViewData["StatusFilter"] = statusFilter;

    var users = _userManager.Users.AsQueryable();

    // Apply search filter
    if (!String.IsNullOrEmpty(searchString))
    {
        users = users.Where(u => u.Email.Contains(searchString) 
            || u.FirstName.Contains(searchString) 
            || u.LastName.Contains(searchString));
    }

    // Apply status filter
    if (!String.IsNullOrEmpty(statusFilter))
    {
        if (statusFilter == "active")
            users = users.Where(u => u.IsActive);
        else if (statusFilter == "inactive")
            users = users.Where(u => !u.IsActive);
    }

    // Get all users for statistics
    var allUsers = await _userManager.Users.ToListAsync();
    ViewBag.TotalUsers = allUsers.Count;
    ViewBag.ActiveUsers = allUsers.Count(u => u.IsActive);
    ViewBag.NewUsersThisMonth = allUsers.Count(u => u.CreatedAt >= DateTime.UtcNow.AddMonths(-1));
    
    // Count admins
    var adminUsers = new List<ApplicationUser>();
    foreach (var user in allUsers)
    {
        if (await _userManager.IsInRoleAsync(user, "Admin"))
            adminUsers.Add(user);
    }
    ViewBag.AdminCount = adminUsers.Count;

    // Apply sorting
    switch (sortOrder)
    {
        case "name_desc":
            users = users.OrderByDescending(u => u.FirstName);
            break;
        case "email":
            users = users.OrderBy(u => u.Email);
            break;
        case "email_desc":
            users = users.OrderByDescending(u => u.Email);
            break;
        case "date":
            users = users.OrderBy(u => u.CreatedAt);
            break;
        case "date_desc":
            users = users.OrderByDescending(u => u.CreatedAt);
            break;
        default:
            users = users.OrderBy(u => u.FirstName);
            break;
    }

    int pageSize = 10;
    var userList = new List<UserViewModels>();

    foreach (var user in await users.ToListAsync())
    {
        var roles = await _userManager.GetRolesAsync(user);
        
        // Apply role filter
        if (!String.IsNullOrEmpty(roleFilter) && !roles.Contains(roleFilter))
            continue;

        userList.Add(new UserViewModels
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            LastLoginAt = user.LastLoginAt,
            Roles = roles.ToList()
        });
    }

    return View(PaginatedList<UserViewModels>.Create(userList.AsQueryable(), pageNumber ?? 1, pageSize));
}
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Culture = System.Threading.Thread.CurrentThread.CurrentCulture.Name,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Assign default "User" role
                    if (!await _roleManager.RoleExistsAsync("User"))
                    {
                        await _roleManager.CreateAsync(new IdentityRole("User"));
                    }
                    await _userManager.AddToRoleAsync(user, "User");

                    _logger.LogInformation("User created a new account with password.");

                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }
#region Authentication Actions

// ... your existing Login, Register, Logout actions ...

[HttpGet]
[AllowAnonymous]
public IActionResult AccessDenied()
{
    // You can pass additional data to the view if needed
    var returnUrl = Request.Query["ReturnUrl"].ToString();
    
    // Log access denied attempts (optional)
    if (User.Identity.IsAuthenticated)
    {
        var userName = User.Identity.Name;
        var userRoles = string.Join(", ", ((ClaimsIdentity)User.Identity).Claims
            .Where(c => c.Type == ClaimTypes.Role)
            .Select(c => c.Value));
        
        _logger.LogWarning($"Access denied for user {userName} with roles [{userRoles}] attempting to access: {returnUrl}");
    }
    else
    {
        _logger.LogWarning($"Access denied for anonymous user attempting to access: {returnUrl}");
    }
    
    return View();
}

#endregion
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, _localizer["Invalid login attempt."].Value);
                    return View(model);
                }

                if (!user.IsActive)
                {
                    ModelState.AddModelError(string.Empty, _localizer["Your account is deactivated. Please contact administrator."].Value);
                    return View(model);
                }

                // Check concurrent sessions
                var activeSessions = await _sessionService.GetActiveSessionsCountAsync(user.Id);
                if (activeSessions >= 3)
                {
                    ModelState.AddModelError(string.Empty, _localizer["You have reached the maximum number of concurrent sessions (3). Please end another session first."].Value);
                    return View(model);
                }

                // Ensure session is started BEFORE authentication
                await HttpContext.Session.LoadAsync();
                var preLoginSessionId = HttpContext.Session.Id;
                if (string.IsNullOrEmpty(preLoginSessionId))
                {
                    HttpContext.Session.SetString("init", DateTime.UtcNow.Ticks.ToString());
                    await HttpContext.Session.CommitAsync();
                    preLoginSessionId = HttpContext.Session.Id;
                }

                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    // Regenerate session after login to get a new session ID
                    await HttpContext.Session.LoadAsync();
                    HttpContext.Session.Clear();
                    await HttpContext.Session.CommitAsync();
                    // Set a value to force session creation
                    HttpContext.Session.SetString("init", DateTime.UtcNow.Ticks.ToString());
                    await HttpContext.Session.CommitAsync();
                    var sessionId = HttpContext.Session.Id;

                    // Update security stamp
                    await _userManager.UpdateSecurityStampAsync(user);

                    // Mark this as a new session for the middleware
                    HttpContext.Items["IsNewSession"] = true;
                    HttpContext.Items["SessionCreated"] = DateTime.UtcNow;

                    var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
                    var userAgent = Request.Headers["User-Agent"].ToString();

                    // Create session record in database with the new session ID
                    await _sessionService.CreateSessionAsync(user.Id, sessionId, ipAddress, userAgent);

                    // Update user's culture preference and last login
                    user.Culture = System.Threading.Thread.CurrentThread.CurrentCulture.Name;
                    user.LastLoginAt = DateTime.UtcNow;
                    await _userManager.UpdateAsync(user);

                    _logger.LogInformation($"User {user.Email} logged in successfully. Session ID: {sessionId}");

                    // Force session to be saved
                    await HttpContext.Session.CommitAsync();

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    return RedirectToAction("Index", "Home");
                }

                if (result.IsLockedOut)
                {
                    _logger.LogWarning($"User {user.Email} account locked out.");
                    return View("Lockout");
                }

                if (result.RequiresTwoFactor)
                {
                    return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = model.RememberMe });
                }

                ModelState.AddModelError(string.Empty, _localizer["Invalid login attempt."].Value);
                return View(model);
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var sessionId = HttpContext.Session.Id;

                if (!string.IsNullOrEmpty(sessionId))
                {
                    // End the current session
                    await _sessionService.EndSessionAsync(sessionId);
                    _logger.LogInformation($"Session {sessionId} ended for user {userId}");
                }

                // Sign out the user
                await _signInManager.SignOutAsync();

                // Clear session
                HttpContext.Session.Clear();

                _logger.LogInformation($"User {userId} logged out successfully.");
                TempData["SuccessMessage"] = _localizer["You have been logged out successfully."].Value;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> MySessions()
        {
            var userId = _userManager.GetUserId(User);
            var currentSessionId = HttpContext.Session.Id;

            var sessions = await _sessionService.GetUserSessionsAsync(userId);

            // Mark the current session in the list
            ViewBag.CurrentSessionId = currentSessionId;
            ViewBag.ActiveSessionsCount = sessions.Count(s => s.IsActive);

            return View(sessions);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EndSession(string sessionId)
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var currentSessionId = HttpContext.Session.Id;

                // Prevent ending current session from this page
                if (sessionId == currentSessionId)
                {
                    TempData["ErrorMessage"] = _localizer["You cannot end your current session. Use Logout instead."].Value;
                    return RedirectToAction(nameof(MySessions));
                }

                var session = await _sessionService.GetSessionAsync(sessionId);

                if (session == null)
                {
                    TempData["ErrorMessage"] = _localizer["Session not found."].Value;
                    return RedirectToAction(nameof(MySessions));
                }

                // Verify the session belongs to the current user
                if (session.UserId != userId)
                {
                    _logger.LogWarning($"User {userId} attempted to end session {sessionId} belonging to another user");
                    TempData["ErrorMessage"] = _localizer["You are not authorized to end this session."].Value;
                    return RedirectToAction(nameof(MySessions));
                }

                if (!session.IsActive)
                {
                    TempData["ErrorMessage"] = _localizer["This session is already ended."].Value;
                    return RedirectToAction(nameof(MySessions));
                }

                await _sessionService.EndSessionAsync(sessionId);

                _logger.LogInformation($"User {userId} ended session {sessionId}");
                TempData["SuccessMessage"] = _localizer["Session ended successfully."].Value;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ending session");
                TempData["ErrorMessage"] = _localizer["An error occurred while ending the session."].Value;
            }

            return RedirectToAction(nameof(MySessions));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EndAllOtherSessions()
        {
            try
            {
                var userId = _userManager.GetUserId(User);
                var currentSessionId = HttpContext.Session.Id;

                // Get count of other active sessions before ending them
                var sessions = await _sessionService.GetUserSessionsAsync(userId);
                var otherActiveSessions = sessions.Count(s => s.IsActive && s.SessionId != currentSessionId);

                if (otherActiveSessions == 0)
                {
                    TempData["InfoMessage"] = _localizer["No other active sessions found."].Value;
                    return RedirectToAction(nameof(MySessions));
                }

                // End all other sessions
                await _sessionService.EndAllUserSessionsAsync(userId, currentSessionId);

                _logger.LogInformation($"User {userId} ended {otherActiveSessions} other sessions");
                TempData["SuccessMessage"] = string.Format(_localizer["{0} other session(s) ended successfully."].Value, otherActiveSessions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error ending all other sessions");
                TempData["ErrorMessage"] = _localizer["An error occurred while ending sessions."].Value;
            }

            return RedirectToAction(nameof(MySessions));
        }

        [HttpGet]
        public async Task<IActionResult> SessionDetails(string sessionId)
        {
            var userId = _userManager.GetUserId(User);
            var session = await _sessionService.GetSessionAsync(sessionId);

            if (session == null || session.UserId != userId)
            {
                return NotFound();
            }

            return PartialView("_SessionDetails", session);
        }

        [HttpGet]
        public async Task<IActionResult> GetActiveSessionsCount()
        {
            var userId = _userManager.GetUserId(User);
            var count = await _sessionService.GetActiveSessionsCountAsync(userId);
            return Json(new { count });
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(user);
            var model = new UserDetailsViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                City = user.City,
                Country = user.Country,
                DateOfBirth = user.DateOfBirth,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt,
                LastLoginAt = user.LastLoginAt,
                EmailConfirmed = user.EmailConfirmed,
                PhoneNumberConfirmed = user.PhoneNumberConfirmed,
                TwoFactorEnabled = user.TwoFactorEnabled,
                AccessFailedCount = user.AccessFailedCount,
                Roles = roles.ToList()
            };

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new CreateUserViewModel();

            // Get all available roles
            var roles = await _roleManager.Roles.ToListAsync();
            model.AvailableRoles = roles.Select(r => new RoleViewModel
            {
                Id = r.Id,
                Name = r.Name,
                Selected = false
            }).ToList();

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    PhoneNumber = model.PhoneNumber,
                    Address = model.Address,
                    City = model.City,
                    Country = model.Country,
                    DateOfBirth = model.DateOfBirth,
                    IsActive = model.IsActive,
                    CreatedAt = DateTime.UtcNow,
                    Culture = "en-US"
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Assign selected roles
                    if (model.SelectedRoles.Any())
                    {
                        await _userManager.AddToRolesAsync(user, model.SelectedRoles);
                    }
                    else
                    {
                        // Assign default User role if no roles selected
                        if (!await _roleManager.RoleExistsAsync("User"))
                        {
                            await _roleManager.CreateAsync(new IdentityRole("User"));
                        }
                        await _userManager.AddToRoleAsync(user, "User");
                    }

                    _logger.LogInformation("Admin created a new user account.");
                    TempData["SuccessMessage"] = _localizer["User created successfully"].Value;
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // Reload available roles
            var roles = await _roleManager.Roles.ToListAsync();
            model.AvailableRoles = roles.Select(r => new RoleViewModel
            {
                Id = r.Id,
                Name = r.Name,
                Selected = model.SelectedRoles.Contains(r.Name)
            }).ToList();

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var userRoles = await _userManager.GetRolesAsync(user);
            var allRoles = await _roleManager.Roles.ToListAsync();

            var model = new EditUserViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                City = user.City,
                Country = user.Country,
                DateOfBirth = user.DateOfBirth,
                IsActive = user.IsActive,
                SelectedRoles = userRoles.ToList(),
                AvailableRoles = allRoles.Select(r => new RoleViewModel
                {
                    Id = r.Id,
                    Name = r.Name,
                    Selected = userRoles.Contains(r.Name)
                }).ToList()
            };

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(model.Id);
                if (user == null)
                {
                    return NotFound();
                }

                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.Email = model.Email;
                user.UserName = model.Email;
                user.PhoneNumber = model.PhoneNumber;
                user.Address = model.Address;
                user.City = model.City;
                user.Country = model.Country;
                user.DateOfBirth = model.DateOfBirth;
                user.IsActive = model.IsActive;

                var result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    // Update roles
                    var userRoles = await _userManager.GetRolesAsync(user);
                    var rolesToAdd = model.SelectedRoles.Except(userRoles).ToList();
                    var rolesToRemove = userRoles.Except(model.SelectedRoles).ToList();

                    if (rolesToAdd.Any())
                    {
                        await _userManager.AddToRolesAsync(user, rolesToAdd);
                    }

                    if (rolesToRemove.Any())
                    {
                        await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
                    }

                    TempData["SuccessMessage"] = _localizer["User updated successfully"].Value;
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // Reload available roles
            var roles = await _roleManager.Roles.ToListAsync();
            model.AvailableRoles = roles.Select(r => new RoleViewModel
            {
                Id = r.Id,
                Name = r.Name,
                Selected = model.SelectedRoles.Contains(r.Name)
            }).ToList();

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Prevent deleting yourself
            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["ErrorMessage"] = _localizer["You cannot delete your own account"].Value ;
                return RedirectToAction(nameof(Index));
            }

            var model = new DeleteUserViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email
            };

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Prevent deleting yourself
            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["ErrorMessage"] = _localizer["You cannot delete your own account"].Value;
                return RedirectToAction(nameof(Index));
            }

            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = _localizer["User deleted successfully"].Value;
            }
            else
            {
                TempData["ErrorMessage"] = _localizer["Error deleting user"].Value;
            }

            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> ChangePassword(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var model = new ChangePasswordViewModel
            {
                UserId = user.Id,
                Email = user.Email
            };

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByIdAsync(model.UserId);
                if (user == null)
                {
                    return NotFound();
                }

                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var result = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);

                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = _localizer["Password changed successfully"].Value;
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // Prevent deactivating yourself
            if (user.Id == _userManager.GetUserId(User))
            {
                TempData["ErrorMessage"] = _localizer["You cannot change your own status"].Value;
                return RedirectToAction(nameof(Index));
            }

            user.IsActive = !user.IsActive;
            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                var status = user.IsActive ? "activated" : "deactivated";
                TempData["SuccessMessage"] = _localizer[$"User {status} successfully"].Value;
            }

            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Role Management

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Roles()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            return View(roles);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRole(string roleName)
        {
            if (!string.IsNullOrWhiteSpace(roleName))
            {
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    await _roleManager.CreateAsync(new IdentityRole(roleName.Trim()));
                    TempData["SuccessMessage"] = _localizer["Role created successfully"].Value;
                }
                else
                {
                    TempData["ErrorMessage"] = _localizer["Role already exists"].Value;
                }
            }
            return RedirectToAction(nameof(Roles));
        }
#region Profile Management

[HttpGet]
public async Task<IActionResult> Profile()
{
    var user = await _userManager.GetUserAsync(User);
    if (user == null)
    {
        return NotFound();
    }

    var model = new ProfileViewModel
    {
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email,
        PhoneNumber = user.PhoneNumber,
        Address = user.Address,
        City = user.City,
        Country = user.Country,
        DateOfBirth = user.DateOfBirth
    };

    return View(model);
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Profile(ProfileViewModel model)
{
    if (ModelState.IsValid)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return NotFound();
        }

        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
        user.PhoneNumber = model.PhoneNumber;
        user.Address = model.Address;
        user.City = model.City;
        user.Country = model.Country;
        user.DateOfBirth = model.DateOfBirth;

        var result = await _userManager.UpdateAsync(user);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = _localizer["Profile updated successfully"].Value;
            return RedirectToAction(nameof(Profile));
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
    }

    return View(model);
}

#endregion
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRole(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role != null)
            {
                // Check if role has users
                var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name);
                if (usersInRole.Any())
                {
                    TempData["ErrorMessage"] = _localizer["Cannot delete role that has users assigned"].Value;
                }
                else
                {
                    await _roleManager.DeleteAsync(role);
                    TempData["SuccessMessage"] = _localizer["Role deleted successfully"].Value;
                }
            }
            return RedirectToAction(nameof(Roles));
        }

        #endregion

        #region Helpers

        private IActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
        }

        #endregion
    }

    // Pagination helper class
    public class PaginatedList<T> : List<T>
    {
        public int PageIndex { get; private set; }
        public int TotalPages { get; private set; }

        public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
        {
            PageIndex = pageIndex;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);

            this.AddRange(items);
        }

        public bool HasPreviousPage => PageIndex > 1;
        public bool HasNextPage => PageIndex < TotalPages;

        public static PaginatedList<T> Create(IQueryable<T> source, int pageIndex, int pageSize)
        {
            var count = source.Count();
            var items = source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            return new PaginatedList<T>(items, count, pageIndex, pageSize);
        }
    }
}