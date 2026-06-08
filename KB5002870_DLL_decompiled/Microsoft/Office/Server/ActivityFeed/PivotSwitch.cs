using System.Collections.Generic;

namespace Microsoft.Office.Server.ActivityFeed;

internal class PivotSwitch
{
	internal Dictionary<long, Dictionary<string, Microsoft.Office.Server.ActivityFeed.DeDupeList>> EventsPerOwnerPerType
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal PivotSwitch()
	{
	}

	internal void Add(ActivityEvent ae, string typeName, string changeKey, string addKey, string removeKey)
	{
	}

	internal void Remove(long entityId, string typeName, string changeKey, string addKey, string removeKey)
	{
	}

	internal ActivityEvent Get(long entityId, string typeName, string changeKey, string addKey, string removeKey)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
