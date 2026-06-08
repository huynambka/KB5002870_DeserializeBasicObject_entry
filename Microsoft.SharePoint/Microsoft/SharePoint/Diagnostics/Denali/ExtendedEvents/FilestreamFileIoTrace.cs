using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002915 RID: 10517
	internal sealed class FilestreamFileIoTrace : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B07 RID: 31495
		// (get) Token: 0x060190F6 RID: 102646 RVA: 0x00930432 File Offset: 0x0092E632
		// (set) Token: 0x060190F7 RID: 102647 RVA: 0x0093043A File Offset: 0x0092E63A
		public byte Verbosity { get; set; }

		// Token: 0x17007B08 RID: 31496
		// (get) Token: 0x060190F8 RID: 102648 RVA: 0x00930443 File Offset: 0x0092E643
		// (set) Token: 0x060190F9 RID: 102649 RVA: 0x0093044B File Offset: 0x0092E64B
		public uint Component { get; set; }

		// Token: 0x17007B09 RID: 31497
		// (get) Token: 0x060190FA RID: 102650 RVA: 0x00930454 File Offset: 0x0092E654
		// (set) Token: 0x060190FB RID: 102651 RVA: 0x0093045C File Offset: 0x0092E65C
		public Guid Location { get; set; }

		// Token: 0x17007B0A RID: 31498
		// (get) Token: 0x060190FC RID: 102652 RVA: 0x00930465 File Offset: 0x0092E665
		// (set) Token: 0x060190FD RID: 102653 RVA: 0x0093046D File Offset: 0x0092E66D
		public string Message { get; set; }

		// Token: 0x17007B0B RID: 31499
		// (get) Token: 0x060190FE RID: 102654 RVA: 0x00930476 File Offset: 0x0092E676
		// (set) Token: 0x060190FF RID: 102655 RVA: 0x0093047E File Offset: 0x0092E67E
		public string WorkitemDescription { get; set; }

		// Token: 0x17007B0C RID: 31500
		// (get) Token: 0x06019100 RID: 102656 RVA: 0x00930487 File Offset: 0x0092E687
		// (set) Token: 0x06019101 RID: 102657 RVA: 0x0093048F File Offset: 0x0092E68F
		public byte[] TransactionId { get; set; }

		// Token: 0x17007B0D RID: 31501
		// (get) Token: 0x06019102 RID: 102658 RVA: 0x00930498 File Offset: 0x0092E698
		// (set) Token: 0x06019103 RID: 102659 RVA: 0x009304A0 File Offset: 0x0092E6A0
		public string CorrelationIds { get; set; }

		// Token: 0x17007B0E RID: 31502
		// (get) Token: 0x06019104 RID: 102660 RVA: 0x009304A9 File Offset: 0x0092E6A9
		// (set) Token: 0x06019105 RID: 102661 RVA: 0x009304B1 File Offset: 0x0092E6B1
		public string LogicalPath { get; set; }

		// Token: 0x17007B0F RID: 31503
		// (get) Token: 0x06019106 RID: 102662 RVA: 0x009304BA File Offset: 0x0092E6BA
		// (set) Token: 0x06019107 RID: 102663 RVA: 0x009304C2 File Offset: 0x0092E6C2
		public string PhysicalPath { get; set; }

		// Token: 0x17007B10 RID: 31504
		// (get) Token: 0x06019108 RID: 102664 RVA: 0x009304CB File Offset: 0x0092E6CB
		// (set) Token: 0x06019109 RID: 102665 RVA: 0x009304D3 File Offset: 0x0092E6D3
		public string OriginalPath { get; set; }

		// Token: 0x17007B11 RID: 31505
		// (get) Token: 0x0601910A RID: 102666 RVA: 0x009304DC File Offset: 0x0092E6DC
		public override string EventName
		{
			get
			{
				return "sqlserver.filestream_file_io_trace";
			}
		}

		// Token: 0x0601910B RID: 102667 RVA: 0x009304E4 File Offset: 0x0092E6E4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Verbosity = Convert.ToByte(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Component = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Location = Guid.Parse(value);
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
