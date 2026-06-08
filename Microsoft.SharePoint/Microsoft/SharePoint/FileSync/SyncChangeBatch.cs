using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200346C RID: 13420
	internal class SyncChangeBatch : SyncRecordCollection
	{
		// Token: 0x0601F536 RID: 128310 RVA: 0x00AC3332 File Offset: 0x00AC1532
		public SyncChangeBatch(string syncToken)
			: this(syncToken, SyncView.NotSet)
		{
		}

		// Token: 0x0601F537 RID: 128311 RVA: 0x00AC333C File Offset: 0x00AC153C
		public SyncChangeBatch(string syncToken, SyncView view)
		{
			base.SyncToken = SyncToken.Parse(syncToken);
			this.View = view;
		}

		// Token: 0x1700A190 RID: 41360
		// (get) Token: 0x0601F538 RID: 128312 RVA: 0x00AC3357 File Offset: 0x00AC1557
		// (set) Token: 0x0601F539 RID: 128313 RVA: 0x00AC335F File Offset: 0x00AC155F
		public SyncView View { get; set; }
	}
}
