using EmployeeManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.EntityFrameworkCore;
using SQLitePCL;
using System.CodeDom;

namespace EmployeeManagement.Controllers

{

    [Authorize]
    public class UsersController : Controller
    {
        private readonly UserManager<IdentityUser> _usermanager;
        private readonly RoleManager<IdentityRole> _rolemanager;
        private readonly SignInManager<IdentityUser> _signInmanager;
        private readonly ApplicationDbContext _context;

        public UsersController(ApplicationDbContext context,UserManager<IdentityUser> userManager, RoleManager<IdentityRole> rolemanager, SignInManager<IdentityUser> signInManager)
        {
            _rolemanager = rolemanager;

            _signInmanager = signInManager;

            _usermanager = userManager;

            _context = context;
        }

        public async Task<ActionResult>Index()
        {
            var users = await _context.Users.ToListAsync();

            return View(users);
        }
    }
}
