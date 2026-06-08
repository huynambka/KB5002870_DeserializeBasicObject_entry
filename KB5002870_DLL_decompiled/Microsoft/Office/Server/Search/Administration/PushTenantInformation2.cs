using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
internal sealed class PushTenantInformation2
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

	[DataMember]
	public HybridFeaturesFlags HybridFeatures;
}
