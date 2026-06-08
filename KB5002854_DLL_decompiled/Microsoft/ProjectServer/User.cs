using System;
using Microsoft.SharePoint;

namespace Microsoft.ProjectServer;

internal class User
{
	private Lazy<SPUser> _spUser;

	private string _account;

	private Guid _resourceUid;

	internal Guid ResourceUid => _resourceUid;

	internal string Account => _account;

	internal SPUser SPUser => _spUser.Value;

	public User(Guid resourceUid, string accountCredentials, Lazy<SPUser> user)
	{
		_resourceUid = resourceUid;
		_account = accountCredentials;
		_spUser = user;
	}
}
