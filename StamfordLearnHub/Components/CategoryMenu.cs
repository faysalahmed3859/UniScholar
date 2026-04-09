
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StamfordLearnHub.Data;
using StamfordLearnHub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StamfordLearnHub.Components
{
    public class CategoryMenu:ViewComponent
    {
        private readonly ApplicationDbContext _context;
        public CategoryMenu(ApplicationDbContext context)
        {
            _context = context;
        }

        /*public IViewComponentResult Invoke()
        {
            var categories = _context.Categories
             .Where(c => c.CategoryStatus == "Enable" && c.Name != "Events" && c.Name != "Notice" && c.Name != "BlogPost")
             .OrderBy(c => c.Name)
             .ToList();

            return View(categories);
        }*/
        /*public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _context.Categories
                .Include(c => c.SubCategories)
                .Where(c => c.CategoryStatus == "Enable")
                .OrderBy(c => c.Name)
                .ToListAsync();

            // filter subcategories in memory (SAFE)
            foreach (var cat in categories)
            {
                cat.SubCategories = cat.SubCategories
                    ?.Where(s => s.SubCategoryStatus == "Enable")
                    .ToList();
            }

            return View(categories);
        }*/
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _context.Categories
                .Where(c => c.CategoryStatus == "Enable" && c.Name != "Events" && c.Name != "Notice" && c.Name != "BlogPost")
                .Select(c => new Category
                {
                    Id = c.Id,
                    Name = c.Name,
                    SubCategories = c.SubCategories
                        .Where(s => s.SubCategoryStatus == "Enable")
                        .OrderBy(s => s.Name)
                        .ToList()
                })
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(categories);
        }


    }
}
