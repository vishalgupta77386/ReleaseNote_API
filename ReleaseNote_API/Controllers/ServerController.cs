using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Mvc;
using ReleaseNote_API.Data;
using ReleaseNote_API.Model;
using System.Text.Json.Serialization;

namespace ReleaseNote_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServerController : ControllerBase
    {
        private readonly ReleaseNoteDbContext _context;

        public ServerController(ReleaseNoteDbContext context)
        {
            _context = context;
        }

        //Get all server details
        
        [HttpGet("GetAllServer")]
        public IActionResult GetAllServers()
        {
            try
            {
                var data = _context.ServerDetails.ToList();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }


        //Get server by ID

        [HttpGet("{id}")]
        public IActionResult GetServerById(int id)
        {
            try
            {
                var data = _context.ServerDetails.Find(id);

                if (data == null)
                {
                    return NotFound("Server not found");
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //Insert Server 

        [HttpPost("InsertServer")]
        public IActionResult InsertServer([FromBody] Server ser)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ser.CreatedDate = DateTime.Now;

                    _context.ServerDetails.Add(ser);

                    _context.SaveChanges();

                    return Ok("Server inserted successfully");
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


        //Update Server

        [HttpPut("UpdateServer/{id}")]
        public IActionResult UpdateServer(int id, Server ser)
        {
            if (id != ser.Id)
            {
                return BadRequest();
            }

            var data =
                _context.ServerDetails
                .FirstOrDefault(x => x.Id == id);

            if (data == null)
            {
                return NotFound();
            }

            data.ServerID = ser.ServerID;
            data.ServerName = ser.ServerName;
            data.ApplicationIP = ser.ApplicationIP;
            data.DatabaseIP = ser.DatabaseIP;
            data.DeploymentBasePath = ser.DeploymentBasePath;
            data.ClientID = ser.ClientID;

            _context.SaveChanges();
            return Ok(new
            {
                message = "Server Updated Successfully"
            });

            //return Ok();
        }


        //Delete server

        [HttpDelete("DeleteServer/{id}")]
        public IActionResult DeleteServer(int id)
        {
            try
            {
                var data = _context.ServerDetails.FirstOrDefault(x => x.Id == id);

                if (data == null)
                {
                    return NotFound("Server not found");
                }

                _context.ServerDetails.Remove(data);
                _context.SaveChanges();

                return Ok("Server deleted successfully");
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
