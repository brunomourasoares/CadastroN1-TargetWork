using Cadastro.Interfaces;
using Cadastro.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cadastro.Controllers
{
    public class ClientsController : Controller
    {
        private readonly IClientViewModelService _clientViewModelService;
        public ClientsController(IClientViewModelService clientViewModelService)
        {
            _clientViewModelService = clientViewModelService;
        }

        // GET: Clients
        [HttpGet]
        public IActionResult Index()
        {
            var list = _clientViewModelService.GetAll();
            return View(list);
        }

        // GET: Clients/Details/5
        [HttpGet]
        public IActionResult Details(int id)
        {
            var viewModel = _clientViewModelService.Get(id);
            return View(viewModel);
        }

        // GET: Clients/Create
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }

        // POST: Clients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ClientViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception("Invalid model state");
                
                _clientViewModelService.Insert(viewModel);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                return View(viewModel);
            }
        }

        // GET: Clients/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var viewModel = _clientViewModelService.Get(id);
            return View(viewModel);
        }

        // POST: Clients/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ClientViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception("Invalid model state");
                
                _clientViewModelService.Update(viewModel);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                return View(viewModel);
            }
        }

        // GET: Clients/Delete/5
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var viewModel = _clientViewModelService.Get(id);
            return View(viewModel);
        }

        // POST: Clients/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception("Invalid model state");
                
                _clientViewModelService.Delete(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                var viewModel = _clientViewModelService.Get(id);
                return View(viewModel);
            }
        }
    }
}