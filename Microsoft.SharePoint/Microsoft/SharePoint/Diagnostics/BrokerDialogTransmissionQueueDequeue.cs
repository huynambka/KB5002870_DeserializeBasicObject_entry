using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B00 RID: 11008
	internal sealed class BrokerDialogTransmissionQueueDequeue : SqlExtendedEvent
	{
		// Token: 0x170085B4 RID: 34228
		// (get) Token: 0x0601A7FC RID: 108540 RVA: 0x00948F2D File Offset: 0x0094712D
		// (set) Token: 0x0601A7FD RID: 108541 RVA: 0x00948F35 File Offset: 0x00947135
		public int DatabaseId { get; set; }

		// Token: 0x170085B5 RID: 34229
		// (get) Token: 0x0601A7FE RID: 108542 RVA: 0x00948F3E File Offset: 0x0094713E
		// (set) Token: 0x0601A7FF RID: 108543 RVA: 0x00948F46 File Offset: 0x00947146
		public ulong MessageSequenceNumber { get; set; }

		// Token: 0x170085B6 RID: 34230
		// (get) Token: 0x0601A800 RID: 108544 RVA: 0x00948F4F File Offset: 0x0094714F
		// (set) Token: 0x0601A801 RID: 108545 RVA: 0x00948F57 File Offset: 0x00947157
		public bool IsInitiator { get; set; }

		// Token: 0x170085B7 RID: 34231
		// (get) Token: 0x0601A802 RID: 108546 RVA: 0x00948F60 File Offset: 0x00947160
		// (set) Token: 0x0601A803 RID: 108547 RVA: 0x00948F68 File Offset: 0x00947168
		public string FromServiceName { get; set; }

		// Token: 0x170085B8 RID: 34232
		// (get) Token: 0x0601A804 RID: 108548 RVA: 0x00948F71 File Offset: 0x00947171
		// (set) Token: 0x0601A805 RID: 108549 RVA: 0x00948F79 File Offset: 0x00947179
		public string ToServiceName { get; set; }

		// Token: 0x170085B9 RID: 34233
		// (get) Token: 0x0601A806 RID: 108550 RVA: 0x00948F82 File Offset: 0x00947182
		// (set) Token: 0x0601A807 RID: 108551 RVA: 0x00948F8A File Offset: 0x0094718A
		public string FromBrokerInstance { get; set; }

		// Token: 0x170085BA RID: 34234
		// (get) Token: 0x0601A808 RID: 108552 RVA: 0x00948F93 File Offset: 0x00947193
		// (set) Token: 0x0601A809 RID: 108553 RVA: 0x00948F9B File Offset: 0x0094719B
		public string ToBrokerInstance { get; set; }

		// Token: 0x170085BB RID: 34235
		// (get) Token: 0x0601A80A RID: 108554 RVA: 0x00948FA4 File Offset: 0x009471A4
		// (set) Token: 0x0601A80B RID: 108555 RVA: 0x00948FAC File Offset: 0x009471AC
		public string MessageType { get; set; }

		// Token: 0x170085BC RID: 34236
		// (get) Token: 0x0601A80C RID: 108556 RVA: 0x00948FB5 File Offset: 0x009471B5
		// (set) Token: 0x0601A80D RID: 108557 RVA: 0x00948FBD File Offset: 0x009471BD
		public Guid DialogId { get; set; }

		// Token: 0x170085BD RID: 34237
		// (get) Token: 0x0601A80E RID: 108558 RVA: 0x00948FC6 File Offset: 0x009471C6
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_dialog_transmission_queue_dequeue";
			}
		}

		// Token: 0x0601A80F RID: 108559 RVA: 0x00948FD0 File Offset: 0x009471D0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.MessageSequenceNumber = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.FromServiceName = value;
				return;
			case 4:
				this.ToServiceName = value;
				return;
			case 5:
				this.FromBrokerInstance = value;
				return;
			case 6:
				this.ToBrokerInstance = value;
				return;
			case 7:
				this.MessageType = value;
				return;
			case 8:
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
