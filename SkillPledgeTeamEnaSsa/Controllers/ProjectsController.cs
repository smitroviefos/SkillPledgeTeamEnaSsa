using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SkillPledgeTeamEnaSsa.Data;
using SkillPledgeTeamEnaSsa.Models;
using SkillPledgeTeamEnaSsa.ViewModels;

namespace SkillPledgeTeamEnaSsa.Controllers
{
    public class ProjectsController(ApplicationDbContext db, UserManager<IdentityUser> userManager) : Controller
    {
        [Authorize]
        public async Task<IActionResult> Create()
        {
            var vm = new ProjectFormViewModel();
            await LoadSkillsAsync(vm);
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize]
        public async Task<IActionResult> Create(ProjectFormViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await LoadSkillsAsync(vm);
                return View(vm);
            }

            var skills = await db.Skills.Where(s => vm.SelectedSkillIds.Contains(s.Id)).ToListAsync();
            if (skills.Count == 0)
            {
                ModelState.AddModelError(nameof(vm.SelectedSkillIds), "Choose at least one skill");
                await LoadSkillsAsync(vm);
                return View(vm);
            }

            // Owner and status are set here, never by the form
            var project = new Project
            {
                Title = vm.Title,
                Description = vm.Description,
                Deadline = vm.Deadline!.Value.Date,
                Status = ProjectStatus.Open,
                OwnerId = userManager.GetUserId(User)!,
                SkillsNeeded = skills
            };

            db.Projects.Add(project);
            await db.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id = project.Id });
        }

        private async Task LoadSkillsAsync(ProjectFormViewModel vm)
        {
            vm.AvailableSkills = await db.Skills
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = s.Name })
                .ToListAsync();
        }

        // List of projects as cards, newest first
        public async Task<IActionResult> Index()
        {
            var projects = await db.Projects
                .AsNoTracking()
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new ProjectCardViewModel
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    Deadline = p.Deadline,
                    Status = p.Status,
                    OwnerName = p.Owner!.UserName ?? "",
                    Skills = p.SkillsNeeded.OrderBy(s => s.Name).Select(s => s.Name).ToList(),
                    PledgeCount = p.Pledges.Count
                })
                .ToListAsync();

            return View(projects);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null) return NotFound();

            var project = await db.Projects
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new ProjectDetailsViewModel
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    Deadline = p.Deadline,
                    Status = p.Status,
                    CreatedAt = p.CreatedAt,
                    OwnerName = p.Owner!.UserName ?? "",
                    Skills = p.SkillsNeeded.OrderBy(s => s.Name).Select(s => s.Name).ToList(),
                    Pledges = p.Pledges.OrderByDescending(pl => pl.CreatedAt).Select(pl => new PledgeItemViewModel
                    {
                        UserName = pl.User!.UserName ?? "",
                        SkillName = pl.Skill!.Name,
                        Hours = pl.Hours,
                        Message = pl.Message
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (project is null) return NotFound();
            return View(project);
        }
    }
}
