using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Portal.Project;

[ClientCallableType(Name = "MyRecsCategory", ServerTypeId = "{41038706-7F8B-4dd5-B647-79CAAEA6F8E6}")]
public enum ProjectDiscoveryCategory
{
	Document,
	Site
}
