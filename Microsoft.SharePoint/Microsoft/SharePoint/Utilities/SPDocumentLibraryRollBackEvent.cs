using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002128 RID: 8488
	internal abstract class SPDocumentLibraryRollBackEvent
	{
		// Token: 0x170063F0 RID: 25584
		// (get) Token: 0x06014D45 RID: 85317 RVA: 0x00808A38 File Offset: 0x00806C38
		// (set) Token: 0x06014D46 RID: 85318 RVA: 0x00808A40 File Offset: 0x00806C40
		public int ItemId { get; private set; }

		// Token: 0x170063F1 RID: 25585
		// (get) Token: 0x06014D47 RID: 85319 RVA: 0x00808A49 File Offset: 0x00806C49
		// (set) Token: 0x06014D48 RID: 85320 RVA: 0x00808A51 File Offset: 0x00806C51
		public SPResourcePath ItemUrl { get; private set; }

		// Token: 0x170063F2 RID: 25586
		// (get) Token: 0x06014D49 RID: 85321 RVA: 0x00808A5A File Offset: 0x00806C5A
		// (set) Token: 0x06014D4A RID: 85322 RVA: 0x00808A62 File Offset: 0x00806C62
		public SPDocumentLibraryRestoreEventType EventType { get; private set; }

		// Token: 0x170063F3 RID: 25587
		// (get) Token: 0x06014D4B RID: 85323 RVA: 0x00808A6B File Offset: 0x00806C6B
		// (set) Token: 0x06014D4C RID: 85324 RVA: 0x00808A73 File Offset: 0x00806C73
		public SPDocumentLibraryRestoreStatus RestoreStatus { get; private set; }

		// Token: 0x170063F4 RID: 25588
		// (get) Token: 0x06014D4D RID: 85325 RVA: 0x00808A7C File Offset: 0x00806C7C
		// (set) Token: 0x06014D4E RID: 85326 RVA: 0x00808A84 File Offset: 0x00806C84
		public string RestoreStatusDetail { get; private set; }

		// Token: 0x170063F5 RID: 25589
		// (get) Token: 0x06014D4F RID: 85327 RVA: 0x00808A8D File Offset: 0x00806C8D
		// (set) Token: 0x06014D50 RID: 85328 RVA: 0x00808A95 File Offset: 0x00806C95
		public DateTime ChangeTime { get; private set; }

		// Token: 0x06014D51 RID: 85329 RVA: 0x00808A9E File Offset: 0x00806C9E
		public SPDocumentLibraryRollBackEvent(int itemId, SPResourcePath itemUrl, SPDocumentLibraryRestoreEventType eventType, SPDocumentLibraryRestoreStatus status, DateTime changeTime, string statusDetail = "")
		{
			this.ItemId = itemId;
			this.ItemUrl = itemUrl;
			this.EventType = eventType;
			this.RestoreStatus = status;
			this.RestoreStatusDetail = statusDetail;
			this.ChangeTime = changeTime;
		}
	}
}
