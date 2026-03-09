using Microsoft.AspNetCore.Mvc;
using MelvinMetalesMecanica.Data;
using MelvinMetalesMecanica.Models;
using System.Linq;
using System.Net.NetworkInformation;

namespace MelvinMetalesMecanica.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoginController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(LoginViewModel model)
        {
            var usuario = _context.Usuarios
                .FirstOrDefault(u => u.Correo == model.Correo && u.Password == model.Password);

            if (usuario == null)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Correo o contraseña incorrectos";
            return View();
        }

        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "login");
        }

        public IActionResult Registrar()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Registrar(RegistroViewModel model)
        {
            if (ModelState.IsValid)
            {
                var existe = _context.Usuarios.FirstOrDefault(u => u.Correo == model.Correo);

                if (existe != null)
                {
                    ViewBag.Error = "Este correo ya está registrado.";
                    return View(model);
                }

                Usuario nuevoUsuario = new Usuario
                {
                    Nombre = model.Nombre,
                    Correo = model.Correo,
                    Password = model.Password,
                    Rol = "Usuario",
                    Estado = "Activo"
                };

                _context.Usuarios.Add(nuevoUsuario);
                _context.SaveChanges();

                TempData["Mensaje"] = "Usuario registrado correctamente.";

                return RedirectToAction("Index", "Login");
            }

            return View(model);
        }
    }
}
