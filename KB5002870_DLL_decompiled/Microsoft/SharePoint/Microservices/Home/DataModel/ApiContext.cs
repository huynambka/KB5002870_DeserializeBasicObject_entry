using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Microservices.Home.DataModel;

[DataContract]
internal class ApiContext
{
	[DataMember]
	public string PortalUrl { get; set; }

	[DataMember]
	public string MySiteUrl { get; set; }

	[DataMember]
	public string SearchCenterUrl { get; set; }

	[DataMember]
	public bool OfficeGraphEnabled { get; set; }

	[DataMember]
	public bool HasMultipleTenantInstances { get; set; }

	[DataMember]
	public long ExperienceState { get; set; }
}
