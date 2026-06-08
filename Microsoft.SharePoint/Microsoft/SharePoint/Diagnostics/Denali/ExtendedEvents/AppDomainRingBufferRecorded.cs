using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002872 RID: 10354
	internal sealed class AppDomainRingBufferRecorded : SqlDenaliExtendedEvent
	{
		// Token: 0x17007764 RID: 30564
		// (get) Token: 0x0601890D RID: 100621 RVA: 0x00927EC6 File Offset: 0x009260C6
		// (set) Token: 0x0601890E RID: 100622 RVA: 0x00927ECE File Offset: 0x009260CE
		public uint Id { get; set; }

		// Token: 0x17007765 RID: 30565
		// (get) Token: 0x0601890F RID: 100623 RVA: 0x00927ED7 File Offset: 0x009260D7
		// (set) Token: 0x06018910 RID: 100624 RVA: 0x00927EDF File Offset: 0x009260DF
		public ulong Timestamp { get; set; }

		// Token: 0x17007766 RID: 30566
		// (get) Token: 0x06018911 RID: 100625 RVA: 0x00927EE8 File Offset: 0x009260E8
		// (set) Token: 0x06018912 RID: 100626 RVA: 0x00927EF0 File Offset: 0x009260F0
		public string AppDomainAddress { get; set; }

		// Token: 0x17007767 RID: 30567
		// (get) Token: 0x06018913 RID: 100627 RVA: 0x00927EF9 File Offset: 0x009260F9
		// (set) Token: 0x06018914 RID: 100628 RVA: 0x00927F01 File Offset: 0x00926101
		public uint DatabaseId { get; set; }

		// Token: 0x17007768 RID: 30568
		// (get) Token: 0x06018915 RID: 100629 RVA: 0x00927F0A File Offset: 0x0092610A
		// (set) Token: 0x06018916 RID: 100630 RVA: 0x00927F12 File Offset: 0x00926112
		public uint OwnerId { get; set; }

		// Token: 0x17007769 RID: 30569
		// (get) Token: 0x06018917 RID: 100631 RVA: 0x00927F1B File Offset: 0x0092611B
		// (set) Token: 0x06018918 RID: 100632 RVA: 0x00927F23 File Offset: 0x00926123
		public int Generation { get; set; }

		// Token: 0x1700776A RID: 30570
		// (get) Token: 0x06018919 RID: 100633 RVA: 0x00927F2C File Offset: 0x0092612C
		// (set) Token: 0x0601891A RID: 100634 RVA: 0x00927F34 File Offset: 0x00926134
		public uint References { get; set; }

		// Token: 0x1700776B RID: 30571
		// (get) Token: 0x0601891B RID: 100635 RVA: 0x00927F3D File Offset: 0x0092613D
		// (set) Token: 0x0601891C RID: 100636 RVA: 0x00927F45 File Offset: 0x00926145
		public uint WeakReferences { get; set; }

		// Token: 0x1700776C RID: 30572
		// (get) Token: 0x0601891D RID: 100637 RVA: 0x00927F4E File Offset: 0x0092614E
		// (set) Token: 0x0601891E RID: 100638 RVA: 0x00927F56 File Offset: 0x00926156
		public string TaskAddress { get; set; }

		// Token: 0x1700776D RID: 30573
		// (get) Token: 0x0601891F RID: 100639 RVA: 0x00927F5F File Offset: 0x0092615F
		// (set) Token: 0x06018920 RID: 100640 RVA: 0x00927F67 File Offset: 0x00926167
		public string Action { get; set; }

		// Token: 0x1700776E RID: 30574
		// (get) Token: 0x06018921 RID: 100641 RVA: 0x00927F70 File Offset: 0x00926170
		// (set) Token: 0x06018922 RID: 100642 RVA: 0x00927F78 File Offset: 0x00926178
		public string Type { get; set; }

		// Token: 0x1700776F RID: 30575
		// (get) Token: 0x06018923 RID: 100643 RVA: 0x00927F81 File Offset: 0x00926181
		// (set) Token: 0x06018924 RID: 100644 RVA: 0x00927F89 File Offset: 0x00926189
		public string State { get; set; }

		// Token: 0x17007770 RID: 30576
		// (get) Token: 0x06018925 RID: 100645 RVA: 0x00927F92 File Offset: 0x00926192
		// (set) Token: 0x06018926 RID: 100646 RVA: 0x00927F9A File Offset: 0x0092619A
		public long[] CallStack { get; set; }

		// Token: 0x17007771 RID: 30577
		// (get) Token: 0x06018927 RID: 100647 RVA: 0x00927FA3 File Offset: 0x009261A3
		public override string EventName
		{
			get
			{
				return "sqlserver.app_domain_ring_buffer_recorded";
			}
		}

		// Token: 0x06018928 RID: 100648 RVA: 0x00927FAC File Offset: 0x009261AC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Id = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Timestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.AppDomainAddress = value;
				return;
			case 3:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.OwnerId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.Generation = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.References = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.WeakReferences = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.TaskAddress = value;
				return;
			case 9:
				this.Action = value;
				return;
			case 10:
				this.Type = value;
				return;
			case 11:
				this.State = value;
				return;
			case 12:
				this.CallStack = SqlExtendedEvent.ConvertStringInt64Array(value);
				return;
			default:
				return;
			}
		}
	}
}
