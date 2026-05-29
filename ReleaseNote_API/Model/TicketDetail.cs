using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ReleaseNote_API.Model
{
    public class TicketDetail
    {
        public int Id { get; set; }


        [Required(ErrorMessage = "Ticket ID is required")]

        [StringLength(20,
            ErrorMessage = "Maximum 20 characters allowed")]

        [RegularExpression(
            @"^TKT-\d{4}-\d{3}$",
            ErrorMessage = "Format should be TKT-2026-101")]
        public string TicketID { get; set; } = null!;


        [Required(ErrorMessage = "Title is required")]

        [StringLength(200,
            MinimumLength = 5,
            ErrorMessage = "Title must be between 5 to 200 characters")]
        public string Title { get; set; } = null!;



        [Required(ErrorMessage = "Details are required")]

        [StringLength(2000,
            MinimumLength = 10,
            ErrorMessage = "Details minimum 10 characters")]
        public string Details { get; set; } = null!;



        public DateTime CreatedDate { get; set; }



        [InverseProperty("Ticket")]
        [JsonIgnore]
        public virtual ICollection<Ccfdetail> Ccfdetails { get; set; }
            = new List<Ccfdetail>();
    }
}
