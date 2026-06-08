using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200349C RID: 13468
	internal class IrmChecker : BaseFeatureChecker
	{
		// Token: 0x0601F67D RID: 128637 RVA: 0x00ACADC6 File Offset: 0x00AC8FC6
		public override bool IsFeatureActive(SPList list, SyncClientInfo clientInfo)
		{
			return list.IrmEnabled && SPIrmSettingsHelper.IsSiteSubscriptionIrmEnabled(list.ParentWeb);
		}

		// Token: 0x1700A1F9 RID: 41465
		// (get) Token: 0x0601F67E RID: 128638 RVA: 0x00ACADDD File Offset: 0x00AC8FDD
		public override Exception Exception
		{
			get
			{
				return new SyncNotConfiguredException(3018, "Sync on IRM library is not implemented.");
			}
		}
	}
}
