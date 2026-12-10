using SkillPledgeTeamEnaSsa.Models;

namespace SkillPledgeTeamEnaSsa.ViewModels
{
    public class ProjectCardViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime Deadline { get; set; }
        public ProjectStatus Status { get; set; }
        public string OwnerName { get; set; } = "";
        public List<string> Skills { get; set; } = [];
        public int PledgeCount { get; set; }
    }

    public class PledgeItemViewModel
    {
        public string UserName { get; set; } = "";
        public string SkillName { get; set; } = "";
        public int Hours { get; set; }
        public string? Message { get; set; }
    }

    public class ProjectDetailsViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime Deadline { get; set; }
        public DateTime CreatedAt { get; set; }
        public ProjectStatus Status { get; set; }
        public string OwnerId { get; set; } = "";
        public string OwnerName { get; set; } = "";
        public List<string> Skills { get; set; } = [];
        public List<PledgeItemViewModel> Pledges { get; set; } = [];
    }

    public class ProjectDeleteViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public int PledgeCount { get; set; }
    }
}
