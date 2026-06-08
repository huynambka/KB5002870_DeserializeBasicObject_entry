using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002072 RID: 8306
	internal static class ManagedMemoryCounting
	{
		// Token: 0x170061F6 RID: 25078
		// (get) Token: 0x060146ED RID: 83693 RVA: 0x007E9758 File Offset: 0x007E7958
		public static bool IsManagedMemoryCountingEnabled
		{
			get
			{
				if (ManagedMemoryCounting.s_ManagedMemoryCountingEnabled == null)
				{
					if (SPMemoryInspector.ServerProfEnabled)
					{
						try
						{
							ManagedMemoryCounting.NativeMethods.GetCountOfBytesAllocatedOnCurrentThreadAPI();
							ManagedMemoryCounting.NativeMethods.GetCountOfLargeObjectHeapBytesAllocatedOnCurrentThreadAPI();
							ManagedMemoryCounting.s_ManagedMemoryCountingEnabled = new bool?(true);
							goto IL_008B;
						}
						catch (EntryPointNotFoundException)
						{
							ULS.SendTraceTag(1311552U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Unable to retrieve count of managed memory bytes allocated, active version of ServerProf is too old.");
							ManagedMemoryCounting.s_ManagedMemoryCountingEnabled = new bool?(false);
							goto IL_008B;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(1360350U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Error retrieving count of managed memory bytes allocated: {0}", new object[] { ex });
							ManagedMemoryCounting.s_ManagedMemoryCountingEnabled = new bool?(false);
							goto IL_008B;
						}
					}
					ManagedMemoryCounting.s_ManagedMemoryCountingEnabled = new bool?(false);
				}
				IL_008B:
				return ManagedMemoryCounting.s_ManagedMemoryCountingEnabled.Value;
			}
		}

		// Token: 0x060146EE RID: 83694 RVA: 0x007E9818 File Offset: 0x007E7A18
		public static ulong GetCountOfManagedBytesAllocatedOnCurrentThread(bool onlyLOH)
		{
			if (ManagedMemoryCounting.IsManagedMemoryCountingEnabled)
			{
				try
				{
					if (onlyLOH)
					{
						return ManagedMemoryCounting.NativeMethods.GetCountOfLargeObjectHeapBytesAllocatedOnCurrentThreadAPI();
					}
					return ManagedMemoryCounting.NativeMethods.GetCountOfBytesAllocatedOnCurrentThreadAPI();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1311553U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Error retrieving count of managed memory bytes allocated: {0}", new object[] { ex });
				}
			}
			return 0UL;
		}

		// Token: 0x0400D5B0 RID: 54704
		private static bool? s_ManagedMemoryCountingEnabled;

		// Token: 0x02002073 RID: 8307
		private static class NativeMethods
		{
			// Token: 0x060146EF RID: 83695
			[DllImport("ServerProf.DLL", EntryPoint = "GetCountOfBytesAllocatedOnCurrentThread")]
			internal static extern ulong GetCountOfBytesAllocatedOnCurrentThreadAPI();

			// Token: 0x060146F0 RID: 83696
			[DllImport("ServerProf.DLL", EntryPoint = "GetCountOfLargeObjectHeapBytesAllocatedOnCurrentThread")]
			internal static extern ulong GetCountOfLargeObjectHeapBytesAllocatedOnCurrentThreadAPI();
		}
	}
}
