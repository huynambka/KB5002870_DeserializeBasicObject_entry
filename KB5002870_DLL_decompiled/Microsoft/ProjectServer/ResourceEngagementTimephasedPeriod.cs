using Microsoft.Office.Project.Conversion;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "6eabf361-b1c3-4302-b9c8-82d3df5c7e8f", ObjectIdentityPropertyName = "ObjectId", ObjectUrlPathPropertyName = "UrlPath", PatchUpdateMethodClientName = "RESTfulUpdate", FactoryType = typeof(ResourceEngagementTimephasedPeriodObjectFactory), SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Engagements('{engagementid}')/GetTimephasedByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}',scale='{timescale}',contourType='{contourType}')('{yyyy-MM-dd}')")]
public class ResourceEngagementTimephasedPeriod : EngagementTimephasedPeriod
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Engagements('{engagementid}')/GetTimephasedByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}',scale='{timescale}',contourType='{contourType}')('{yyyy-MM-dd}')";

	internal ResourceEngagementTimephasedPeriod()
		: this(null)
	{
	}

	internal ResourceEngagementTimephasedPeriod(TextConverter overrideConverter)
		: base(overrideConverter)
	{
	}
}
