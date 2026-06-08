using System;
using System.Data.SqlClient;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000985 RID: 2437
	internal class SPPreviewSiteRequest
	{
		// Token: 0x17001C88 RID: 7304
		// (get) Token: 0x060064CB RID: 25803 RVA: 0x002F8164 File Offset: 0x002F6364
		// (set) Token: 0x060064CC RID: 25804 RVA: 0x002F816C File Offset: 0x002F636C
		public Guid SiteId { get; set; }

		// Token: 0x17001C89 RID: 7305
		// (get) Token: 0x060064CD RID: 25805 RVA: 0x002F8175 File Offset: 0x002F6375
		// (set) Token: 0x060064CE RID: 25806 RVA: 0x002F817D File Offset: 0x002F637D
		public DateTime RequestDate { get; set; }

		// Token: 0x17001C8A RID: 7306
		// (get) Token: 0x060064CF RID: 25807 RVA: 0x002F8186 File Offset: 0x002F6386
		// (set) Token: 0x060064D0 RID: 25808 RVA: 0x002F818E File Offset: 0x002F638E
		public DateTime LastProcessDate { get; set; }

		// Token: 0x17001C8B RID: 7307
		// (get) Token: 0x060064D1 RID: 25809 RVA: 0x002F8197 File Offset: 0x002F6397
		// (set) Token: 0x060064D2 RID: 25810 RVA: 0x002F819F File Offset: 0x002F639F
		public PreviewSiteRequestStatus Status { get; set; }

		// Token: 0x17001C8C RID: 7308
		// (get) Token: 0x060064D3 RID: 25811 RVA: 0x002F81A8 File Offset: 0x002F63A8
		// (set) Token: 0x060064D4 RID: 25812 RVA: 0x002F81B0 File Offset: 0x002F63B0
		public int RetryCount { get; set; }

		// Token: 0x17001C8D RID: 7309
		// (get) Token: 0x060064D5 RID: 25813 RVA: 0x002F81B9 File Offset: 0x002F63B9
		// (set) Token: 0x060064D6 RID: 25814 RVA: 0x002F81C1 File Offset: 0x002F63C1
		public bool RequestUpgrade { get; set; }

		// Token: 0x17001C8E RID: 7310
		// (get) Token: 0x060064D7 RID: 25815 RVA: 0x002F81CA File Offset: 0x002F63CA
		// (set) Token: 0x060064D8 RID: 25816 RVA: 0x002F81D2 File Offset: 0x002F63D2
		public Guid SiteSubscriptionId { get; set; }

		// Token: 0x17001C8F RID: 7311
		// (get) Token: 0x060064D9 RID: 25817 RVA: 0x002F81DB File Offset: 0x002F63DB
		// (set) Token: 0x060064DA RID: 25818 RVA: 0x002F81E3 File Offset: 0x002F63E3
		public Guid EvalSiteId { get; set; }

		// Token: 0x17001C90 RID: 7312
		// (get) Token: 0x060064DB RID: 25819 RVA: 0x002F81EC File Offset: 0x002F63EC
		// (set) Token: 0x060064DC RID: 25820 RVA: 0x002F81F4 File Offset: 0x002F63F4
		public Guid DestinationDatabaseId { get; set; }

		// Token: 0x17001C91 RID: 7313
		// (get) Token: 0x060064DD RID: 25821 RVA: 0x002F81FD File Offset: 0x002F63FD
		// (set) Token: 0x060064DE RID: 25822 RVA: 0x002F8205 File Offset: 0x002F6405
		public bool SendEmail { get; set; }

		// Token: 0x060064DF RID: 25823 RVA: 0x002F820E File Offset: 0x002F640E
		public SPPreviewSiteRequest()
		{
		}

		// Token: 0x060064E0 RID: 25824 RVA: 0x002F8218 File Offset: 0x002F6418
		public SPPreviewSiteRequest(SqlDataReader rdr)
		{
			this.SiteId = rdr.GetGuid(0);
			this.RequestDate = rdr.GetDateTime(1);
			this.LastProcessDate = rdr.GetDateTime(2);
			this.Status = (PreviewSiteRequestStatus)rdr.GetByte(3);
			this.RetryCount = rdr.GetInt32(4);
			this.RequestUpgrade = rdr.GetBoolean(5);
			this.SiteSubscriptionId = (rdr.IsDBNull(6) ? Guid.Empty : rdr.GetGuid(6));
			this.EvalSiteId = (rdr.IsDBNull(7) ? Guid.Empty : rdr.GetGuid(7));
			this.DestinationDatabaseId = (rdr.IsDBNull(8) ? Guid.Empty : rdr.GetGuid(8));
			this.SendEmail = rdr.GetBoolean(9);
		}

		// Token: 0x02000986 RID: 2438
		private enum Fields
		{
			// Token: 0x04003C13 RID: 15379
			SiteId,
			// Token: 0x04003C14 RID: 15380
			RequestDate,
			// Token: 0x04003C15 RID: 15381
			LastProcessDate,
			// Token: 0x04003C16 RID: 15382
			Status,
			// Token: 0x04003C17 RID: 15383
			RetryCount,
			// Token: 0x04003C18 RID: 15384
			RequestUpgrade,
			// Token: 0x04003C19 RID: 15385
			SiteSubscriptionId,
			// Token: 0x04003C1A RID: 15386
			EvalSiteId,
			// Token: 0x04003C1B RID: 15387
			DestinationDbId,
			// Token: 0x04003C1C RID: 15388
			SendEmail
		}
	}
}
