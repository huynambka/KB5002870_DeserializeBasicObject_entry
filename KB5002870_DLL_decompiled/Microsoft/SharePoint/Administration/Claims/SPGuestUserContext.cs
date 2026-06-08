using System;
using System.Security.Principal;

namespace Microsoft.SharePoint.Administration.Claims;

internal class SPGuestUserContext : IIdentity
{
	private bool _isAuthenticated;

	private string _name = string.Empty;

	private SPUserToken _userToken;

	public string AuthenticationType => "OAuth";

	public bool IsAuthenticated
	{
		get
		{
			return _isAuthenticated;
		}
		private set
		{
			_isAuthenticated = value;
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		private set
		{
			_name = value;
		}
	}

	public SPUserToken UserToken
	{
		get
		{
			return _userToken;
		}
		private set
		{
			_userToken = value;
		}
	}

	public SPGuestUserContext(string userEncodedIdentityClaim, string serializedUserToken)
	{
		TrySetUserContext(userEncodedIdentityClaim, serializedUserToken);
	}

	private void TrySetUserContext(string userEncodedIdentityClaim, string serializedUserToken)
	{
		UserToken = new SPUserToken(Convert.FromBase64String(serializedUserToken));
		Name = userEncodedIdentityClaim;
		IsAuthenticated = true;
	}
}
