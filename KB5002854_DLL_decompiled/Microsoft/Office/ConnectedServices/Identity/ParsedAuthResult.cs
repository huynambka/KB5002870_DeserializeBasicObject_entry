using System;

namespace Microsoft.Office.ConnectedServices.Identity;

[Serializable]
public class ParsedAuthResult
{
	public bool AuthSuccessful { get; set; }

	public string ConfigIdentifier { get; set; }

	public TokenLocation TokenAcquiredFrom { get; set; }

	public virtual AuthResult CreateAuthResult()
	{
		return new AuthResult(this);
	}
}
