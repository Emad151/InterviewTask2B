namespace InterviewTask2B.DTOs
{
	public class UserDashboardInfo
	{
		public int UserId { get; set; }
		public UserProfile Profile { get; set; }
		public List<UserOrder> RecentOrders { get; set; }
		public List<UserNotification> Notifications { get; set; }
	}

	public class UserProfile
	{
		public string UserId { get; set; }
		public string Name { get; set; }
		public string Email { get; set; }
		public DateTime JoinedDate { get; set; }
	}

	public class UserOrder
	{
		public int OrderId { get; set; }
		public string Product { get; set; }
		public decimal Amount { get; set; }
		public DateTime Date { get; set; }
	}

	public class UserNotification
	{
		public int NotificationId { get; set; }
		public string Message { get; set; }
		public DateTime Date { get; set; }
	}
}
