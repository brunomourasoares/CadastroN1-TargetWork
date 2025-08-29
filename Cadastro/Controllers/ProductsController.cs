using Cadastro.Interfaces;
using Cadastro.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Cadastro.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IClientViewModelService _clientViewModelService;
        private readonly ICategoryViewModelService _categoryViewModelService;
        private readonly IProductViewModelService _productViewModelService;

        public ProductsController(IClientViewModelService clientViewModelService, ICategoryViewModelService categoryViewModelService, IProductViewModelService productViewModelService)
        {
            _clientViewModelService = clientViewModelService;
            _categoryViewModelService = categoryViewModelService;
            _productViewModelService = productViewModelService;
        }

        // GET: Products
        [HttpGet]
        public IActionResult Index()
        {
            var products = _productViewModelService.GetAll();
            var clients = _clientViewModelService.GetAll();
            var model = (Products: products, Clients: clients);
            return View(model);
        }

        // GET: Products/Details/5
        [HttpGet]
        public IActionResult Details(int id)
        {
            var product = _productViewModelService.Get(id);
            var client = _clientViewModelService.Get(id);
            var category = _categoryViewModelService.Get(id);
            var model = (Product: product, Client: client, Category: category);
            return View(model);
        }

        // GET: Products/Create
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Clients = _clientViewModelService.GetAll();
            ViewBag.Categories = _categoryViewModelService.GetAll();
            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ProductViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid) return View(viewModel);
                
                _productViewModelService.Insert(viewModel);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(viewModel);
            }
        }

        // GET: Products/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var viewModel = _productViewModelService.Get(id);
            ViewBag.Clients = _clientViewModelService.GetAll();
            ViewBag.Categories = _categoryViewModelService.GetAll();
            
            if (viewModel == null)
            {
                return NotFound();
            }

            return View(viewModel);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, ProductViewModel viewModel)
        {
            try
            {
                if (!ModelState.IsValid) return View(viewModel);
                _productViewModelService.Update(viewModel);

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(viewModel);
            }
        }

        // GET: Products/Delete/5
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var viewModel = _productViewModelService.Get(id);
            return View(viewModel);
        }

        // POST: Products/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _productViewModelService.Delete(id);

                    return RedirectToAction(nameof(Index));
                }

                var viewModel = _productViewModelService.Get(id);
                return View(viewModel);
            }
            catch
            {
                var viewModel = _productViewModelService.Get(id);
                return View(viewModel);
            }
        }
    }
}