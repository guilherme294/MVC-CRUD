using System.Diagnostics;
using System.Runtime.Intrinsics.X86;
using CrudUsuariosStoredProcedure.Data;
using CrudUsuariosStoredProcedure.Models;
using Microsoft.AspNetCore.Mvc;

namespace CrudUsuariosStoredProcedure.Controllers
{
    public class HomeController : Controller
    {
        private readonly DataAccess _dataAccess;
        public HomeController(DataAccess dattaAccess)
        {
            _dataAccess = dattaAccess;
        }

        public IActionResult Index()
        {
            try
            {
                var usuarios = _dataAccess.ListarUsuarios();
                return View(usuarios);
            }
            catch (Exception ex)
            {
                TempData["MensagemErro"] = "Ocorreu um erro na criação do usuário!";

                return View();
            }

        }

        public IActionResult Cadastrar() 
        {
            return View();
        }

        public IActionResult Editar(int id)
        {
            var usuario = _dataAccess.BuscarUsuarioPorId(id);

            return View(usuario);
        }

        public IActionResult Detalhes(int id) 
        {
            var usuario = _dataAccess.BuscarUsuarioPorId(id);
            return View(usuario);
        }

        public IActionResult Remover(int id) 
        {
            var result = _dataAccess.Remover(id);

            if (result)
            {
                TempData["MensagemSucesso"] = "Usuário removido com sucesso!";

            }
            else
            {
                TempData["MensagemErro"] = "Ocorreu um erro na remoção do usuário!";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Cadastrar(Usuario usuario) 
        {
            if (ModelState.IsValid)
            {
                var result = _dataAccess.Cadastrar(usuario);

                if (result) 
                {
                    TempData["MensagemSucesso"] = "Usuário criado com sucesso!";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["MensagemErro"] = "Ocorreu um erro na criação do Usuário!";
                    return RedirectToAction("Index");
                }
            }
            else
            {
                
                return View(usuario);   
            }
        }

        [HttpPost]
        public IActionResult Editar(Usuario usuario) 
        {
            if (ModelState.IsValid) 
            {
                var result = _dataAccess.Editar(usuario);
                if (result) 
                {
                    TempData["MensagemSucesso"] = "Usuário editado com sucesso!";
                    return RedirectToAction("Index");
                }
                else
            {
                    TempData["MensagemErro"] = "Ocorreu um erro na edição do Usuário!";
                    return View(usuario);
                }

            }
            else 
            {
                TempData["MensagemErro"] = "Ocorreu um erro na edição do Usuário!";
                return View(usuario); 
            }
        }
    }
}
