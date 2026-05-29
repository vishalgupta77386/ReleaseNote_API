using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ReleaseNote_API.Data;
using ReleaseNote_API.Model;

namespace ReleaseNote_API.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationController : ControllerBase
    {
        private readonly ReleaseNoteDbContext _context;

        public ApplicationController(ReleaseNoteDbContext context)
        {
            _context = context;
        }


        // GET ALL APPLICATIONS

        [HttpGet]
        public IActionResult GetAllApplication()
        {
            try
            {
                var data = _context.ApplicationDetails.ToList();

                return Ok(data);
            } catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        // GET APPLICATION BY ID

        [HttpGet("{id}")]

        public IActionResult GetApplicationById(int id)
        {
            try
            {
                var data = _context.ApplicationDetails.Find(id);
                if (data == null)
                {
                    return NotFound("Application not found");
                }
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }


        }


        // INSERT APPLICATION
        [HttpPost]
        public IActionResult Create(ApplicationDetails app)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    app.CreatedDate = DateTime.Now;

                    _context.ApplicationDetails.Add(app);

                    _context.SaveChanges();

                    return Ok(new
                    {
                        message = "Application Inserted Successfully"
                    });
                }

                return BadRequest(ModelState);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        // UPDATE APPLICATION

        [HttpPut("{id}")]
        public IActionResult Update(int id, ApplicationDetails app)
        {
            try
            {
                if (id != app.Id)
                {
                    return BadRequest("ID Mismatch");
                }

                var data =
                    _context.ApplicationDetails
                    .FirstOrDefault(x => x.Id == id);

                if (data == null)
                {
                    return NotFound("Data Not Found");
                }

                data.ApplicationId = app.ApplicationId;

                data.ApplicationName = app.ApplicationName;

                data.ApplicationType = app.ApplicationType;

                data.Technology = app.Technology;

                data.CurrentVersion = app.CurrentVersion;

                data.Description = app.Description;

                _context.SaveChanges();

                return Ok(new
                {
                    message = "Application Updated Successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(
                    ex.InnerException?.Message ?? ex.Message);
            }
        }

        // DELETE APPLICATION

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var data =
                _context.ApplicationDetails
                .FirstOrDefault(x => x.Id == id);

            if (data == null)
            {
                return NotFound();
            }

            _context.ApplicationDetails.Remove(data);

            _context.SaveChanges();

            return Ok(new
            {
                message = "Deleted Successfully"
            });
        }



        [HttpGet("GetApplicationsByCCF/{ccfId}")]
        public IActionResult GetApplicationsByCCF(string ccfId)
        {
            try
            {
                var applications =
                    (from map in _context.CCFApplicationMappings

                     join app in _context.ApplicationDetails
                     on map.ApplicationID equals app.ApplicationId

                     where map.CCFID == ccfId

                     select app)

                     .ToList();

                return Ok(applications);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        
    }
}
