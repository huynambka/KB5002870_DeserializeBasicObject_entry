using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities.WebTemplateExtensions;

[ClientCallableType(Name = "SiteScriptActionOutcome", ServerTypeId = "bec8b5df-f59a-495c-bb30-0725e9cea105", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal enum SiteScriptActionOutcome : ulong
{
	Success,
	Failure,
	NoOp,
	SucceededWithException
}
