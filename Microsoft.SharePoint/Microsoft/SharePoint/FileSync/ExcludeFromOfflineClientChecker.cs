using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200349D RID: 13469
	internal class ExcludeFromOfflineClientChecker : BaseFeatureChecker
	{
		// Token: 0x0601F680 RID: 128640 RVA: 0x00ACADF6 File Offset: 0x00AC8FF6
		public override bool IsFeatureActive(SPList list, SyncClientInfo clientInfo)
		{
			return list.EffectiveExcludeFromOfflineClient || list.ParentWeb.EffectiveExcludeFromOfflineClient;
		}

		// Token: 0x1700A1FA RID: 41466
		// (get) Token: 0x0601F681 RID: 128641 RVA: 0x00ACAE0D File Offset: 0x00AC900D
		public override Exception Exception
		{
			get
			{
				return new SyncNotConfiguredException(3030, "Sync is not supported when ExcludeFromOfflineClient is set.");
			}
		}
	}
}
