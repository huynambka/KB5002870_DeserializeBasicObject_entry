using Microsoft.Office.Project.Conversion;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "8ead628a-fec3-4780-907b-f9d83a0c3080", ObjectIdentityPropertyName = "ObjectId", ObjectUrlPathPropertyName = "UrlPath", PatchUpdateMethodClientName = "RESTfulUpdate", FactoryType = typeof(ProjectEngagementTimephasedPeriodObjectFactory), SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Engagements('{engagementid}')/GetTimephasedByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}',scale='{timescale}',contourType='{contourType}')('{yyyy-MM-dd}')")]
public class ProjectEngagementTimephasedPeriod : EngagementTimephasedPeriod
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Projects('{projectid}')/Engagements('{engagementid}')/GetTimephasedByUrl(start='{yyyy-MM-dd}',end='{yyyy-MM-dd}',scale='{timescale}',contourType='{contourType}')('{yyyy-MM-dd}')";

	internal ProjectEngagementTimephasedPeriod()
		: this(null)
	{
	}

	internal ProjectEngagementTimephasedPeriod(TextConverter overrideConverter)
		: base(overrideConverter)
	{
	}
}
