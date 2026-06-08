using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint;

[DataContract]
internal class SPServerToAppServerAccessTokenCacheEntry
{
	[DataMember]
	public string Token { get; set; }

	[DataMember]
	public DateTime ExpirationDateTime { get; set; }

	[DataMember]
	public string CorrelationId { get; set; }
}
