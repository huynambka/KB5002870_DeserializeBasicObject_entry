using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client.Microfeed;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Microfeed;

internal class SPMicrofeedDataCollection : IEnumerable<Microsoft.Office.Server.Microfeed.SPMicrofeedData>, IEnumerable
{
	public int Count
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public Microsoft.Office.Server.Microfeed.SPMicrofeedData this[int index]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public DateTime LastItemDeletedDate
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public SPMicrofeedDataCollection()
	{
	}

	public SPMicrofeedDataCollection(IEnumerable<Microsoft.Office.Server.Microfeed.SPMicrofeedData> dataItems)
	{
	}

	public void DeleteAll()
	{
	}

	internal static Microsoft.Office.Server.Microfeed.SPMicrofeedDataCollection ToServer(Microsoft.Office.Server.Microfeed.SPMicrofeedStore store, MicrofeedDataCollection clientObj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void Add(Microsoft.Office.Server.Microfeed.SPMicrofeedData data)
	{
	}

	public Microsoft.Office.Server.Microfeed.SPMicrofeedData At(int index)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void Clear()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<Microsoft.Office.Server.Microfeed.SPMicrofeedData> GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
