using System;
using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Microsoft.ProjectServer;

internal static class UserDictionaryExtensions
{
	public static bool TryGetValue(this Lazy<Dictionary<Guid, Lazy<SPUser>>> allUsers, Guid userId, out SPUser user)
	{
		if (allUsers.Value.ContainsKey(userId))
		{
			user = allUsers.Value[userId].Value;
			return true;
		}
		user = null;
		return false;
	}

	public static bool ContainsKey(this Lazy<Dictionary<Guid, Lazy<SPUser>>> allUsers, Guid userId)
	{
		return allUsers.Value.ContainsKey(userId);
	}

	public static void AddOrUpdate(this Lazy<Dictionary<Guid, Lazy<SPUser>>> allUsers, Guid userId, SPUser user)
	{
		allUsers.Value[userId] = new Lazy<SPUser>(() => user);
	}
}
