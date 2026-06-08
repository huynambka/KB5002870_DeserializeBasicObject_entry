using System;

namespace Microsoft.Office.Access.Services.DataServer;

public sealed class ServerPresenceUserId : PresenceUserId, IComparable<ServerPresenceUserId>
{
	public ServerPresenceUserId(string userName, bool isApiUser)
		: base(userName, isApiUser)
	{
	}

	public int CompareTo(ServerPresenceUserId otherUser)
	{
		if (otherUser == null)
		{
			return 1;
		}
		int num = string.CompareOrdinal(base.UserName, otherUser.UserName);
		if (num == 0)
		{
			if (base.IsApiUser == otherUser.IsApiUser)
			{
				return 0;
			}
			if (otherUser.IsApiUser)
			{
				return -1;
			}
			return 1;
		}
		return num;
	}
}
