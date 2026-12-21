using System.ComponentModel.DataAnnotations;

namespace GymManagementSystem.ViewModels.Plan
{
    public class UpdatePlanViewModel
    {
        [Display(Name = "Plan")]
        public string Name { get; set; } = default!;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; } = default!;

        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, 10000, ErrorMessage = "Price must be a positive value.")]
        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Duration is required.")]
        [Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        [Display(Name = "Duration (Days)")]
        public int DurationDays { get; set; }
    }
}
