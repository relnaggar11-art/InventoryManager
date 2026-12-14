using InventoryManager.Data;
using InventoryManager.Models;
using InventoryManager.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryManager.Controllers;

public class CategoriesController : Controller
{
    private const int PageSize = 5;
    private readonly ApplicationDbContext _context;

    public CategoriesController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchTerm, int page = 1)
    {
        var viewModel = await BuildIndexViewModelAsync(searchTerm, page);
        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> List(string? searchTerm, int page = 1)
    {
        var viewModel = await BuildIndexViewModelAsync(searchTerm, page);
        return PartialView("_CategoryListPartial", viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var category = await _context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id.Value);

        if (category is null)
        {
            return NotFound();
        }

        var linkedProductsCount = await _context.Products
            .AsNoTracking()
            .CountAsync(p => p.CategoryId == id.Value);

        return PartialView("_CategoryDetailsPartial", new LookupDetailsViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            LinkedProductsCount = linkedProductsCount
        });
    }

    [HttpGet]
    public IActionResult Create()
    {
        return PartialView("_CategoryFormPartial", new CategoryInputViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryInputViewModel model)
    {
        model.Name = model.Name?.Trim() ?? string.Empty;
        model.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();

        if (!string.IsNullOrWhiteSpace(model.Name))
        {
            var exists = await _context.Categories
                .AsNoTracking()
                .AnyAsync(c => c.Name == model.Name);

            if (exists)
            {
                ModelState.AddModelError(nameof(model.Name), "A category with this name already exists.");
            }
        }

        if (!ModelState.IsValid)
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return PartialView("_CategoryFormPartial", model);
        }

        var category = new Category
        {
            Name = model.Name,
            Description = model.Description
        };

        _context.Categories.Add(category);

        try
        {
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Category created successfully." });
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(model.Name), "A category with this name already exists.");
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return PartialView("_CategoryFormPartial", model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var category = await _context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id.Value);

        if (category is null)
        {
            return NotFound();
        }

        return PartialView("_CategoryFormPartial", new CategoryInputViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryInputViewModel model)
    {
        if (id != model.Id)
        {
            return NotFound();
        }

        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category is null)
        {
            return NotFound();
        }

        model.Name = model.Name?.Trim() ?? string.Empty;
        model.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();

        if (!string.IsNullOrWhiteSpace(model.Name))
        {
            var duplicate = await _context.Categories
                .AsNoTracking()
                .AnyAsync(c => c.Name == model.Name && c.Id != id);

            if (duplicate)
            {
                ModelState.AddModelError(nameof(model.Name), "A category with this name already exists.");
            }
        }

        if (!ModelState.IsValid)
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return PartialView("_CategoryFormPartial", model);
        }

        category.Name = model.Name;
        category.Description = model.Description;

        try
        {
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Category updated successfully." });
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(nameof(model.Name), "A category with this name already exists.");
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return PartialView("_CategoryFormPartial", model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var category = await _context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id.Value);

        if (category is null)
        {
            return NotFound();
        }

        var linkedProductsCount = await _context.Products
            .AsNoTracking()
            .CountAsync(p => p.CategoryId == id.Value);

        return PartialView("_CategoryDeletePartial", new LookupDetailsViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            LinkedProductsCount = linkedProductsCount
        });
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category is null)
        {
            return NotFound();
        }

        var linkedProductsCount = await _context.Products
            .AsNoTracking()
            .CountAsync(p => p.CategoryId == id);

        if (linkedProductsCount > 0)
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return PartialView("_CategoryDeletePartial", new LookupDetailsViewModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                LinkedProductsCount = linkedProductsCount,
                ErrorMessage = "Cannot delete this category because it is referenced by one or more products."
            });
        }

        try
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Category deleted successfully." });
        }
        catch (DbUpdateException)
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return PartialView("_CategoryDeletePartial", new LookupDetailsViewModel
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                LinkedProductsCount = linkedProductsCount,
                ErrorMessage = "Cannot delete this category because it is referenced by existing products."
            });
        }
    }

    private async Task<CategoryIndexViewModel> BuildIndexViewModelAsync(string? searchTerm, int page)
    {
        var query = _context.Categories
            .AsNoTracking()
            .AsQueryable();

        var trimmedSearch = searchTerm?.Trim();
        if (!string.IsNullOrWhiteSpace(trimmedSearch))
        {
            query = query.Where(c => c.Name.Contains(trimmedSearch));
        }

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);

        if (page < 1)
        {
            page = 1;
        }
        else if (totalPages > 0 && page > totalPages)
        {
            page = totalPages;
        }
        else if (totalPages == 0)
        {
            page = 1;
        }

        var categories = await query
            .OrderBy(c => c.Name)
            .ThenBy(c => c.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        return new CategoryIndexViewModel
        {
            Categories = categories,
            SearchTerm = trimmedSearch,
            Pagination = new PaginationViewModel
            {
                CurrentPage = page,
                TotalPages = totalPages,
                TotalCount = totalCount,
                PageSize = PageSize,
                ControllerName = "Categories",
                ActionName = "List",
                SearchTerm = trimmedSearch,
                IsAjax = true
            }
        };
    }
}
