using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200338C RID: 13196
	internal class IrmState
	{
		// Token: 0x17009FD4 RID: 40916
		// (get) Token: 0x0601EEB7 RID: 126647 RVA: 0x00AA9068 File Offset: 0x00AA7268
		// (set) Token: 0x0601EEB8 RID: 126648 RVA: 0x00AA9070 File Offset: 0x00AA7270
		public bool Enabled { get; private set; }

		// Token: 0x17009FD5 RID: 40917
		// (get) Token: 0x0601EEB9 RID: 126649 RVA: 0x00AA9079 File Offset: 0x00AA7279
		// (set) Token: 0x0601EEBA RID: 126650 RVA: 0x00AA9081 File Offset: 0x00AA7281
		public bool Reject { get; private set; }

		// Token: 0x17009FD6 RID: 40918
		// (get) Token: 0x0601EEBB RID: 126651 RVA: 0x00AA908A File Offset: 0x00AA728A
		// (set) Token: 0x0601EEBC RID: 126652 RVA: 0x00AA9092 File Offset: 0x00AA7292
		public int DocumentAccessExpireDays { get; private set; }

		// Token: 0x17009FD7 RID: 40919
		// (get) Token: 0x0601EEBD RID: 126653 RVA: 0x00AA909B File Offset: 0x00AA729B
		// (set) Token: 0x0601EEBE RID: 126654 RVA: 0x00AA90A3 File Offset: 0x00AA72A3
		public int PolicyState { get; private set; }

		// Token: 0x0601EEBF RID: 126655 RVA: 0x00AA90AC File Offset: 0x00AA72AC
		public IrmState(SPList list, SPEffectiveInformationRightsManagementSettings irmSettings)
		{
			this.Enabled = list.IrmEnabled;
			this.Reject = list.IrmReject;
			if (irmSettings.EnableDocumentAccessExpire)
			{
				this.DocumentAccessExpireDays = irmSettings.DocumentAccessExpireDays;
			}
			this.PolicyState = irmSettings.PolicySettingsVersion;
		}
	}
}
