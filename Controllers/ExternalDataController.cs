using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace MockApi.Controllers
{
	[ApiController]
	[Route("api/mock/[controller]")]
	public class ExternalDataController : ControllerBase
	{
		// GET: api/mock/externaldata/profile/123
		[HttpGet("profile/{userId}")]
		public IActionResult GetUserProfile(string userId)
		{
			var profile = new
			{
				UserId = userId,
				Name = "Ahmed Ali",
				Email = "ahmed.ali@example.com",
				JoinedDate = DateTime.UtcNow.AddYears(-2)
			};

			return Ok(profile);
		}

		// GET: api/mock/externaldata/orders/123
		[HttpGet("orders/{userId}")]
		public IActionResult GetUserOrders(string userId)
		{
			var orders = new List<object>
			{
				new { OrderId = 1, Product = "Laptop", Amount = 1500, Date = DateTime.UtcNow.AddDays(-10) },
				new { OrderId = 2, Product = "Mouse", Amount = 25, Date = DateTime.UtcNow.AddDays(-5) },
				new { OrderId = 3, Product = "Keyboard", Amount = 45, Date = DateTime.UtcNow.AddDays(-2) }
			};

			return Ok(orders);
		}

		// GET: api/mock/externaldata/notifications/123
		[HttpGet("notifications/{userId}")]
		public IActionResult GetUserNotifications(string userId)
		{
			var notifications = new List<object>
			{
				new { NotificationId = 1, Message = "Your order has been shipped", Date = DateTime.UtcNow.AddHours(-4) },
				new { NotificationId = 2, Message = "New login from unknown device", Date = DateTime.UtcNow.AddHours(-2) }
			};

			return Ok(notifications);
		}
	}
}