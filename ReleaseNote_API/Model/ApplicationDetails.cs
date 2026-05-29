using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReleaseNote_API.Model
{
    public class ApplicationDetails
    {
        [Key]
        public int Id { get; set; }


        [Required(ErrorMessage = "Application ID is required")]
        [Column("ApplicationID")]
        [StringLength(20, ErrorMessage = "Maximum 20 characters allowed")]

        [RegularExpression(
            @"^APP-\d{3}$",
            ErrorMessage = "Format should be APP-001")]
        public string ApplicationId { get; set; } = null!;




        [Required(ErrorMessage = "Application Name is required")]

        [StringLength(200,
            MinimumLength = 3,
            ErrorMessage = "Name must be between 3 to 200 characters")]

        [RegularExpression(
            @"^[a-zA-Z0-9\s]+$",
            ErrorMessage = "Only letters and numbers allowed")]
        public string ApplicationName { get; set; } = null!;



        [Required(ErrorMessage = "Application Type is required")]

        [StringLength(100)]

        [RegularExpression(
            @"^[a-zA-Z\s]+$",
            ErrorMessage = "Only alphabets allowed")]
        public string ApplicationType { get; set; } = null!;




        [Required(ErrorMessage = "Technology is required")]

        [StringLength(100)]

        [RegularExpression(
            @"^[a-zA-Z0-9#\.\s]+$",
            ErrorMessage = "Invalid technology name")]
        public string Technology { get; set; } = null!;




        [Required(ErrorMessage = "Version is required")]

        [StringLength(50)]

        //[RegularExpression(
        //    @"^v\d+\.\d+\.\d+$",
        //    ErrorMessage = "Format should be v1.0.0")]
        public string CurrentVersion { get; set; } = null!;



        [StringLength(1000,
            ErrorMessage = "Description max 1000 characters")]
        public string? Description { get; set; }



        [Column(TypeName = "datetime")]
        public DateTime CreatedDate { get; set; }
    }
}
