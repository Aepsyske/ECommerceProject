using ECommerceBL.Services.Interface;
using ECommerceBL.ViewModels.ProductVM;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Threading.Tasks;

namespace ECommercePL.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<ActionResult> Index(int pageIndex = 1)
        {
            int pageSize = 4;
            var products = await _productService.GetProductsAsync(pageIndex, pageSize);
            ViewBag.Categories = await _categoryService.GetCategoriesAsync();
            return View(products);
        }

        public async Task<ActionResult> ProductDetails(int id)
        {
            var product = await _productService.GetProductAsync(id);
            if (product is null)
            {
                TempData["ErrorMessage"] = "Product not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }

        public async Task<ActionResult> GetProductByCategory(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid ID";
                return RedirectToAction(nameof(Index));
            }

            var products = await _productService.GetProductsByCategoryAsync(id);
            ViewBag.CategoryID = id;
            return View(products);
        }

        public async Task<ActionResult> Add()
        {
            ViewBag.Categories = new SelectList(await _categoryService.GetCategoriesAsync(), "ID", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddProduct(AddProductViewModel addProduct)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(await _categoryService.GetCategoriesAsync(), "ID", "Name");
                ModelState.AddModelError("MissingCredentials", "Check Missing Fields");
                return View("Add", addProduct);
            }

            var success = await _productService.AddProductAsync(addProduct);
            if (!success)
            {
                ViewBag.Categories = new SelectList(await _categoryService.GetCategoriesAsync(), "ID", "Name");
                TempData["ErrorMessage"] = "Failed to add product.";
                return View("Add", addProduct);
            }

            TempData["SuccessMessage"] = "Product Added Successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<ActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid ID";
                return RedirectToAction(nameof(Index));
            }

            var product = await _productService.GetProductAsync(id);
            if (product is null)
            {
                TempData["ErrorMessage"] = "Product not found.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.ProductID = id;
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirm(int id)
        {
            var success = await _productService.DeleteProductAsync(id);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] =
                success ? "Product Deleted Successfully!" : "Failed to delete product.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<ActionResult> Update(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Invalid ID";
                return RedirectToAction(nameof(Index));
            }

            var product = await _productService.GetProductToUpdateAsync(id);
            if (product is null)
            {
                TempData["ErrorMessage"] = "Product not found.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Categories = new SelectList(await _categoryService.GetCategoriesAsync(), "ID", "Name");
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Update(int id, UpdateProductViewModel updateProduct)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(await _categoryService.GetCategoriesAsync(), "ID", "Name");
                ModelState.AddModelError("MissingCredentials", "Check Missing Fields");
                return View(updateProduct);
            }

            var success = await _productService.UpdateProductAsync(id, updateProduct);
            if (!success)
            {
                ViewBag.Categories = new SelectList(await _categoryService.GetCategoriesAsync(), "ID", "Name");
                TempData["ErrorMessage"] = "Product not found or update failed.";
                return View(updateProduct);
            }

            TempData["SuccessMessage"] = "Product Updated Successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}