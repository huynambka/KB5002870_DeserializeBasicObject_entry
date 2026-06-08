using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002919 RID: 10521
	internal sealed class FullTextCrawlStopped : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B1E RID: 31518
		// (get) Token: 0x06019128 RID: 102696 RVA: 0x0093074B File Offset: 0x0092E94B
		// (set) Token: 0x06019129 RID: 102697 RVA: 0x00930753 File Offset: 0x0092E953
		public int ObjectId { get; set; }

		// Token: 0x17007B1F RID: 31519
		// (get) Token: 0x0601912A RID: 102698 RVA: 0x0093075C File Offset: 0x0092E95C
		// (set) Token: 0x0601912B RID: 102699 RVA: 0x00930764 File Offset: 0x0092E964
		public uint DatabaseId { get; set; }

		// Token: 0x17007B20 RID: 31520
		// (get) Token: 0x0601912C RID: 102700 RVA: 0x0093076D File Offset: 0x0092E96D
		// (set) Token: 0x0601912D RID: 102701 RVA: 0x00930775 File Offset: 0x0092E975
		public string DatabaseName { get; set; }

		// Token: 0x17007B21 RID: 31521
		// (get) Token: 0x0601912E RID: 102702 RVA: 0x0093077E File Offset: 0x0092E97E
		public override string EventName
		{
			get
			{
				return "sqlserver.full_text_crawl_stopped";
			}
		}

		// Token: 0x0601912F RID: 102703 RVA: 0x00930788 File Offset: 0x0092E988
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
