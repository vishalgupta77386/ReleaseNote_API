using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ReleaseNote_API.Model
{
    public class Server
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "Server ID is required")]
        [StringLength(20,
            ErrorMessage = "Maximum 20 characters allowed")]
        [RegularExpression(
            @"^SRV-\d{3}$",
            ErrorMessage = "Format should be SRV-001")]
        public string ServerID { get; set; } = null!;



        [Required(ErrorMessage = "Server Name is required")]
        [StringLength(100,
            MinimumLength = 3,
            ErrorMessage = "Server Name must be between 3 to 100 characters")]
        [RegularExpression(
            @"^[a-zA-Z0-9\-_]+$",
            ErrorMessage = "Invalid Server Name")]
        public string ServerName { get; set; } = null!;



        [Required(ErrorMessage = "Application IP is required")]
        [RegularExpression(
            @"^((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)(\.|$)){4}$",
            ErrorMessage = "Invalid IP Address")]
        public string ApplicationIP { get; set; } = null!;



        [Required(ErrorMessage = "Database IP is required")]
        [RegularExpression(
            @"^((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)(\.|$)){4}$",
            ErrorMessage = "Invalid Database IP")]
        public string DatabaseIP { get; set; } = null!;



        [Required(ErrorMessage = "Deployment Path is required")]
        [StringLength(500)]
        //[RegularExpression(
        //    @"^[a-zA-Z]:\\(?:[^\\/:*?""<>|\r\n]+\\)*$",
        //    ErrorMessage = "Invalid Deployment Path")]
        public string DeploymentBasePath { get; set; } = null!;



        [Required(ErrorMessage = "Client ID is required")]
        [RegularExpression(
            @"^CL-\d{3}$",
            ErrorMessage = "Format should be CL-001")]
        public string ClientID { get; set; } = null!;


        public DateTime CreatedDate { get; set; }



        // Navigation Property
        [ForeignKey("ClientID")]
        [JsonIgnore]
        public virtual ClientDetail? Client { get; set; }
    }
}
