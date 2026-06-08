using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.SharepointWrappers;

public static class SharepointInterfaceWrapper
{
	private class SPGroupWrapper : ISPGroup
	{
		private SPGroup _wrapped;

		public string Name => ((SPPrincipal)_wrapped).Name;

		public IReadOnlyList<ISPUser> Users => (from u in ((IEnumerable)_wrapped.Users).OfType<SPUser>()
			select u.ToISPUser()).ToArray();

		internal SPGroupWrapper(SPGroup wrapped)
		{
			_wrapped = wrapped;
		}

		public void AddUser(string loginName, string email, string name, string notes)
		{
			_wrapped.AddUser(loginName, email, name, notes);
		}

		public void AddUserCollection(IEnumerable<SPUserInfo> newUsers)
		{
			_wrapped.Users.AddCollection(newUsers.ToArray());
		}

		public void RemoveUserCollection(IEnumerable<string> userLogins)
		{
			_wrapped.Users.RemoveCollection(userLogins.ToArray());
		}
	}

	private class SPUserWrapper : ISPUser
	{
		private SPUser _wrapped;

		public string LoginName => ((SPPrincipal)_wrapped).LoginName;

		public string Name => ((SPPrincipal)_wrapped).Name;

		public string Email => _wrapped.Email;

		public string Sid => _wrapped.Sid;

		public bool IsDomainGroup => _wrapped.IsDomainGroup;

		internal SPUserWrapper(SPUser wrapped)
		{
			_wrapped = wrapped;
		}

		public string ToEncodedClaim()
		{
			return _wrapped.ToEncodedClaim();
		}
	}

	public static ISPGroup ToISPGroup(this SPGroup group)
	{
		return new SPGroupWrapper(group);
	}

	public static ISPUser ToISPUser(this SPUser user)
	{
		return new SPUserWrapper(user);
	}
}
