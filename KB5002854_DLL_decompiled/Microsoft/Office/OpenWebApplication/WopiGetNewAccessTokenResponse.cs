using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiGetNewAccessTokenResponse
{
	[DataMember]
	public string AccessToken { get; set; }

	[DataMember]
	public long AccessTokenExpiry { get; set; }

	public WopiGetNewAccessTokenResponse()
	{
		AccessToken = string.Empty;
		AccessTokenExpiry = 0L;
	}
}
