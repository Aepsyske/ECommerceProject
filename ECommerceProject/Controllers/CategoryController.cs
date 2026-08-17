using ECommerceBL.Services.Interface;
using ECommerceBL.ViewModels.CategoryVM;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ECommercePL.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }
        public async Task<ActionResult> Index()
        {
            var Category = await _categoryService.GetCategoriesAsync();
            return View(Category);
        }

        public ActionResult Add()
        {
            return View();
        }
        public async Task<ActionResult> AddCategory(AddCategoryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("Missing Credintials!", errorMessage: "Insert Name!");
                return View(model);
            }

            try
            {
                var category = await _categoryService.AddCategoryAsync(model);
                TempData["SuccessMessage"] = "Category Added Successfully!";
                return RedirectToAction(nameof(Index));
            }catch(Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View(model);
            }
        }

        public async Task<ActionResult> Update(int ID)
        {
            if (ID <= 0)
            {
                TempData["ErrorMessage"] = "Invalid ID";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var category = await _categoryService.GetCategoryToUpdateAsync(ID);
                return View(category);
            }catch(Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
        public async Task<ActionResult> UpdateCategory(int ID, UpdateCategoryViewModel model)
        {
            if (ID <= 0)
            {
                TempData["ErrorMessage"] = "Invalid ID";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var category = await _categoryService.UpdateCategoryAsync(ID, model);
                TempData["SuccessMessage"] = "Category Updated Successfully!";
                return RedirectToAction(nameof(Index));
            }catch(Exception ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int ID)
        {
            if (ID <= 0)
            {
                TempData["ErrorMessage"] = "Invalid ID";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var category = await _categoryService.DeleteCategoryAsync(ID);
                TempData["SuccessMessage"] = "Category Deleted Successfully!";
            }catch(Exception ex)
            {
                //// var errorMessage = ex.InnerException != null
                ////? ex.InnerException.Message
                ////: ex.Message;

                // //if (errorMessage.Contains("REFERENCE constraint"))
                // //{
                // //    TempData["ErrorMessage"] = "Can't Delete Category! Products Exist Within This Category.";
                // //}
                // else
                // {
                // }
                TempData["ErrorMessage"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
