using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class UserInfoCache
{
	private class UserCacheEntry
	{
		private int _id;

		private string _displayName;

		private string _loginName;

		private bool _isDomainGroup;

		public int Id => _id;

		public string DisplayName => _displayName;

		public string LoginName => _loginName;

		public bool IsDomainGroup => _isDomainGroup;

		internal UserCacheEntry(SPUser user)
		{
			_id = ((SPMember)user).ID;
			_displayName = ((SPPrincipal)user).Name;
			_loginName = ((SPPrincipal)user).LoginName;
			_isDomainGroup = user.IsDomainGroup;
		}

		internal UserCacheEntry(int id, string displayName, string loginName)
		{
			_id = id;
			_displayName = displayName;
			_loginName = loginName;
		}
	}

	private Dictionary<Guid, Dictionary<int, UserCacheEntry>> _userInfoCache = new Dictionary<Guid, Dictionary<int, UserCacheEntry>>();

	internal void GetUserInformation(SPWeb web, SPFieldUserValue user, out string displayName, out string loginName, out bool isDomainGroup)
	{
		Guid iD = web.ID;
		if (!_userInfoCache.TryGetValue(iD, out var value))
		{
			value = new Dictionary<int, UserCacheEntry>();
			_userInfoCache.Add(iD, value);
		}
		if (!value.TryGetValue(((SPFieldLookupValue)user).LookupId, out var value2))
		{
			try
			{
				value2 = ((user.User == null) ? new UserCacheEntry(((SPFieldLookupValue)user).LookupId, ((SPFieldLookupValue)user).LookupValue, ((SPFieldLookupValue)user).LookupValue) : new UserCacheEntry(user.User));
			}
			catch (UnauthorizedAccessException)
			{
				ULS.SendTraceTag(1831891816u, ULSCat.msoulscat_formservices_runtime_dataconnections, ULSTraceLevel.Verbose, "Ignoring UnauthorizedAccessException when getting information about a user (id={0}, lookupValue={1}).", ((SPFieldLookupValue)user).LookupId, ((SPFieldLookupValue)user).LookupValue);
				value2 = new UserCacheEntry(((SPFieldLookupValue)user).LookupId, ((SPFieldLookupValue)user).LookupValue, string.Empty);
			}
			value.Add(value2.Id, value2);
		}
		displayName = value2.DisplayName;
		loginName = value2.LoginName;
		isDomainGroup = value2.IsDomainGroup;
	}
}
