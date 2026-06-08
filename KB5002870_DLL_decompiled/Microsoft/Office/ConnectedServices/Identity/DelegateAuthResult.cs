using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace Microsoft.Office.ConnectedServices.Identity;

[DataContract]
[Serializable]
public class DelegateAuthResult : AuthResult
{
	private const string UserConsentsString = "UserConsents";

	private const string ScopeMatchInfoString = "ScopeMatchInfo";

	private const string ProviderAppIdString = "ProviderAppId";

	[DataMember]
	private bool _isFirstPartyApp;

	[DataMember]
	private Scope _userConsents;

	[DataMember]
	private string _providerAppId;

	[DataMember]
	private ScopeItemMatches _scopeMatchInfo;

	public ScopeItemMatches ScopeMatchInfo => _scopeMatchInfo;

	public override Scope UserConsents => _userConsents;

	public override string ProviderAppId => _providerAppId;

	public override bool IsFirstPartyApp()
	{
		return _isFirstPartyApp;
	}

	public DelegateAuthResult(bool authSuccessful, TokenLocation tokenLoc, Scope availableScope, ScopeItemMatches scopeMatchInfo, string providerAppId, AuthFailure authFailure = null)
		: base(authSuccessful, tokenLoc, authFailure)
	{
		_userConsents = availableScope;
		_scopeMatchInfo = scopeMatchInfo;
		_providerAppId = providerAppId;
	}

	public DelegateAuthResult(ParsedDelegateAuthResult parsedDelegateAuthResult)
		: base(parsedDelegateAuthResult)
	{
		if (parsedDelegateAuthResult != null)
		{
			_userConsents = ((parsedDelegateAuthResult.UserConsents == null) ? Scope.None : parsedDelegateAuthResult.UserConsents);
			_scopeMatchInfo = parsedDelegateAuthResult.ScopeMatchInfo;
			_providerAppId = (string.IsNullOrEmpty(parsedDelegateAuthResult.ProviderAppId) ? string.Empty : parsedDelegateAuthResult.ProviderAppId);
			_isFirstPartyApp = parsedDelegateAuthResult.IsFirstPartyApp;
		}
		else
		{
			DefaultInit();
		}
	}

	private void DefaultInit()
	{
		_userConsents = Scope.None;
		_scopeMatchInfo = ScopeItemMatches.None;
		_providerAppId = string.Empty;
	}

	public override string ToString()
	{
		return base.ToString() + string.Format(CultureInfo.InvariantCulture, "({0}:{1})", new object[2] { "UserConsents", _userConsents }) + string.Format(CultureInfo.InvariantCulture, "({0}:{1})", new object[2] { "AuthSuccessful", base.AuthSuccessful }) + string.Format(CultureInfo.InvariantCulture, "({0}:{1})", new object[2] { "ProviderAppId", ProviderAppId });
	}
}
