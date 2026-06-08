using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002914 RID: 10516
	internal sealed class FilestreamFileIoResponse : SqlDenaliExtendedEvent
	{
		// Token: 0x17007AFE RID: 31486
		// (get) Token: 0x060190E3 RID: 102627 RVA: 0x0093030A File Offset: 0x0092E50A
		// (set) Token: 0x060190E4 RID: 102628 RVA: 0x00930312 File Offset: 0x0092E512
		public uint Status { get; set; }

		// Token: 0x17007AFF RID: 31487
		// (get) Token: 0x060190E5 RID: 102629 RVA: 0x0093031B File Offset: 0x0092E51B
		// (set) Token: 0x060190E6 RID: 102630 RVA: 0x00930323 File Offset: 0x0092E523
		public bool Satisfied { get; set; }

		// Token: 0x17007B00 RID: 31488
		// (get) Token: 0x060190E7 RID: 102631 RVA: 0x0093032C File Offset: 0x0092E52C
		// (set) Token: 0x060190E8 RID: 102632 RVA: 0x00930334 File Offset: 0x0092E534
		public string WorkitemDescription { get; set; }

		// Token: 0x17007B01 RID: 31489
		// (get) Token: 0x060190E9 RID: 102633 RVA: 0x0093033D File Offset: 0x0092E53D
		// (set) Token: 0x060190EA RID: 102634 RVA: 0x00930345 File Offset: 0x0092E545
		public byte[] TransactionId { get; set; }

		// Token: 0x17007B02 RID: 31490
		// (get) Token: 0x060190EB RID: 102635 RVA: 0x0093034E File Offset: 0x0092E54E
		// (set) Token: 0x060190EC RID: 102636 RVA: 0x00930356 File Offset: 0x0092E556
		public string CorrelationIds { get; set; }

		// Token: 0x17007B03 RID: 31491
		// (get) Token: 0x060190ED RID: 102637 RVA: 0x0093035F File Offset: 0x0092E55F
		// (set) Token: 0x060190EE RID: 102638 RVA: 0x00930367 File Offset: 0x0092E567
		public string LogicalPath { get; set; }

		// Token: 0x17007B04 RID: 31492
		// (get) Token: 0x060190EF RID: 102639 RVA: 0x00930370 File Offset: 0x0092E570
		// (set) Token: 0x060190F0 RID: 102640 RVA: 0x00930378 File Offset: 0x0092E578
		public string PhysicalPath { get; set; }

		// Token: 0x17007B05 RID: 31493
		// (get) Token: 0x060190F1 RID: 102641 RVA: 0x00930381 File Offset: 0x0092E581
		// (set) Token: 0x060190F2 RID: 102642 RVA: 0x00930389 File Offset: 0x0092E589
		public string OriginalPath { get; set; }

		// Token: 0x17007B06 RID: 31494
		// (get) Token: 0x060190F3 RID: 102643 RVA: 0x00930392 File Offset: 0x0092E592
		public override string EventName
		{
			get
			{
				return "sqlserver.filestream_file_io_response";
			}
		}

		// Token: 0x060190F4 RID: 102644 RVA: 0x0093039C File Offset: 0x0092E59C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Status = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Satisfied = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.WorkitemDescription = value;
				return;
			case 3:
				this.TransactionId = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 4:
				this.CorrelationIds = value;
				return;
			case 5:
				this.LogicalPath = value;
				return;
			case 6:
				this.PhysicalPath = value;
				return;
			case 7:
				this.OriginalPath = value;
				return;
			default:
				return;
			}
		}
	}
}
