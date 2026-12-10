using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using SkillPledgeTeamEnaSsa.Models;

namespace SkillPledgeTeamEnaSsa.ViewModels
{
    public class ProjectFormViewModel : IValidatableObject
    {
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(2000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime? Deadline { get; set; }

        public ProjectStatus Status { get; set; } = ProjectStatus.Open;

        public List<int> SelectedSkillIds { get; set; } = [];

        [ValidateNever]
        public List<SelectListItem> AvailableSkills { get; set; } = [];

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            // The deadline must be after today
            if (Deadline is { } d && d.Date <= DateTime.Today)
                yield return new ValidationResult("The deadline must be in the future", [nameof(Deadline)]);

            if (SelectedSkillIds.Count == 0)
                yield return new ValidationResult("Choose at least one skill", [nameof(SelectedSkillIds)]);
        }
    }
}
