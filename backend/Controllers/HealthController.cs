using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoppingMartAPI.Data;

namespace ShoppingMartAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly ShoppingMartDbContext _context;
        private readonly ILogger<HealthController> _logger;

        public HealthController(ShoppingMartDbContext context, ILogger<HealthController> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Health check endpoint for monitoring
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Get()
        {
            try
            {
                // Check database connectivity
                var canConnectToDb = await _context.Database.CanConnectAsync();
                
                if (!canConnectToDb)
                {
                    _logger.LogError("Database connectivity check failed");
                    return StatusCode(503, new { status = "Database unavailable", timestamp = DateTime.UtcNow });
                }

                _logger.LogInformation("Health check passed");
                return Ok(new 
                { 
                    status = "healthy",
                    timestamp = DateTime.UtcNow,
                    service = "Shopping Mart API",
                    version = "1.0",
                    database = "connected"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Health check failed");
                return StatusCode(503, new { status = "unhealthy", error = ex.Message, timestamp = DateTime.UtcNow });
            }
        }

        /// <summary>
        /// Ready check - verifies application is fully initialized
        /// </summary>
        [HttpGet("ready")]
        [AllowAnonymous]
        public async Task<IActionResult> Ready()
        {
            try
            {
                var canConnectToDb = await _context.Database.CanConnectAsync();
                
                if (!canConnectToDb)
                {
                    return StatusCode(503, new { ready = false });
                }

                return Ok(new { ready = true, timestamp = DateTime.UtcNow });
            }
            catch
            {
                return StatusCode(503, new { ready = false });
            }
        }

        /// <summary>
        /// Liveness check - verifies the application is running
        /// </summary>
        [HttpGet("live")]
        [AllowAnonymous]
        public IActionResult Live()
        {
            return Ok(new { alive = true, timestamp = DateTime.UtcNow });
        }
    }
}
