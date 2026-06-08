using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002913 RID: 10515
	internal sealed class FilestreamFileIoRequest : SqlDenaliExtendedEvent
	{
		// Token: 0x17007AF7 RID: 31479
		// (get) Token: 0x060190D4 RID: 102612 RVA: 0x00930231 File Offset: 0x0092E431
		// (set) Token: 0x060190D5 RID: 102613 RVA: 0x00930239 File Offset: 0x0092E439
		public string WorkitemDescription { get; set; }

		// Token: 0x17007AF8 RID: 31480
		// (get) Token: 0x060190D6 RID: 102614 RVA: 0x00930242 File Offset: 0x0092E442
		// (set) Token: 0x060190D7 RID: 102615 RVA: 0x0093024A File Offset: 0x0092E44A
		public byte[] TransactionId { get; set; }

		// Token: 0x17007AF9 RID: 31481
		// (get) Token: 0x060190D8 RID: 102616 RVA: 0x00930253 File Offset: 0x0092E453
		// (set) Token: 0x060190D9 RID: 102617 RVA: 0x0093025B File Offset: 0x0092E45B
		public string CorrelationIds { get; set; }

		// Token: 0x17007AFA RID: 31482
		// (get) Token: 0x060190DA RID: 102618 RVA: 0x00930264 File Offset: 0x0092E464
		// (set) Token: 0x060190DB RID: 102619 RVA: 0x0093026C File Offset: 0x0092E46C
		public string LogicalPath { get; set; }

		// Token: 0x17007AFB RID: 31483
		// (get) Token: 0x060190DC RID: 102620 RVA: 0x00930275 File Offset: 0x0092E475
		// (set) Token: 0x060190DD RID: 102621 RVA: 0x0093027D File Offset: 0x0092E47D
		public string PhysicalPath { get; set; }

		// Token: 0x17007AFC RID: 31484
		// (get) Token: 0x060190DE RID: 102622 RVA: 0x00930286 File Offset: 0x0092E486
		// (set) Token: 0x060190DF RID: 102623 RVA: 0x0093028E File Offset: 0x0092E48E
		public string OriginalPath { get; set; }

		// Token: 0x17007AFD RID: 31485
		// (get) Token: 0x060190E0 RID: 102624 RVA: 0x00930297 File Offset: 0x0092E497
		public override string EventName
		{
			get
			{
				return "sqlserver.filestream_file_io_request";
			}
		}

		// Token: 0x060190E1 RID: 102625 RVA: 0x009302A0 File Offset: 0x0092E4A0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.WorkitemDescription = value;
				return;
			case 1:
				this.TransactionId = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 2:
				this.CorrelationIds = value;
				return;
			case 3:
				this.LogicalPath = value;
				return;
			case 4:
				this.PhysicalPath = value;
				return;
			case 5:
				this.OriginalPath = value;
				return;
			default:
				return;
			}
		}
	}
}
