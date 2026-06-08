using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Taxonomy.Internal;

[Guid("5e2f8ea5-c5e0-4ce1-b786-31043ceaf33d")]
internal class PersistedTimeStamp : SPPersistedObject
{
	[Persisted]
	private DateTime lastUpdate;

	[Persisted]
	private int milliseconds;

	internal DateTime LastUpdate
	{
		get
		{
			DateTime minValue = DateTime.MinValue;
			minValue = lastUpdate;
			return minValue.AddMilliseconds(milliseconds);
		}
		set
		{
			lastUpdate = value;
			milliseconds = value.Millisecond;
		}
	}

	public PersistedTimeStamp()
	{
	}

	internal PersistedTimeStamp(string name, SPPersistedObject parent, Guid id)
		: base(name, parent, id)
	{
	}
}
