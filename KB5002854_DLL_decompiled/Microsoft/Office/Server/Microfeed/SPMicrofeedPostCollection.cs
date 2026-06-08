using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client.Microfeed;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Microfeed;

[Obsolete("Please use SPSocialPost[] instead", false)]
public class SPMicrofeedPostCollection : IEnumerable<SPMicrofeedPost>, IEnumerable
{
	public int Count
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public SPMicrofeedPost this[int index]
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public static SPMicrofeedPostCollection ToServer(MicrofeedPostCollection clientObj)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void ResolveUserEntities(SPServiceContext callerContext)
	{
	}

	public void Add(SPMicrofeedPost mbpReply)
	{
	}

	public SPMicrofeedPost At(int index)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal void Sort()
	{
	}

	internal void Clear()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<SPMicrofeedPost> GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
