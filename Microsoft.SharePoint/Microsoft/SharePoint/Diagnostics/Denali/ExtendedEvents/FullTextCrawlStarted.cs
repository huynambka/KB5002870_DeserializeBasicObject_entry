using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002918 RID: 10520
	internal sealed class FullTextCrawlStarted : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B19 RID: 31513
		// (get) Token: 0x0601911D RID: 102685 RVA: 0x00930693 File Offset: 0x0092E893
		// (set) Token: 0x0601911E RID: 102686 RVA: 0x0093069B File Offset: 0x0092E89B
		public SqlserverFullTextCrawlOperation CrawlOperation { get; set; }

		// Token: 0x17007B1A RID: 31514
		// (get) Token: 0x0601911F RID: 102687 RVA: 0x009306A4 File Offset: 0x0092E8A4
		// (set) Token: 0x06019120 RID: 102688 RVA: 0x009306AC File Offset: 0x0092E8AC
		public int ObjectId { get; set; }

		// Token: 0x17007B1B RID: 31515
		// (get) Token: 0x06019121 RID: 102689 RVA: 0x009306B5 File Offset: 0x0092E8B5
		// (set) Token: 0x06019122 RID: 102690 RVA: 0x009306BD File Offset: 0x0092E8BD
		public uint DatabaseId { get; set; }

		// Token: 0x17007B1C RID: 31516
		// (get) Token: 0x06019123 RID: 102691 RVA: 0x009306C6 File Offset: 0x0092E8C6
		// (set) Token: 0x06019124 RID: 102692 RVA: 0x009306CE File Offset: 0x0092E8CE
		public string DatabaseName { get; set; }

		// Token: 0x17007B1D RID: 31517
		// (get) Token: 0x06019125 RID: 102693 RVA: 0x009306D7 File Offset: 0x0092E8D7
		public override string EventName
		{
			get
			{
				return "sqlserver.full_text_crawl_started";
			}
		}

		// Token: 0x06019126 RID: 102694 RVA: 0x009306E0 File Offset: 0x0092E8E0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CrawlOperation = (SqlserverFullTextCrawlOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
