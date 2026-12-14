using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

public class AccountController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;

    public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    // ----- Register -----
    public IActionResult Register() => View();

    [HttpPost]
    public async Task<IActionResult> Register(string email, string password, string confirmPassword)
    {
        //kiểm tra password và confirmPassword có giống nhau không
        if (password != confirmPassword)
        {
            //nếu không giống nhau thì thêm lỗi vào ModelState và trả về View
            ModelState.AddModelError(string.Empty, "Passwords do not match.");
            return View();
        }
        //tạo user mới với email và password
        var user = new IdentityUser { UserName = email, Email = email };
        // gọi phương thức CreateAsync của UserManager để tạo user mới
        var result = await _userManager.CreateAsync(user, password);
        // nếu tạo user thành công thì đăng nhập user và chuyển hướng đến trang chủ
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "User");      // role mặc định

            // đăng nhập user
            await _signInManager.SignInAsync(user, isPersistent: false);
            // chuyển hướng đến trang chủ
            return RedirectToAction("Index", "Home");
        }
        // nếu tạo user không thành công thì hiển thị lỗi và trả về View
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
        return View();
    }

    // ----- Login -----
    public IActionResult Login() => View();

    [HttpPost]
    public async Task<IActionResult> Login(string email, string password, bool rememberMe)
    {
        // gọi phương thức PasswordSignInAsync của SignInManager để đăng nhập user
        var result = await _signInManager.PasswordSignInAsync(email, password, rememberMe, lockoutOnFailure: false);
        // nếu đăng nhập thành công thì chuyển hướng đến trang chủ
        if (result.Succeeded)
        {
            return RedirectToAction("Index", "Home");
        }
        // nếu đăng nhập không thành công thì thêm lỗi vào ModelState và trả về View
        ModelState.AddModelError(string.Empty, "Invalid login attempt.");
        return View();
    }

    // ----- Logout -----
    public async Task<IActionResult> Logout()
    {
        // gọi phương thức SignOutAsync của SignInManager để đăng xuất user
        await _signInManager.SignOutAsync();
        // chuyển hướng đến trang chủ
        return RedirectToAction("Index", "Home");
    }

    // ----- Access denied -----
    public IActionResult AccessDenied() => View();
}
