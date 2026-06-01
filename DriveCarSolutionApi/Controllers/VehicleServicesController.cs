using DriveCarSolutionApi.Data;
using DriveCarSolutionApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DriveCarSolutionApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehicleServicesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public VehicleServicesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/VehicleServices
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VehicleServices>>> GetVehicleServices()
        {
            return await _context.VehicleServices
                .Include(vs => vs.Vehicle)
                .Include(vs => vs.ServiceType)
                .ToListAsync();
        }

        // GET: api/VehicleServices/5
        [HttpGet("{id}")]
        public async Task<ActionResult<VehicleServices>> GetVehicleService(int id)
        {
            var vehicleService = await _context.VehicleServices
                .Include(vs => vs.Vehicle)
                .Include(vs => vs.ServiceType)
                .FirstOrDefaultAsync(vs => vs.Id == id);

            if (vehicleService == null)
            {
                return NotFound();
            }

            return vehicleService;
        }

        // POST: api/VehicleServices
        [HttpPost]
        public async Task<ActionResult<VehicleServices>> PostVehicleService(VehicleServices vehicleService)
        {
            _context.VehicleServices.Add(vehicleService);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetVehicleService), new { id = vehicleService.Id }, vehicleService);
        }

        // PUT: api/VehicleServices/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutVehicleService(int id, VehicleServices vehicleService)
        {
            if (id != vehicleService.Id)
            {
                return BadRequest();
            }

            _context.Entry(vehicleService).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VehicleServiceExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/VehicleServices/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVehicleService(int id)
        {
            var vehicleService = await _context.VehicleServices.FindAsync(id);
            if (vehicleService == null)
            {
                return NotFound();
            }

            _context.VehicleServices.Remove(vehicleService);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool VehicleServiceExists(int id)
        {
            return _context.VehicleServices.Any(e => e.Id == id);
        }
    }
}