using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal interface ISPScaleOutDatabaseMapProvider
{
	Guid Id { get; }

	IList<SPScaleOutDatabaseMapEntry> GetScaleOutDatabaseMap();
}
