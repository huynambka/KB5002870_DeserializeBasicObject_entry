using System.Runtime.Serialization;

namespace Microsoft.Office.OpenWebApplication;

[DataContract]
internal class WopiCheckEcosystemResponse
{
	[DataMember]
	public bool SupportsContainers { get; set; }

	[DataMember]
	public long AccessTokenExpiry { get; set; }

	public WopiCheckEcosystemResponse()
	{
		SupportsContainers = false;
		AccessTokenExpiry = 0L;
	}
}
