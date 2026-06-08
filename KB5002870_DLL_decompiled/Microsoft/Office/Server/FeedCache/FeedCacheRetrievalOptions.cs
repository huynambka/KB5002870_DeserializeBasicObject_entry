using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Microfeed;

namespace Microsoft.Office.Server.FeedCache;

internal class FeedCacheRetrievalOptions : IExtensibleDataObject
{
	internal List<int> DefinitionIds;

	internal DateTime? NewerThan;

	internal DateTime? OlderThan;

	internal TimeSpan Timeout;

	internal bool DropTrimmablePosts
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public ExtensionDataObject ExtensionData
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int IncludedTypes
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int MaxItemsPerEntity
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int MaxNumberEntities
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal int MaxTotalItems
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	internal FeedCacheRetrievalOptions(SPMicrofeedRetrievalOptions retOptions)
	{
	}

	internal FeedCacheRetrievalOptions()
	{
	}
}
