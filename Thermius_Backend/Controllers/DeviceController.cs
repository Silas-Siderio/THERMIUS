
using Microsoft.AspNetCore.Mvc;
using Thermius_Backend.Models;
using Thermius_Backend.Services;

namespace Thermius_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeviceController : ControllerBase
    {
        private readonly DeviceService _deviceService;
        public DeviceController(DeviceService deviceService)
        {
            _deviceService = deviceService;
        }

        [HttpGet("{id}")]
        public IActionResult Get(string id) => Ok(_deviceService.Get(id));

        [HttpPost]
        public IActionResult Create(Device device)
        {
            _deviceService.Create(device);
            return CreatedAtAction(nameof(Get), new { id = device.Id }, device);
        }

        [HttpPut("{id}")]
        public IActionResult Update(string id, Device device)
        {
            _deviceService.Update(id, device);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            _deviceService.Remove(id);
            return NoContent();
        }
    }
}
