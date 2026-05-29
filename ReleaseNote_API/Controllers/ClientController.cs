using Microsoft.AspNetCore.Mvc;
using ReleaseNote_API.Data;
using ReleaseNote_API.Model;

namespace ReleaseNote_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly ReleaseNoteDbContext _context;

        public ClientController(ReleaseNoteDbContext context)
        {
            _context = context;
        }

        //Get all clients

        [HttpGet("GetAllClinet")]
        public IActionResult GetAllClinet()
        {
            try
            {
                var data = _context.ClientDetails.ToList();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //Get client by id

        [HttpGet("{id}")]
        public IActionResult GetClientById(int id)
        {
            try
            {
                var data = _context.ClientDetails.Find(id);
                if (data == null)
                {
                    return NotFound("Client not found");
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(
                    ex.InnerException?.Message
                    ?? ex.Message);
            }
        }


        // INSERT CLIENT

        [HttpPost]
        public IActionResult InsertClient(ClientDetail client)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    client.CreatedDate = DateTime.Now;

                    _context.ClientDetails.Add(client);

                    _context.SaveChanges();

                    return Ok(new
                    {
                        message = "Client Inserted Successfully"
                    });
                }

                return BadRequest(ModelState);
            }
            catch (Exception ex)
            {
                return BadRequest(
                    ex.InnerException?.Message
                    ?? ex.Message);
            }
        }

        //Update client

        [HttpPut("{id}")]
        public IActionResult UpdateClient(int id, ClientDetail client)
        {
            try
            {
                if (id != client.Id)
                {
                    return BadRequest("Client ID mismatch");
                }

                var data = _context.ClientDetails.FirstOrDefault(x => x.Id == id);
                if (data == null)
                {
                    return NotFound("Client not found");
                }

                data.ClientID = client.ClientID;
                data.ClientName = client.ClientName;

                _context.SaveChanges();
                return Ok(new
                {
                    message = "Client Updated Successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(
                    ex.InnerException?.Message
                    ?? ex.Message);
            }
        }


        [HttpDelete("{id}")]
        public IActionResult DeleteClient(int id)
        {
            try
            {
                var data = _context.ClientDetails.FirstOrDefault(x => x.Id == id);

                if (data == null)
                {
                    return NotFound("Client not found");
                }

                _context.ClientDetails.Remove(data);
                _context.SaveChanges();

                return Ok(new
                {
                    message = "Client Deleted Successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(
                    ex.InnerException?.Message
                    ?? ex.Message);
            }
        }


    }
}
