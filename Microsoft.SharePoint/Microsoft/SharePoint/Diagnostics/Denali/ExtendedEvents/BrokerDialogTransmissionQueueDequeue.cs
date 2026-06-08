using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200288D RID: 10381
	internal sealed class BrokerDialogTransmissionQueueDequeue : SqlDenaliExtendedEvent
	{
		// Token: 0x170077F9 RID: 30713
		// (get) Token: 0x06018A52 RID: 100946 RVA: 0x009293F5 File Offset: 0x009275F5
		// (set) Token: 0x06018A53 RID: 100947 RVA: 0x009293FD File Offset: 0x009275FD
		public ulong MessageSequenceNumber { get; set; }

		// Token: 0x170077FA RID: 30714
		// (get) Token: 0x06018A54 RID: 100948 RVA: 0x00929406 File Offset: 0x00927606
		// (set) Token: 0x06018A55 RID: 100949 RVA: 0x0092940E File Offset: 0x0092760E
		public bool IsInitiator { get; set; }

		// Token: 0x170077FB RID: 30715
		// (get) Token: 0x06018A56 RID: 100950 RVA: 0x00929417 File Offset: 0x00927617
		// (set) Token: 0x06018A57 RID: 100951 RVA: 0x0092941F File Offset: 0x0092761F
		public uint MessageSize { get; set; }

		// Token: 0x170077FC RID: 30716
		// (get) Token: 0x06018A58 RID: 100952 RVA: 0x00929428 File Offset: 0x00927628
		// (set) Token: 0x06018A59 RID: 100953 RVA: 0x00929430 File Offset: 0x00927630
		public ulong MessageReference { get; set; }

		// Token: 0x170077FD RID: 30717
		// (get) Token: 0x06018A5A RID: 100954 RVA: 0x00929439 File Offset: 0x00927639
		// (set) Token: 0x06018A5B RID: 100955 RVA: 0x00929441 File Offset: 0x00927641
		public string FromServiceName { get; set; }

		// Token: 0x170077FE RID: 30718
		// (get) Token: 0x06018A5C RID: 100956 RVA: 0x0092944A File Offset: 0x0092764A
		// (set) Token: 0x06018A5D RID: 100957 RVA: 0x00929452 File Offset: 0x00927652
		public string ToServiceName { get; set; }

		// Token: 0x170077FF RID: 30719
		// (get) Token: 0x06018A5E RID: 100958 RVA: 0x0092945B File Offset: 0x0092765B
		// (set) Token: 0x06018A5F RID: 100959 RVA: 0x00929463 File Offset: 0x00927663
		public string FromBrokerInstance { get; set; }

		// Token: 0x17007800 RID: 30720
		// (get) Token: 0x06018A60 RID: 100960 RVA: 0x0092946C File Offset: 0x0092766C
		// (set) Token: 0x06018A61 RID: 100961 RVA: 0x00929474 File Offset: 0x00927674
		public string ToBrokerInstance { get; set; }

		// Token: 0x17007801 RID: 30721
		// (get) Token: 0x06018A62 RID: 100962 RVA: 0x0092947D File Offset: 0x0092767D
		// (set) Token: 0x06018A63 RID: 100963 RVA: 0x00929485 File Offset: 0x00927685
		public string MessageType { get; set; }

		// Token: 0x17007802 RID: 30722
		// (get) Token: 0x06018A64 RID: 100964 RVA: 0x0092948E File Offset: 0x0092768E
		// (set) Token: 0x06018A65 RID: 100965 RVA: 0x00929496 File Offset: 0x00927696
		public Guid DialogId { get; set; }

		// Token: 0x17007803 RID: 30723
		// (get) Token: 0x06018A66 RID: 100966 RVA: 0x0092949F File Offset: 0x0092769F
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_dialog_transmission_queue_dequeue";
			}
		}

		// Token: 0x06018A67 RID: 100967 RVA: 0x009294A8 File Offset: 0x009276A8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.MessageSequenceNumber = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.IsInitiator = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.MessageSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.MessageReference = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.FromServiceName = value;
				return;
			case 5:
				this.ToServiceName = value;
				return;
			case 6:
				this.FromBrokerInstance = value;
				return;
			case 7:
				this.ToBrokerInstance = value;
				return;
			case 8:
				this.MessageType = value;
				return;
			case 9:
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
