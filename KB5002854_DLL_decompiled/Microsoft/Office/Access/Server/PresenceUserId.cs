namespace Microsoft.Office.Access.Server;

public class PresenceUserId
{
	public string UserName { get; set; }

	public bool IsApiUser { get; set; }

	public PresenceUserId()
	{
	}

	public PresenceUserId(string userName, bool isApiUser)
	{
		UserName = userName;
		IsApiUser = isApiUser;
	}
}
