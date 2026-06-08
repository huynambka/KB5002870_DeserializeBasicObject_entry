using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(ServerTypeId = "{FAB75DA0-CA59-458D-A47E-B99AF4BCB2A0}", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
internal enum PageColumnState
{
	NotSitePage,
	SingleColumn,
	MultiColumn
}
