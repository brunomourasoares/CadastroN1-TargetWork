using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cadastro.Interfaces;
using Cadastro.ViewModels;

namespace Cadastro.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ICategoryViewModelService _categoryViewModelService;
        
        public CategoriesController(ICategoryViewModelService categoryViewModelService)
        {
            _categoryViewModelService = categoryViewModelService;
        }

        // GET: CategoriesController
        [HttpGet]
        public IActionResult Index()
        {
            var list = _categoryViewModelService.GetAll();
            return View(list);
        }

        // GET: CategoriesController/Details/5
        [HttpGet]
        public IActionResult Details(int id)
        {
            var viewModel = _categoryViewModelService.Get(id);
            return View(viewModel);
        }

        // GET: CategoriesController/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: CategoriesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CategoryViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception("Invalid model state");
                
                _categoryViewModelService.Insert(viewModel);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                return View(viewModel);
            }
        }

        // GET: CategoriesController/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var viewModel = _categoryViewModelService.Get(id);
            return View(viewModel);
        }

        // POST: CategoriesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CategoryViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception("Invalid model state");
                
                _categoryViewModelService.Update(viewModel);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                return View(viewModel);
            }
        }

        // GET: CategoriesController/Delete/5
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var viewModel = _categoryViewModelService.Get(id);
            return View(viewModel);
        }

        // POST: CategoriesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                if (!ModelState.IsValid) throw new Exception("Invalid model state");

                _categoryViewModelService.Delete(id);
                 return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                var viewModel = _categoryViewModelService.Get(id);
                return View(viewModel);
            }
        }
    }
}
