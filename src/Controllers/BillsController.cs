using Microsoft.AspNetCore.Http;
using Personal_Budget_Tracker_Api.Model;
using Personal_Budget_Tracker_Api.Services;
using Personal_Budget_Tracker_Api.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Personal_Budget_Tracker_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BillsController : ControllerBase
    {
        private readonly IBillOcrService billOcr;
        

        public BillsController(IBillOcrService billOcr )
        {
            this.billOcr = billOcr;
            
        }
        [HttpPost("upload")]
        public async Task<IActionResult> UploadBill(IFormFile file)
        {
            
            if (file == null || file.Length == 0)
                return BadRequest("No file was uploaded.");

            var supportedTypes = new[] { "image/jpeg", "image/png", "image/webp" };
            if (!supportedTypes.Contains(file.ContentType))
                return BadRequest("Invalid file type. Please upload a JPG, PNG, or WebP image.");

            try
            {
               
                using var stream = file.OpenReadStream();
                Bill extractedBill = await billOcr.ProcessBillImageAsync(stream, file.FileName);

                if (extractedBill == null) return UnprocessableEntity("AI could not extract data from this image.");

                return Ok(extractedBill);
            }
            catch (Exception ex)
            {
                
                return BadRequest($"Internal server error: {ex.Message}");
            }
        }

    }
}
