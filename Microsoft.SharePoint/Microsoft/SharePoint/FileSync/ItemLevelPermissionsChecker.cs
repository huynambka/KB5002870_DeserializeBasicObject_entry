using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200349F RID: 13471
	internal class ItemLevelPermissionsChecker : BaseFeatureChecker
	{
		// Token: 0x0601F686 RID: 128646 RVA: 0x00ACAE57 File Offset: 0x00AC9057
		public override bool IsFeatureActive(SPList list, SyncClientInfo clientInfo)
		{
			return list.ReadSecurity != 1 || list.WriteSecurity != 1;
		}

		// Token: 0x1700A1FC RID: 41468
		// (get) Token: 0x0601F687 RID: 128647 RVA: 0x00ACAE70 File Offset: 0x00AC9070
		public override Exception Exception
		{
			get
			{
				return new SyncNotConfiguredException(3041, "Sync is not supported when ReadSecurity/WriteSecurity is set to any option other than read/write all items.");
			}
		}
	}
}
