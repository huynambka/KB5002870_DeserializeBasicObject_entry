using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public sealed class PushTenantInformation
{
	[DataMember]
	public Guid PushTenantId;

	[DataMember]
	public Guid IndexPartitionId;

	[DataMember]
	public string CurrentCertificateThumbprint;

	[DataMember]
	public string Urn;

	[DataMember]
	public string AdOU;

	[DataMember]
	public string PortalUrl;
}
