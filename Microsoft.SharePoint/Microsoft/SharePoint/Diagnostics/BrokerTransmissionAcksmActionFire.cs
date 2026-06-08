using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B05 RID: 11013
	internal sealed class BrokerTransmissionAcksmActionFire : SqlExtendedEvent
	{
		// Token: 0x170085DA RID: 34266
		// (get) Token: 0x0601A84D RID: 108621 RVA: 0x0094946D File Offset: 0x0094766D
		// (set) Token: 0x0601A84E RID: 108622 RVA: 0x00949475 File Offset: 0x00947675
		public ulong AsbId { get; set; }

		// Token: 0x170085DB RID: 34267
		// (get) Token: 0x0601A84F RID: 108623 RVA: 0x0094947E File Offset: 0x0094767E
		// (set) Token: 0x0601A850 RID: 108624 RVA: 0x00949486 File Offset: 0x00947686
		public uint DatabaseId { get; set; }

		// Token: 0x170085DC RID: 34268
		// (get) Token: 0x0601A851 RID: 108625 RVA: 0x0094948F File Offset: 0x0094768F
		// (set) Token: 0x0601A852 RID: 108626 RVA: 0x00949497 File Offset: 0x00947697
		public bool InitiatorFlag { get; set; }

		// Token: 0x170085DD RID: 34269
		// (get) Token: 0x0601A853 RID: 108627 RVA: 0x009494A0 File Offset: 0x009476A0
		// (set) Token: 0x0601A854 RID: 108628 RVA: 0x009494A8 File Offset: 0x009476A8
		public ulong UniqueId { get; set; }

		// Token: 0x170085DE RID: 34270
		// (get) Token: 0x0601A855 RID: 108629 RVA: 0x009494B1 File Offset: 0x009476B1
		// (set) Token: 0x0601A856 RID: 108630 RVA: 0x009494B9 File Offset: 0x009476B9
		public SqlserverBrokerTransmissionAcksmEvent Event { get; set; }

		// Token: 0x170085DF RID: 34271
		// (get) Token: 0x0601A857 RID: 108631 RVA: 0x009494C2 File Offset: 0x009476C2
		// (set) Token: 0x0601A858 RID: 108632 RVA: 0x009494CA File Offset: 0x009476CA
		public SqlserverBrokerTransmissionAcksmAction Action { get; set; }

		// Token: 0x170085E0 RID: 34272
		// (get) Token: 0x0601A859 RID: 108633 RVA: 0x009494D3 File Offset: 0x009476D3
		// (set) Token: 0x0601A85A RID: 108634 RVA: 0x009494DB File Offset: 0x009476DB
		public Guid DialogId { get; set; }

		// Token: 0x170085E1 RID: 34273
		// (get) Token: 0x0601A85B RID: 108635 RVA: 0x009494E4 File Offset: 0x009476E4
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_acksm_action_fire";
			}
		}

		// Token: 0x0601A85C RID: 108636 RVA: 0x009494EC File Offset: 0x009476EC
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
				this.Event = (SqlserverBrokerTransmissionAcksmEvent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.Action = (SqlserverBrokerTransmissionAcksmAction)Convert.ToInt32(value, CultureInfo.InvariantCulture);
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
