using System;

namespace Microsoft.SharePoint.Packaging;

internal interface ISearchConfigSource
{
	Guid GetSearchConfigWebId();
}
