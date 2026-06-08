using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003499 RID: 13465
	internal class ForceCheckOutChecker : BaseFeatureChecker
	{
		// Token: 0x0601F672 RID: 128626 RVA: 0x00ACAC97 File Offset: 0x00AC8E97
		public override bool IsFeatureActive(SPList list, SyncClientInfo clientInfo)
		{
			return list.ForceCheckout;
		}

		// Token: 0x1700A1F4 RID: 41460
		// (get) Token: 0x0601F673 RID: 128627 RVA: 0x00ACAC9F File Offset: 0x00AC8E9F
		public override Exception Exception
		{
			get
			{
				return new SyncNotConfiguredException(3020, "Sync on library requiring checkout is not supported.");
			}
		}
	}
}
