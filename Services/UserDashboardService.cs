using InterviewTask2B.DTOs;
using RestSharp;

namespace InterviewTask2B.Services
{
	public class UserDashboardService
	{
		private readonly RestClient _client;
		private readonly ILogger<UserDashboardService> _logger;

		public UserDashboardService(RestClient client, ILogger<UserDashboardService> logger)
		{
			_client = client;
			_logger = logger;
		}

		public async Task<UserDashboardInfo> GetUserData(int userId)
		{
			if (userId <= 0)
			{
				_logger.LogWarning("GetUserData called with invalid userId: {UserId}", userId);
				throw new ArgumentException("User ID must be a positive integer.", nameof(userId));
			}

			_logger.LogInformation("Fetching dashboard data for user {UserId}", userId);

			try
			{
				Task<UserProfile> userProfileTask = GetUserProfileAsync(userId);
				Task<List<UserOrder>> recentOrdersTask = GetRecentOrdersAsync(userId);
				Task<List<UserNotification>> notificationsTask = GetUserNotificationsAsync(userId);

				await Task.WhenAll(userProfileTask, recentOrdersTask, notificationsTask);

				_logger.LogInformation("Successfully fetched all dashboard data for user {UserId}", userId);

				return new UserDashboardInfo
				{
					UserId = userId,
					Profile = userProfileTask.Result,
					RecentOrders = recentOrdersTask.Result,
					Notifications = notificationsTask.Result
				};
			}
			catch (HttpRequestException ex)
			{
				_logger.LogError(ex, "HTTP error while fetching dashboard data for user {UserId}", userId);
				throw;
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Unexpected error while fetching dashboard data for user {UserId}", userId);
				throw;
			}
		}

		private async Task<UserProfile> GetUserProfileAsync(int userId)
		{
			_logger.LogDebug("Fetching profile for user {UserId}", userId);
			var request = new RestRequest($"api/mock/externaldata/profile/{userId}");
			var response = await _client.ExecuteGetAsync<UserProfile>(request);

			if (!response.IsSuccessful)
			{
				_logger.LogError("Failed to fetch profile for user {UserId}. Status: {StatusCode}, Error: {ErrorMessage}",
					userId, response.StatusCode, response.ErrorMessage);
				throw new HttpRequestException($"Failed to fetch profile for user {userId}. Status: {response.StatusCode}");
			}

			return response.Data!;
		}

		private async Task<List<UserOrder>> GetRecentOrdersAsync(int userId)
		{
			_logger.LogDebug("Fetching orders for user {UserId}", userId);
			var request = new RestRequest($"api/mock/externaldata/orders/{userId}");
			var response = await _client.ExecuteGetAsync<List<UserOrder>>(request);

			if (!response.IsSuccessful)
			{
				_logger.LogError("Failed to fetch orders for user {UserId}. Status: {StatusCode}, Error: {ErrorMessage}",
					userId, response.StatusCode, response.ErrorMessage);
				throw new HttpRequestException($"Failed to fetch orders for user {userId}. Status: {response.StatusCode}");
			}

			return response.Data ?? [];
		}

		private async Task<List<UserNotification>> GetUserNotificationsAsync(int userId)
		{
			_logger.LogDebug("Fetching notifications for user {UserId}", userId);
			var request = new RestRequest($"api/mock/externaldata/notifications/{userId}");
			var response = await _client.ExecuteGetAsync<List<UserNotification>>(request);

			if (!response.IsSuccessful)
			{
				_logger.LogError("Failed to fetch notifications for user {UserId}. Status: {StatusCode}, Error: {ErrorMessage}",
					userId, response.StatusCode, response.ErrorMessage);
				throw new HttpRequestException($"Failed to fetch notifications for user {userId}. Status: {response.StatusCode}");
			}

			return response.Data ?? [];
		}
	}
}
