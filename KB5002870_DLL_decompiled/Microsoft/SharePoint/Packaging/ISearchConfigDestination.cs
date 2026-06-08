using System;

namespace Microsoft.SharePoint.Packaging;

internal interface ISearchConfigDestination
{
	void SetSearchConfigWebId(Guid appWebId);
}
