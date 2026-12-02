
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using PetShop.Models;
using Microsoft.AspNetCore.Authorization;

namespace PetShop.Controllers
{
    public class AuthController : Controller
    {
        private readonly DbPetShopContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public AuthController(
            DbPetShopContext context,
            IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        // Página de login
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Validar login
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string login, string senha)
        {
            var usuario = await _context.Usuario
                .FirstOrDefaultAsync(u => u.Login == login);

            if (usuario == null)
            {
                ViewBag.Erro = "Login ou senha incorretos.";
                return View();
            }

            var resultado = _passwordHasher.VerifyHashedPassword(
                usuario,
                usuario.Senha,
                senha
            );

            if (resultado == PasswordVerificationResult.Failed)
            {
                ViewBag.Erro = "Login ou senha incorretos.";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, usuario.Login),
                new Claim(ClaimTypes.NameIdentifier,
                    usuario.Codigo.ToString())
            };

            var identidade = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identidade);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            return RedirectToAction("Index", "Home");
        }

        

        // Página de cadastro
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Cadastro()
        {
            return View();
        }

        // Cadastrar usuário
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastro(string login, string senha)
        {
            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(senha))
            {
                ViewBag.Erro = "Preencha todos os campos.";
                return View();
            }

            login = login.Trim();

            if (senha.Length < 6)
            {
                ViewBag.Erro = "A senha deve ter pelo menos 6 caracteres.";
                return View();
            }

            bool existe = await _context.Usuario
                .AnyAsync(u => u.Login == login);

            if (existe)
            {
                ViewBag.Erro = "Este login já está cadastrado.";
                return View();
            }

            var usuario = new Usuario
            {
                Login = login
            };

            usuario.Senha = _passwordHasher.HashPassword(
                usuario,
                senha
            );

            _context.Usuario.Add(usuario);
            await _context.SaveChangesAsync();

            return RedirectToAction("Login");
        }

        // Sair do sistema
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction("Login");
        }
    }
}
