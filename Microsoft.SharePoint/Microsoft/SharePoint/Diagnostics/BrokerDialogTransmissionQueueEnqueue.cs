using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B01 RID: 11009
	internal sealed class BrokerDialogTransmissionQueueEnqueue : SqlExtendedEvent
	{
		// Token: 0x170085BE RID: 34238
		// (get) Token: 0x0601A811 RID: 108561 RVA: 0x0094907C File Offset: 0x0094727C
		// (set) Token: 0x0601A812 RID: 108562 RVA: 0x00949084 File Offset: 0x00947284
		public int DatabaseId { get; set; }

		// Token: 0x170085BF RID: 34239
		// (get) Token: 0x0601A813 RID: 108563 RVA: 0x0094908D File Offset: 0x0094728D
		// (set) Token: 0x0601A814 RID: 108564 RVA: 0x00949095 File Offset: 0x00947295
		public ulong MessageSequenceNumber { get; set; }

		// Token: 0x170085C0 RID: 34240
		// (get) Token: 0x0601A815 RID: 108565 RVA: 0x0094909E File Offset: 0x0094729E
		// (set) Token: 0x0601A816 RID: 108566 RVA: 0x009490A6 File Offset: 0x009472A6
		public bool IsInitiator { get; set; }

		// Token: 0x170085C1 RID: 34241
		// (get) Token: 0x0601A817 RID: 108567 RVA: 0x009490AF File Offset: 0x009472AF
		// (set) Token: 0x0601A818 RID: 108568 RVA: 0x009490B7 File Offset: 0x009472B7
		public string FromServiceName { get; set; }

		// Token: 0x170085C2 RID: 34242
		// (get) Token: 0x0601A819 RID: 108569 RVA: 0x009490C0 File Offset: 0x009472C0
		// (set) Token: 0x0601A81A RID: 108570 RVA: 0x009490C8 File Offset: 0x009472C8
		public string ToServiceName { get; set; }

		// Token: 0x170085C3 RID: 34243
		// (get) Token: 0x0601A81B RID: 108571 RVA: 0x009490D1 File Offset: 0x009472D1
		// (set) Token: 0x0601A81C RID: 108572 RVA: 0x009490D9 File Offset: 0x009472D9
		public string FromBrokerInstance { get; set; }

		// Token: 0x170085C4 RID: 34244
		// (get) Token: 0x0601A81D RID: 108573 RVA: 0x009490E2 File Offset: 0x009472E2
		// (set) Token: 0x0601A81E RID: 108574 RVA: 0x009490EA File Offset: 0x009472EA
		public string ToBrokerInstance { get; set; }

		// Token: 0x170085C5 RID: 34245
		// (get) Token: 0x0601A81F RID: 108575 RVA: 0x009490F3 File Offset: 0x009472F3
		// (set) Token: 0x0601A820 RID: 108576 RVA: 0x009490FB File Offset: 0x009472FB
		public string MessageType { get; set; }

		// Token: 0x170085C6 RID: 34246
		// (get) Token: 0x0601A821 RID: 108577 RVA: 0x00949104 File Offset: 0x00947304
		// (set) Token: 0x0601A822 RID: 108578 RVA: 0x0094910C File Offset: 0x0094730C
		public Guid DialogId { get; set; }

		// Token: 0x170085C7 RID: 34247
		// (get) Token: 0x0601A823 RID: 108579 RVA: 0x00949115 File Offset: 0x00947315
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_dialog_transmission_queue_enqueue";
			}
		}

		// Token: 0x0601A824 RID: 108580 RVA: 0x0094911C File Offset: 0x0094731C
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
