using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002912 RID: 10514
	internal sealed class FilestreamFileIoFailure : SqlDenaliExtendedEvent
	{
		// Token: 0x17007AEC RID: 31468
		// (get) Token: 0x060190BD RID: 102589 RVA: 0x009300D6 File Offset: 0x0092E2D6
		// (set) Token: 0x060190BE RID: 102590 RVA: 0x009300DE File Offset: 0x0092E2DE
		public int Hresult { get; set; }

		// Token: 0x17007AED RID: 31469
		// (get) Token: 0x060190BF RID: 102591 RVA: 0x009300E7 File Offset: 0x0092E2E7
		// (set) Token: 0x060190C0 RID: 102592 RVA: 0x009300EF File Offset: 0x0092E2EF
		public Guid Location { get; set; }

		// Token: 0x17007AEE RID: 31470
		// (get) Token: 0x060190C1 RID: 102593 RVA: 0x009300F8 File Offset: 0x0092E2F8
		// (set) Token: 0x060190C2 RID: 102594 RVA: 0x00930100 File Offset: 0x0092E300
		public string Description { get; set; }

		// Token: 0x17007AEF RID: 31471
		// (get) Token: 0x060190C3 RID: 102595 RVA: 0x00930109 File Offset: 0x0092E309
		// (set) Token: 0x060190C4 RID: 102596 RVA: 0x00930111 File Offset: 0x0092E311
		public string Message { get; set; }

		// Token: 0x17007AF0 RID: 31472
		// (get) Token: 0x060190C5 RID: 102597 RVA: 0x0093011A File Offset: 0x0092E31A
		// (set) Token: 0x060190C6 RID: 102598 RVA: 0x00930122 File Offset: 0x0092E322
		public string WorkitemDescription { get; set; }

		// Token: 0x17007AF1 RID: 31473
		// (get) Token: 0x060190C7 RID: 102599 RVA: 0x0093012B File Offset: 0x0092E32B
		// (set) Token: 0x060190C8 RID: 102600 RVA: 0x00930133 File Offset: 0x0092E333
		public byte[] TransactionId { get; set; }

		// Token: 0x17007AF2 RID: 31474
		// (get) Token: 0x060190C9 RID: 102601 RVA: 0x0093013C File Offset: 0x0092E33C
		// (set) Token: 0x060190CA RID: 102602 RVA: 0x00930144 File Offset: 0x0092E344
		public string CorrelationIds { get; set; }

		// Token: 0x17007AF3 RID: 31475
		// (get) Token: 0x060190CB RID: 102603 RVA: 0x0093014D File Offset: 0x0092E34D
		// (set) Token: 0x060190CC RID: 102604 RVA: 0x00930155 File Offset: 0x0092E355
		public string LogicalPath { get; set; }

		// Token: 0x17007AF4 RID: 31476
		// (get) Token: 0x060190CD RID: 102605 RVA: 0x0093015E File Offset: 0x0092E35E
		// (set) Token: 0x060190CE RID: 102606 RVA: 0x00930166 File Offset: 0x0092E366
		public string PhysicalPath { get; set; }

		// Token: 0x17007AF5 RID: 31477
		// (get) Token: 0x060190CF RID: 102607 RVA: 0x0093016F File Offset: 0x0092E36F
		// (set) Token: 0x060190D0 RID: 102608 RVA: 0x00930177 File Offset: 0x0092E377
		public string OriginalPath { get; set; }

		// Token: 0x17007AF6 RID: 31478
		// (get) Token: 0x060190D1 RID: 102609 RVA: 0x00930180 File Offset: 0x0092E380
		public override string EventName
		{
			get
			{
				return "sqlserver.filestream_file_io_failure";
			}
		}

		// Token: 0x060190D2 RID: 102610 RVA: 0x00930188 File Offset: 0x0092E388
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Hresult = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Location = Guid.Parse(value);
				return;
			case 2:
				this.Description = value;
				return;
			case 3:
				this.Message = value;
				return;
			case 4:
				this.WorkitemDescription = value;
				return;
			case 5:
				this.TransactionId = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 6:
				this.CorrelationIds = value;
				return;
			case 7:
				this.LogicalPath = value;
				return;
			case 8:
				this.PhysicalPath = value;
				return;
			case 9:
				this.OriginalPath = value;
				return;
			default:
				return;
			}
		}
	}
}
