namespace Microsoft.Office.Access.Services;

public sealed class PresenceUserInfo
{
	public PresenceUserId User { get; set; }

	public string UserColor { get; set; }

	public int NumberOfTimesInSession { get; set; }

	public PresenceUserInfo()
		: this(null, null)
	{
	}

	public PresenceUserInfo(PresenceUserId user, string userColor)
	{
		User = user;
		UserColor = userColor;
		NumberOfTimesInSession = 1;
	}
}
