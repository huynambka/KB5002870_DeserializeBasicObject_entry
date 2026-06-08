using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Internal
{
	// Token: 0x02001C7F RID: 7295
	[Guid("78d8b21f-87e3-43d1-9fbf-f2352722a49a")]
	[SubsetCallableType(Internal = true)]
	public static class SPKillSwitch
	{
		// Token: 0x060120B8 RID: 73912 RVA: 0x006F26AC File Offset: 0x006F08AC
		static SPKillSwitch()
		{
			try
			{
				SPKillSwitch.EnsureInitialized();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9266584U, ULSCat.msoulscat_WSS_KillSwitch, ULSTraceLevel.Unexpected, "SPKillSwitch static constructor failed. Exception: {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x060120B9 RID: 73913 RVA: 0x006F26FC File Offset: 0x006F08FC
		public static bool IsActivated(Guid id, string lastModifiedDate, string label)
		{
			return false;
		}

		// Token: 0x060120BA RID: 73914 RVA: 0x006F26FF File Offset: 0x006F08FF
		[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedExternalType)]
		public static IReadOnlyCollection<Guid> GetActivatedKillSwitches()
		{
			return (IReadOnlyCollection<Guid>)new Guid[0];
		}

		// Token: 0x060120BB RID: 73915 RVA: 0x006F270C File Offset: 0x006F090C
		private static void EnsureInitialized()
		{
		}

		// Token: 0x060120BC RID: 73916 RVA: 0x006F270E File Offset: 0x006F090E
		private static void RefreshMemoryCache()
		{
		}

		// Token: 0x060120BD RID: 73917 RVA: 0x006F2710 File Offset: 0x006F0910
		private static void RefreshNativeMemoryCache()
		{
		}
	}
}
