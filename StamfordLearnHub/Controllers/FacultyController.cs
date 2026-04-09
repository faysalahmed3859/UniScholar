using System;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StamfordLearnHub.Data;
using StamfordLearnHub.Extensions;
using StamfordLearnHub.Models;
using static StamfordLearnHub.Extensions.Helper;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc.Rendering;
using StamfordLearnHub.ViewModels;
using Microsoft.AspNetCore.Http;

namespace StamfordLearnHub.Controllers
{
    public class FacultyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        
        public FacultyController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }


        public async Task<IActionResult> Index(int pg, string sortOrder, string searchString)
        {
            ViewBag.facultytnam = string.IsNullOrEmpty(sortOrder) ? "prod_desc" : "";

            var faculty = _context.FacultyMembers
                .Include(f => f.Department)
                .Where(f => f.FacultyMemberStatus == "Enable");
            switch (sortOrder)
            {
                case "prod_desc":
                    faculty = faculty.OrderByDescending(n => n.FullName);
                    break;
                default:
                    faculty = faculty.OrderBy(n => n.FullName);
                    break;
            }
            if (!string.IsNullOrEmpty(searchString))
            {
                faculty = _context.FacultyMembers.Include(f => f.Department).Where(c => c.FacultyMemberStatus == "Enable" && c.FullName.ToLower().Contains(searchString.ToLower()));
            }
            const int pageSize = 5;
            if (pg < 1)
            {
                pg = 1;
            }
            var resCount = faculty.Count();
            ViewBag.TotalRecord = resCount;
            var pager = new Pager(resCount, pg, pageSize);
            int resSkip = (pg - 1) * pageSize;
            var data = faculty.Skip(resSkip).Take(pager.PageSize);
            ViewBag.Pager = pager;
            return View(await data.ToListAsync());
        }

        // ================= ADD OR EDIT =================
        //AddOrEdit
        [NoDirectAccess]
        public async Task<IActionResult> AddOrEdit(Guid id)
        {
            ViewData["Department"] = new SelectList(
                _context.Departments.Where(d => d.DepartmentStatus == "Enable"),
                "Id",
                "Name"
            );

            if (id == Guid.Empty)
            {
                return View(new FacultyMemberVm());
            }

            var faculty = await _context.FacultyMembers.FindAsync(id);
            if (faculty == null) return NotFound();

            return View(new FacultyMemberVm
            {
                Id = faculty.Id,
                FullName = faculty.FullName,
                Designation = faculty.Designation,
                Email = faculty.Email,
                PhoneNumber = faculty.PhoneNumber,
                Description = faculty.Description,
                Education = faculty.Education,
                ResearchInterest = faculty.ResearchInterest,
                WorkExperience = faculty.WorkExperience,
                Publications = faculty.Publications,
                ProfileImagePath = faculty.ProfileImagePath,
                DepartmentId = faculty.DepartmentId,
                FacultyMemberStatus = faculty.FacultyMemberStatus
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddOrEdit(Guid id, FacultyMemberVm faculty)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Department"] = new SelectList(
                    _context.Departments.Where(d => d.DepartmentStatus == "Enable"),
                    "Id",
                    "Name"
                );
                return Json(new
                {
                    isValid = false,
                    html = Helper.RenderRazorViewToString(this, "AddOrEdit", faculty)
                });
            }

            string imagePath = faculty.ProfileImagePath;

            /* IMAGE UPLOAD */
            if (faculty.ImageFile != null)
            {
                string uploads = Path.Combine(_env.WebRootPath, "uploadimages");
                Directory.CreateDirectory(uploads);

                string fileName = Guid.NewGuid() + Path.GetExtension(faculty.ImageFile.FileName);
                string filePath = Path.Combine(uploads, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await faculty.ImageFile.CopyToAsync(stream);

                imagePath = "uploadimages/" + fileName;
            }

            FacultyMember entity;

            if (id == Guid.Empty)
            {
                entity = new FacultyMember
                {
                    Id = Guid.NewGuid(),
                    FullName = faculty.FullName,
                    Designation = faculty.Designation,
                    Email = faculty.Email,
                    PhoneNumber = faculty.PhoneNumber,
                    Description = faculty.Description,
                    Education = faculty.Education,
                    ResearchInterest = faculty.ResearchInterest,
                    WorkExperience = faculty.WorkExperience,
                    Publications = faculty.Publications,
                    ProfileImagePath = imagePath,
                    DepartmentId = faculty.DepartmentId,
                    FacultyMemberStatus = "Enable"   // 🔥 REQUIRED
                };

                _context.FacultyMembers.Add(entity);
            }
            else
            {
                entity = await _context.FacultyMembers.FindAsync(faculty.Id);
                if (entity == null) return NotFound();

                entity.FullName = faculty.FullName;
                entity.Designation = faculty.Designation;
                entity.Email = faculty.Email;
                entity.PhoneNumber = faculty.PhoneNumber;
                entity.Description = faculty.Description;
                entity.Education = faculty.Education;
                entity.ResearchInterest = faculty.ResearchInterest;
                entity.WorkExperience = faculty.WorkExperience;
                entity.Publications = faculty.Publications;
                entity.DepartmentId = faculty.DepartmentId;
                entity.FacultyMemberStatus = faculty.FacultyMemberStatus;

                if (faculty.ImageFile != null)
                    entity.ProfileImagePath = imagePath;
            }

            await _context.SaveChangesAsync();

            var data = _context.FacultyMembers
                .Include(f => f.Department)
                .Where(f => f.FacultyMemberStatus == "Enable")
                .ToList();

            return Json(new
            {
                isValid = true,
                html = Helper.RenderRazorViewToString(this, "_ViewAllFaculty", data)
            });
        }


        public async Task<IActionResult> Delete(Guid id)
        {
            var faculty = await _context.FacultyMembers.FindAsync(id);
            faculty.FacultyMemberStatus = "Disable";
            await _context.SaveChangesAsync();

            return Json(new
            {
                isValid = true,
                html = Helper.RenderRazorViewToString(this,
                    "_ViewAllFaculty",
                    _context.FacultyMembers
                        .Include(f => f.Department)
                        .Where(f => f.FacultyMemberStatus == "Enable")
                        .ToList())
            });
        }

        
        /* STEP 1: Show Departments */
        public IActionResult Departments()
        {
            var departments = _context.Departments
                .Where(d => d.DepartmentStatus == "Enable")
                .ToList();

            return View(departments);
        }

        /* STEP 2: Show Faculty by Department */
        public IActionResult FacultyByDepartment(Guid id)
        {
            var faculty = _context.FacultyMembers
                .Where(f => f.DepartmentId == id)
                .ToList();

            ViewBag.DepartmentName = _context.Departments.Find(id)?.Name;
            return View(faculty);
        }

        /* STEP 3: Faculty Profile */
        public IActionResult Profile(Guid id)
        {
            var faculty = _context.FacultyMembers
                .Include(f => f.Department)
                .FirstOrDefault(f => f.Id == id);

            return View(faculty);
        }

    }
}
