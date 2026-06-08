using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal class SPScaleOutDatabaseMapEntries
{
	public List<SPScaleOutDatabaseMapEntry> Entries { get; private set; }

	public Guid Version { get; private set; }

	public DateTime CreationTime { get; private set; }

	public SPScaleOutDatabaseMapEntries()
	{
		Entries = new List<SPScaleOutDatabaseMapEntry>();
		Version = Guid.NewGuid();
		CreationTime = DateTime.UtcNow;
	}
}
