using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ReleaseNote_API.Data;
using ReleaseNote_API.Model;

namespace ReleaseNote_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketController : Controller
    {
        private readonly ReleaseNoteDbContext _context;

        public TicketController(ReleaseNoteDbContext context)
        {
            _context = context;
        }

        //Get All Tickets

        [HttpGet]

        public IActionResult GetAllTickets()
        {
            try
            {
                var data = _context.TicketDetails.ToList();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //Get Ticket By ID

        [HttpGet("{id}")]
        public IActionResult GetTicketById(int id)
        {
            try
            {
                var data = _context.TicketDetails.Find(id);

                if (data == null)
                {
                    return NotFound("Ticket not found");
                }

                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //Insert Ticket

        [HttpPost]
        public IActionResult InsertTicket(TicketDetail ticket)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ticket.CreatedDate = DateTime.Now;
                    _context.TicketDetails.Add(ticket);

                    _context.SaveChanges();

                    return Ok("Ticket inserted successfully");
                }
                return BadRequest("Invalid data");
            }
            catch (Exception ex)
            {
                return BadRequest(
                    ex.InnerException?.Message
                    ?? ex.Message);
            }
        }


        //Update Ticket

        [HttpPut("{id}")]
        public IActionResult UpdateTicket(int id, TicketDetail ticket)
        {
            try
            {
                if (id != ticket.Id)
                {
                    return BadRequest("Ticket ID mismatch");
                }

                var data = _context.TicketDetails.FirstOrDefault(x => x.Id == id);
                if (data == null)
                {
                    return NotFound("Ticket not found");
                }
                data.Id = ticket.Id;
                data.TicketID = ticket.TicketID;
                data.Title = ticket.Title;
                data.Details = ticket.Details;
                _context.SaveChanges();
                return Ok("Ticket updated successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }


        //Delete Ticket

        [HttpDelete("{id}")]
        public IActionResult DeleteTicket(int id)
        {
            try
            {
                var data = _context.TicketDetails.FirstOrDefault(x => x.Id == id);

                if(data == null)
                {
                    return NotFound("Ticket not found");
                }

                _context.TicketDetails.Remove(data);
                _context.SaveChanges();

                return Ok("Ticket deleted successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
