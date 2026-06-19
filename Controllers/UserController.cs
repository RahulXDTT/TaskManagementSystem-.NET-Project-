using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.DataAccessLayer.Models;
using TaskManagementSystem.Models;
using TaskManagementSystem.ServiceLayer;

namespace TaskManagementSystem.Controllers;

public class UserController : Controller
{
    private readonly ITMSService _service;

    public UserController(ITMSService service)
    {
        _service = service;
    }

    public IActionResult RegisterUser()
    {
        return View(new UserDetails());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult RegisterUser(UserDetails user)
    {
        if (!ModelState.IsValid)
        {
            return View(user);
        }

        try
        {
            User dalUser = new()
            {
                Username = user.Username,
                Password = user.Password,
                Email = user.Email
            };

            bool result = _service.RegisterUser(dalUser);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "User already exists with the same username or email.");
                return View(user);
            }

            TempData["SuccessMessage"] = "Registration successful. Please login.";
            return RedirectToAction(nameof(Login));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(user);
        }
    }

    public IActionResult UpdatePassword()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult UpdatePassword(int userId, string password)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8 || password.Length > 20)
        {
            ModelState.AddModelError(nameof(password), "Password must be between 8 and 20 characters.");
            return View();
        }

        try
        {
            bool result = _service.UpdatePassword(userId, password);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Unable to update password. Verify User ID.");
                return View();
            }

            TempData["SuccessMessage"] = "Password updated successfully.";
            return RedirectToAction(nameof(Login));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View();
        }
    }

    public IActionResult Login()
    {
        return View(new UserDetails());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(UserDetails user)
    {
        ModelState.Remove(nameof(UserDetails.Email));
        if (!ModelState.IsValid)
        {
            return View(user);
        }

        try
        {
            User? validUser = _service.ValidateUser(user.Username, user.Password);
            if (validUser is null)
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password.");
                return View(user);
            }

            HttpContext.Session.SetInt32("UserId", validUser.UserId);
            HttpContext.Session.SetString("Username", validUser.Username);

            return RedirectToAction("Index", "Task");
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(user);
        }
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }
}
