using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType]
internal enum AppType
{
	Doclib,
	List,
	Tenant,
	Instance,
	Feature,
	CommonList
}
