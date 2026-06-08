using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server;

internal interface ISPScaleOutDatabaseMapProvider
{
	Guid Id { get; }

	IList<SPScaleOutDatabaseMapEntry> GetScaleOutDatabaseMap();
}
