using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Microfeed;

internal sealed class SPMicrofeedContentDataCollection : IExtensibleDataObject
{
	internal List<Microsoft.Office.Server.Microfeed.SPMicrofeedContentData> ContentDataCollection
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

	internal SPMicrofeedContentDataCollection()
	{
	}

	internal void SetContentUri(string contentUri)
	{
	}

	internal void UpdateContentUri(string contentUri)
	{
	}

	internal void AddContentData(SPMicrofeedDataLink dataLink)
	{
	}

	internal void Clear()
	{
	}

	internal List<string> AccountNames()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<string> MicroFeedUserEntityUniqueIds()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<SPMicrofeedDataLink> DataLinks()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<SPMicrofeedDataLink> TagDataLinks()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal List<Microsoft.Office.Server.Microfeed.SPMicrofeedContentData> TrimmableContentData()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
