namespace Microsoft.SharePoint;

internal sealed class UserRequestPair
{
	private SPUser user;

	private SPListItem request;

	internal SPUser User
	{
		get
		{
			return user;
		}
		set
		{
			user = value;
		}
	}

	internal SPListItem Request
	{
		get
		{
			return request;
		}
		set
		{
			request = value;
		}
	}

	internal UserRequestPair(SPUser user, SPListItem request)
	{
		this.user = user;
		this.request = request;
	}
}
