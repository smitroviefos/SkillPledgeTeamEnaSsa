using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillPledgeTeamEnaSsa.Models;

namespace SkillPledgeTeamEnaSsa.Data
{
    public static class DbSeeder
    {
        // Demo data only - never use in production
        private const string DemoPassword = "Demo!2026";

        public static async Task SeedAsync(IServiceProvider services)
        {
            var db = services.GetRequiredService<ApplicationDbContext>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            await db.Database.MigrateAsync();

            var anna = await EnsureUserAsync(userManager, "anna@demo.local");
            var ben = await EnsureUserAsync(userManager, "ben@demo.local");

            if (await db.Skills.AnyAsync() || await db.Projects.AnyAsync())
                return;

            string[] names =
            [
                "Marketing", "Business plan", "Graphic design", "UX design", "Web development",
                "Mobile development", "Data analysis", "Financial planning", "Legal advice",
                "Social media", "Photography & video", "Copywriting"
            ];
            var skills = names.ToDictionary(n => n, n => new Skill { Name = n });
            db.Skills.AddRange(skills.Values);

            var today = DateTime.UtcNow.Date;
            var projects = new[]
            {
                new Project
                {
                    Title = "Campus zero-waste café",
                    Description = "Environmental science students want to open a pop-up café with reusable cups and local ingredients. We need help with a business plan and branding.",
                    Deadline = today.AddDays(60), Owner = anna,
                    SkillsNeeded = [skills["Business plan"], skills["Graphic design"], skills["Marketing"]]
                },
                new Project
                {
                    Title = "Mobile app for physiotherapy exercises",
                    Description = "A medical student team is building an app that guides patients through home exercises. We look for developers and a UX designer.",
                    Deadline = today.AddDays(90), Owner = ben,
                    SkillsNeeded = [skills["Mobile development"], skills["UX design"]]
                },
                new Project
                {
                    Title = "Documentary about local craftsmen",
                    Description = "Film students are shooting a short documentary about disappearing crafts in our region. We need help with editing, photography and writing the narration.",
                    Deadline = today.AddDays(45), Owner = anna, Status = ProjectStatus.InProgress,
                    SkillsNeeded = [skills["Photography & video"], skills["Copywriting"], skills["Social media"]]
                },
                new Project
                {
                    Title = "Legal guide for student start-ups",
                    Description = "Law and economics students are writing a plain-language guide about founding a company. We need legal review and help with financial planning chapters.",
                    Deadline = today.AddDays(120), Owner = ben,
                    SkillsNeeded = [skills["Legal advice"], skills["Financial planning"], skills["Data analysis"]]
                }
            };
            db.Projects.AddRange(projects);

            db.Pledges.AddRange(
                new Pledge { Project = projects[0], User = ben, Skill = skills["Marketing"], Hours = 10, Message = "Happy to plan the launch campaign." },
                new Pledge { Project = projects[1], User = anna, Skill = skills["UX design"], Hours = 20, Message = "I can prepare wireframes and a usability test." });

            await db.SaveChangesAsync();
        }

        // Creates the user if missing; adds the demo password if the user has none
        private static async Task<IdentityUser> EnsureUserAsync(UserManager<IdentityUser> userManager, string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
            {
                user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                var result = await userManager.CreateAsync(user, DemoPassword);
                if (!result.Succeeded)
                    throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
            }
            else if (!await userManager.HasPasswordAsync(user))
            {
                var result = await userManager.AddPasswordAsync(user, DemoPassword);
                if (!result.Succeeded)
                    throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
            }
            return user;
        }
    }
}
