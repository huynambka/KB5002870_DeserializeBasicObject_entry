using System;

namespace Microsoft.Office.ConnectedServices.Identity;

[Serializable]
public class ParsedDelegateAuthResult : ParsedAuthResult
{
	public Scope UserConsents { get; set; }

	public string ProviderAppId { get; set; }

	public ScopeItemMatches ScopeMatchInfo { get; set; }

	public bool IsFirstPartyApp { get; set; }

	public override AuthResult CreateAuthResult()
	{
		return new DelegateAuthResult(this);
	}
}
