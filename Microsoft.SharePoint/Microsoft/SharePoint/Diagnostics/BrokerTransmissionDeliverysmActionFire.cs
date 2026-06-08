using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B08 RID: 11016
	internal sealed class BrokerTransmissionDeliverysmActionFire : SqlExtendedEvent
	{
		// Token: 0x170085F2 RID: 34290
		// (get) Token: 0x0601A880 RID: 108672 RVA: 0x009497FE File Offset: 0x009479FE
		// (set) Token: 0x0601A881 RID: 108673 RVA: 0x00949806 File Offset: 0x00947A06
		public ulong AsbId { get; set; }

		// Token: 0x170085F3 RID: 34291
		// (get) Token: 0x0601A882 RID: 108674 RVA: 0x0094980F File Offset: 0x00947A0F
		// (set) Token: 0x0601A883 RID: 108675 RVA: 0x00949817 File Offset: 0x00947A17
		public uint DatabaseId { get; set; }

		// Token: 0x170085F4 RID: 34292
		// (get) Token: 0x0601A884 RID: 108676 RVA: 0x00949820 File Offset: 0x00947A20
		// (set) Token: 0x0601A885 RID: 108677 RVA: 0x00949828 File Offset: 0x00947A28
		public bool InitiatorFlag { get; set; }

		// Token: 0x170085F5 RID: 34293
		// (get) Token: 0x0601A886 RID: 108678 RVA: 0x00949831 File Offset: 0x00947A31
		// (set) Token: 0x0601A887 RID: 108679 RVA: 0x00949839 File Offset: 0x00947A39
		public ulong UniqueId { get; set; }

		// Token: 0x170085F6 RID: 34294
		// (get) Token: 0x0601A888 RID: 108680 RVA: 0x00949842 File Offset: 0x00947A42
		// (set) Token: 0x0601A889 RID: 108681 RVA: 0x0094984A File Offset: 0x00947A4A
		public SqlserverBrokerTransmissionDeliverysmEvent Event { get; set; }

		// Token: 0x170085F7 RID: 34295
		// (get) Token: 0x0601A88A RID: 108682 RVA: 0x00949853 File Offset: 0x00947A53
		// (set) Token: 0x0601A88B RID: 108683 RVA: 0x0094985B File Offset: 0x00947A5B
		public SqlserverBrokerTransmissionDeliverysmAction Action { get; set; }

		// Token: 0x170085F8 RID: 34296
		// (get) Token: 0x0601A88C RID: 108684 RVA: 0x00949864 File Offset: 0x00947A64
		// (set) Token: 0x0601A88D RID: 108685 RVA: 0x0094986C File Offset: 0x00947A6C
		public Guid DialogId { get; set; }

		// Token: 0x170085F9 RID: 34297
		// (get) Token: 0x0601A88E RID: 108686 RVA: 0x00949875 File Offset: 0x00947A75
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_deliverysm_action_fire";
			}
		}

		// Token: 0x0601A88F RID: 108687 RVA: 0x0094987C File Offset: 0x00947A7C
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
				this.Event = (SqlserverBrokerTransmissionDeliverysmEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.Action = (SqlserverBrokerTransmissionDeliverysmAction)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
