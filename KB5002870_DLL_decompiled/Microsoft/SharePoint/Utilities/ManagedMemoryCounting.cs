using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal static class ManagedMemoryCounting
{
	private static class NativeMethods
	{
		[DllImport("ServerProf.DLL", EntryPoint = "GetCountOfBytesAllocatedOnCurrentThread")]
		internal static extern ulong GetCountOfBytesAllocatedOnCurrentThreadAPI();

		[DllImport("ServerProf.DLL", EntryPoint = "GetCountOfLargeObjectHeapBytesAllocatedOnCurrentThread")]
		internal static extern ulong GetCountOfLargeObjectHeapBytesAllocatedOnCurrentThreadAPI();
	}

	private static bool? s_ManagedMemoryCountingEnabled;

	public static bool IsManagedMemoryCountingEnabled
	{
		get
		{
			if (!s_ManagedMemoryCountingEnabled.HasValue)
			{
				if (SPMemoryInspector.ServerProfEnabled)
				{
					try
					{
						NativeMethods.GetCountOfBytesAllocatedOnCurrentThreadAPI();
						NativeMethods.GetCountOfLargeObjectHeapBytesAllocatedOnCurrentThreadAPI();
						s_ManagedMemoryCountingEnabled = true;
					}
					catch (EntryPointNotFoundException)
					{
						ULS.SendTraceTag(1311552u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Unable to retrieve count of managed memory bytes allocated, active version of ServerProf is too old.");
						s_ManagedMemoryCountingEnabled = false;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1360350u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Error retrieving count of managed memory bytes allocated: {0}", ex2);
						s_ManagedMemoryCountingEnabled = false;
					}
				}
				else
				{
					s_ManagedMemoryCountingEnabled = false;
				}
			}
			return s_ManagedMemoryCountingEnabled.Value;
		}
	}

	public static ulong GetCountOfManagedBytesAllocatedOnCurrentThread(bool onlyLOH)
	{
		if (IsManagedMemoryCountingEnabled)
		{
			try
			{
				if (onlyLOH)
				{
					return NativeMethods.GetCountOfLargeObjectHeapBytesAllocatedOnCurrentThreadAPI();
				}
				return NativeMethods.GetCountOfBytesAllocatedOnCurrentThreadAPI();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1311553u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Error retrieving count of managed memory bytes allocated: {0}", ex);
			}
		}
		return 0uL;
	}
}
