using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Internal;

[Guid("78d8b21f-87e3-43d1-9fbf-f2352722a49a")]
[SubsetCallableType(Internal = true)]
public static class SPKillSwitch
{
	static SPKillSwitch()
	{
		try
		{
			EnsureInitialized();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9266584u, ULSCat.msoulscat_WSS_KillSwitch, ULSTraceLevel.Unexpected, "SPKillSwitch static constructor failed. Exception: {0}", ex.ToString());
		}
	}

	public static bool IsActivated(Guid id, string lastModifiedDate, string label)
	{
		return false;
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
	public static IReadOnlyCollection<Guid> GetActivatedKillSwitches()
	{
		return (IReadOnlyCollection<Guid>)(object)new Guid[0];
	}

	private static void EnsureInitialized()
	{
	}

	private static void RefreshMemoryCache()
	{
	}

	private static void RefreshNativeMemoryCache()
	{
	}
}
