using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkillPledgeTeamEnaSsa.Data;
using SkillPledgeTeamEnaSsa.ViewModels;

namespace SkillPledgeTeamEnaSsa.Controllers
{
    public class ProjectsController(ApplicationDbContext db) : Controller
    {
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
