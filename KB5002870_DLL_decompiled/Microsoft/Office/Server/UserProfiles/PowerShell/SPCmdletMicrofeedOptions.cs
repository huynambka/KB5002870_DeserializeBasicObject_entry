using System;
using System.Text;
using Microsoft.Office.Server.Administration;

namespace Microsoft.Office.Server.UserProfiles.PowerShell;

internal sealed class SPCmdletMicrofeedOptions
{
	internal bool m_AsyncRefs;

	internal int m_CacheLookupMs;

	internal int m_MaxMentions;

	internal int m_MaxPostLength;

	internal int m_MaxTags;

	public bool AsyncRefs
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int MaxCacheMs
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int MaxMentions
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int MaxPostLength
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public int MaxTags
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
		set
		{
		}
	}

	public SPCmdletMicrofeedOptions(Microsoft.Office.Server.Administration.UserProfileApplicationProxy userProfileApplicationProxy, Guid partitionId)
	{
	}

	internal void Update(bool? userAsyncRefs, int userMaxPostLength, int userMaxMentions, int userMaxTags, int cacheMs, out StringBuilder result)
	{
	}
}
