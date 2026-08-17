using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LabApi.Models;
using System.Globalization;
using SQLitePCL;
using Namotion.Reflection;

namespace LabApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LicenseController : ControllerBase
    {
        private readonly LicenseContext _context;

        public LicenseController(LicenseContext context)
        {
            _context = context;
        }

        // GET: api/License
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LicenseItem>>> GetLicenseItems()
        {
            //await OnUpdate();
            return await _context.LicenseItems.ToListAsync();
        }

        // GET: api/License/5
        [HttpGet("{id}")]
        public async Task<ActionResult<LicenseItem>> GetLicenseItem([FromRoute]int id)
        {
            
            var licenseItem = await _context.LicenseItems.FindAsync(id);
            //await OnUpdate();

            if (licenseItem == null)
            {
                return NotFound();
            }

            return licenseItem;
        }

        // PUT: api/License/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLicenseItem([FromRoute]int id, LicenseItem licenseItem)
        {
            if (id != licenseItem.Id)
            {
                return BadRequest();
            }

            var dateString = (licenseItem.ExpDate).ToString("dd/MM/yyyy");
            licenseItem.ExpDate = DateTime.ParseExact(dateString,"dd/MM/yyyy",CultureInfo.InvariantCulture);

            _context.Entry(licenseItem).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
              //  await OnUpdate();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LicenseItemExists(id))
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

        // POST: api/License
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<LicenseItem>> PostLicenseItem(LicenseItem licenseItem)
        {
            var dateString = (licenseItem.ExpDate).ToString("dd/MM/yyyy");
            licenseItem.ExpDate = DateTime.ParseExact(dateString,"dd/MM/yyyy",CultureInfo.InvariantCulture);

            _context.LicenseItems.Add(licenseItem);
            await _context.SaveChangesAsync();
            //await OnUpdate();

            return CreatedAtAction("GetLicenseItem", new { id = licenseItem.Id }, licenseItem);
        }

        // DELETE: api/License/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLicenseItem([FromRoute]int id)
        {
            var licenseItem = await _context.LicenseItems.FindAsync(id);
            if (licenseItem == null)
            {
                return NotFound();
            }

            _context.LicenseItems.Remove(licenseItem);
            await _context.SaveChangesAsync();
           // await OnUpdate();

            return NoContent();
        }

        private bool LicenseItemExists(int id)
        {
            return _context.LicenseItems.Any(e => e.Id == id);
        }

        /*private async Task<IActionResult> OnUpdate()
        { |ISaveChangesInterceptor|
            var Context = 
            var LicenseList = licenseContext.LicenseItems.ToArray();
            for(int i = 0;i < licenseContext.LicenseItems.Count(); i++)
            {
                var LicenseDate = LicenseList[i].ExpDate;
                var Item = LicenseList[0];

                if(LicenseDate > DateTime.Now)
                {
                    Item.IsActive = false;
                    licenseContext.Entry(Item).State = EntityState.Modified;
                }
                
            }
            await licenseContext.SaveChangesAsync();
            
            return  NoContent();
        }
        */
    }
}
