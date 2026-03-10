using InterviewTask2B.Services;
using Microsoft.AspNetCore.Mvc;

namespace InterviewTask2B.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class UserDashboardController : ControllerBase
	{
		private readonly UserDashboardService _dashboardService;
		private readonly ILogger<UserDashboardController> _logger;

		public UserDashboardController(UserDashboardService dashboardService, ILogger<UserDashboardController> logger)
		{
			_dashboardService = dashboardService;
			_logger = logger;
		}

		// GET api/userdashboard/5
		[HttpGet("{userId}")]
		public async Task<IActionResult> GetUserDashboard(int userId)
		{
			try
			{
				var dashboard = await _dashboardService.GetUserData(userId);
				return Ok(dashboard);
			}
			catch (ArgumentException ex)
			{
				_logger.LogWarning(ex, "Bad request for user {UserId}", userId);
				return BadRequest(new { error = ex.Message });
			}
			catch (HttpRequestException ex)
			{
				_logger.LogError(ex, "External service error for user {UserId}", userId);
				return StatusCode(502, new { error = "Failed to retrieve data from an external service." });
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Unexpected error for user {UserId}", userId);
				return StatusCode(500, new { error = "An unexpected error occurred." });
			}
		}
	}
}
