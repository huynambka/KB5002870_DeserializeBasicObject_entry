using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common;

[DataContract]
public class OAuthResponse
{
	[DataMember(Name = "access_token")]
	public string AccessToken;

	[DataMember(Name = "token_type")]
	public string TokenType;

	[DataMember(Name = "expires_in")]
	public int ExpiresIn;

	public OAuthResponse()
	{
		AccessToken = string.Empty;
		TokenType = string.Empty;
		ExpiresIn = 0;
	}
}
