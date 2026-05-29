using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ReleaseNote_API.Model
{
    public class Ccfdetail
    {
        [Key]
        public int Id { get; set; }

        public string ClientID { get; set; }

        [Required(ErrorMessage = "CCF ID is required")]

        [Column("CCFID")]

        [StringLength(20,
            ErrorMessage = "Maximum 20 characters allowed")]

        [RegularExpression(
            @"^CCF-\d{4}-\d{3}$",
            ErrorMessage = "Format should be CCF-2026-001")]
        public string Ccfid { get; set; } = null!;

        public string CCFName { get; set; }


        [Required(ErrorMessage = "CCF Title is required")]

        [Column("CCFTitle")]

        [StringLength(200,
            MinimumLength = 5,
            ErrorMessage = "Title must be between 5 to 200 characters")]

        [RegularExpression(
            @"^[a-zA-Z0-9\s\-_\.]+$",
            ErrorMessage = "Special characters are not allowed")]
        public string Ccftitle { get; set; } = null!;




        [Required(ErrorMessage = "CCF Details are required")]

        [Column("CCFDetails")]

        [StringLength(2000,
            MinimumLength = 10,
            ErrorMessage = "Details should be minimum 10 characters")]
        public string Ccfdetails { get; set; } = null!;




        [Required(ErrorMessage = "Current Deployment is required")]

        [StringLength(100)]

        [RegularExpression(
            @"^[a-zA-Z0-9\s\-]+$",
            ErrorMessage = "Invalid deployment name")]
        public string CurrentDeployedOn { get; set; } = null!;




        [Required(ErrorMessage = "Version number is required")]

        [StringLength(50)]

        //[RegularExpression(
        //    @"^v\d+\.\d+\.\d+$",
        //    ErrorMessage = "Format should be v1.0.0")]
        public string VersionNo { get; set; } = null!;


        [Required(ErrorMessage = "Ticket ID is required")]
        [Column("TicketID")]
        [StringLength(20)]
        [RegularExpression(
        @"^TKT-\d{4}-\d{3}$",
        ErrorMessage = "Format should be TKT-2026-101")]
        public string TicketId { get; set; } = null!;




        [Column(TypeName = "datetime")]
        public DateTime CreatedDate { get; set; }



        [ForeignKey("TicketId")]
        [InverseProperty("Ccfdetails")]
        [JsonIgnore]
        public virtual TicketDetail? Ticket { get; set; }


    }
}
