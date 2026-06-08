using System;
using System.Runtime.ConstrainedExecution;
using Microsoft.Win32.SafeHandles;

namespace BranchCache
{
	// Token: 0x02001FDF RID: 8159
	internal class PeerDistInstanceSafeHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06014196 RID: 82326 RVA: 0x007C802F File Offset: 0x007C622F
		private PeerDistInstanceSafeHandle()
			: base(true)
		{
		}

		// Token: 0x06014197 RID: 82327 RVA: 0x007C8038 File Offset: 0x007C6238
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		protected override bool ReleaseHandle()
		{
			return PeerDist.Shutdown(this) != 0U;
		}
	}
}
