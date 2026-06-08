using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ClientCallableType(Name = "SiteDesignPrincipalRights", ServerTypeId = "dffa7a24-a685-4c75-8a9f-4c561df3545f", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal enum SiteDesignPrincipalRights : ulong
{
	None,
	View
}
