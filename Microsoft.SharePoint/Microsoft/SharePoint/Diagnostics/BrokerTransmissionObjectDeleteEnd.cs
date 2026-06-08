using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B10 RID: 11024
	internal sealed class BrokerTransmissionObjectDeleteEnd : SqlExtendedEvent
	{
		// Token: 0x17008620 RID: 34336
		// (get) Token: 0x0601A8E4 RID: 108772 RVA: 0x00949EBE File Offset: 0x009480BE
		// (set) Token: 0x0601A8E5 RID: 108773 RVA: 0x00949EC6 File Offset: 0x009480C6
		public ulong AsbId { get; set; }

		// Token: 0x17008621 RID: 34337
		// (get) Token: 0x0601A8E6 RID: 108774 RVA: 0x00949ECF File Offset: 0x009480CF
		// (set) Token: 0x0601A8E7 RID: 108775 RVA: 0x00949ED7 File Offset: 0x009480D7
		public uint DatabaseId { get; set; }

		// Token: 0x17008622 RID: 34338
		// (get) Token: 0x0601A8E8 RID: 108776 RVA: 0x00949EE0 File Offset: 0x009480E0
		// (set) Token: 0x0601A8E9 RID: 108777 RVA: 0x00949EE8 File Offset: 0x009480E8
		public bool InitiatorFlag { get; set; }

		// Token: 0x17008623 RID: 34339
		// (get) Token: 0x0601A8EA RID: 108778 RVA: 0x00949EF1 File Offset: 0x009480F1
		// (set) Token: 0x0601A8EB RID: 108779 RVA: 0x00949EF9 File Offset: 0x009480F9
		public ulong UniqueId { get; set; }

		// Token: 0x17008624 RID: 34340
		// (get) Token: 0x0601A8EC RID: 108780 RVA: 0x00949F02 File Offset: 0x00948102
		// (set) Token: 0x0601A8ED RID: 108781 RVA: 0x00949F0A File Offset: 0x0094810A
		public bool RemovedFromWorktable { get; set; }

		// Token: 0x17008625 RID: 34341
		// (get) Token: 0x0601A8EE RID: 108782 RVA: 0x00949F13 File Offset: 0x00948113
		// (set) Token: 0x0601A8EF RID: 108783 RVA: 0x00949F1B File Offset: 0x0094811B
		public Guid DialogId { get; set; }

		// Token: 0x17008626 RID: 34342
		// (get) Token: 0x0601A8F0 RID: 108784 RVA: 0x00949F24 File Offset: 0x00948124
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_object_delete_end";
			}
		}

		// Token: 0x0601A8F1 RID: 108785 RVA: 0x00949F2C File Offset: 0x0094812C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.AsbId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.InitiatorFlag = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.UniqueId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.RemovedFromWorktable = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
