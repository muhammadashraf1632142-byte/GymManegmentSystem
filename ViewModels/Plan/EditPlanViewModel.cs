using System.ComponentModel.DataAnnotations;

namespace GymProject.ViewModels.Plan
{
    public class EditPlanViewModel
    {
<<<<<<< HEAD
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = default!;
        [Required(ErrorMessage = "Price is required."), Range(0, double.MaxValue, ErrorMessage = "Price must be a positive number."), Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
        [Required(ErrorMessage = "Duration is required."), Range(1, 365, ErrorMessage = "Duration must be between 1 and 365 days.")]
        public int DurationDays { get; set; }
=======
        public string Name { get; set; }

        [Required(ErrorMessage ="Description Is Required")] //Client Side Vaildation
        public string Description { get; set; }

        [Display(Name = "Price (EGP)")]
        public decimal Price { get; set; }
        [Range(1 , 356)]
        public int DurationDays { get; set; }

>>>>>>> friend/Gym05
    }
}
