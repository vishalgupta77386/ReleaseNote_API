using Microsoft.AspNetCore.Mvc;
using ReleaseNote_API.Data;
using ReleaseNote_API.Model;
using System.Text.Json.Serialization;


namespace ReleaseNote_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CcfdetailsController : ControllerBase
    {
        private readonly ReleaseNoteDbContext _context;
        public CcfdetailsController(ReleaseNoteDbContext context)
        {
            _context = context;
        }

        //Get All CCF Details
        [HttpGet]
        public IActionResult GetAllCcfDetails()
        {
            try
            {
                var data = _context.Ccfdetails.ToList();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //Get CCF Detail By ID

        [HttpGet("{id}")]
        public IActionResult CCFGetById(int id)
        {
            try
            {
                var data = _context.Ccfdetails.Find(id);
                if (data == null)
                {
                    return NotFound("CCF Detail not found");
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        //Insert Ticket

        // INSERT CCF

        [HttpPost("InsertCCF")]
        public IActionResult InsertCCF(Ccfdetail ccf)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    ccf.CreatedDate = DateTime.Now;

                    _context.Ccfdetails.Add(ccf);

                    _context.SaveChanges();

                    return Ok(new
                    {
                        message = "CCF Detail Inserted Successfully"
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
        //Update CCF Detail

        [HttpPut("{id}")]
        public IActionResult UpdateCCF(int id, Ccfdetail ccf)
        {
            try
            {
                if (id != ccf.Id)
                {
                    return BadRequest("CCF Detail ID mismatch");
                }

                var data = _context.Ccfdetails.FirstOrDefault(x => x.Id == id);
                if (data == null)
                {
                    return NotFound("CCF Detail not found");
                }
              
                data.Ccfid = ccf.Ccfid;
                data.Ccftitle = ccf.Ccftitle;
                data.Ccfdetails = ccf.Ccfdetails;
                data.CurrentDeployedOn = ccf.CurrentDeployedOn;
                data.VersionNo = ccf.VersionNo;
                data.TicketId = ccf.TicketId;

                _context.SaveChanges();

                return Ok("CCF Detail Updated Successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(
                     ex.InnerException?.Message
                    ?? ex.Message);
            }
        }


        // Delete CCF Detail

        [HttpDelete("{id}")]
        public IActionResult CCFDelete(int id)
        {
            try
            {
                var data = _context.Ccfdetails.FirstOrDefault(x => x.Id == id);
                if (data == null)
                {
                    return NotFound("CCF Detail not found");
                }

                _context.Ccfdetails.Remove(data);
                _context.SaveChanges();

                return Ok("CCF Detail Deleted Successfully");
            }
            catch (Exception ex)
            {
                return BadRequest(
                     ex.InnerException?.Message
                    ?? ex.Message);

            }
        }


        [HttpGet("GetCCFByClient/{clientId}")]
        public IActionResult GetCCFByClient([FromRoute] string clientId)
        {
            try
            {
                var list = _context.Ccfdetails
                    .Where(x => x.ClientID.Trim() == clientId.Trim())
                    .Select(x => new
                    {
                        Id = x.Id,
                        CCFID = x.Ccfid,
                        ClientID = x.ClientID,
                        CCFName = x.Ccftitle
                    })
                    .ToList();

                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }





    }
}
