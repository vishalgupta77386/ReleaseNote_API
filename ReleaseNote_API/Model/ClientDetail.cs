using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ReleaseNote_API.Model
{
    public class ClientDetail
    {
        public int Id { get; set; }



        [Required(ErrorMessage = "Client ID is required")]
        [StringLength(20,
            ErrorMessage = "Maximum 20 characters allowed")]
        [RegularExpression(
            @"^CL-\d{3}$",
            ErrorMessage = "Format should be CL-001")]
       public string ClientID { get; set; } = null!;



        [Required(ErrorMessage = "Client Name is required")]
        [StringLength(200,
            MinimumLength = 3,
            ErrorMessage = "Client Name must be between 3 to 200 characters")]
        [RegularExpression(
            @"^[a-zA-Z0-9\s&\.\-]+$",
            ErrorMessage = "Invalid Client Name")]
        public string ClientName { get; set; } = null!;


        public DateTime CreatedDate { get; set; }


        [JsonIgnore]
        public virtual ICollection<Server> ServerDetails { get; set; }
           = new List<Server>();
    }
}
