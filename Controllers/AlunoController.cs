using Microsoft.AspNetCore.Mvc;
using SistemaAlunos.Models;
using System.Collections.Generic;

namespace SistemaAlunos.Controllers
{
    public class AlunoController : Controller
    {
        private static List<Aluno> lista = new List<Aluno>();

        public IActionResult Index()
        {
            return View(lista);
        }

        [HttpGet]
        public IActionResult Cadastro()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Cadastro(Aluno aluno)
        {
            if (!ModelState.IsValid)
            {
                return View(aluno);
            }

            lista.Add(aluno);
            return RedirectToAction("Index");
        }
    }
}