using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029A0 RID: 10656
	internal sealed class LogConsumerAct : SqlDenaliExtendedEvent
	{
		// Token: 0x17007EFD RID: 32509
		// (get) Token: 0x0601996D RID: 104813 RVA: 0x0093968B File Offset: 0x0093788B
		// (set) Token: 0x0601996E RID: 104814 RVA: 0x00939693 File Offset: 0x00937893
		public uint DatabaseId { get; set; }

		// Token: 0x17007EFE RID: 32510
		// (get) Token: 0x0601996F RID: 104815 RVA: 0x0093969C File Offset: 0x0093789C
		// (set) Token: 0x06019970 RID: 104816 RVA: 0x009396A4 File Offset: 0x009378A4
		public ulong ConsumerId { get; set; }

		// Token: 0x17007EFF RID: 32511
		// (get) Token: 0x06019971 RID: 104817 RVA: 0x009396AD File Offset: 0x009378AD
		// (set) Token: 0x06019972 RID: 104818 RVA: 0x009396B5 File Offset: 0x009378B5
		public SqlserverLogConsumptionHistory ActivityId { get; set; }

		// Token: 0x17007F00 RID: 32512
		// (get) Token: 0x06019973 RID: 104819 RVA: 0x009396BE File Offset: 0x009378BE
		public override string EventName
		{
			get
			{
				return "sqlserver.log_consumer_act";
			}
		}

		// Token: 0x06019974 RID: 104820 RVA: 0x009396C8 File Offset: 0x009378C8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ConsumerId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ActivityId = (SqlserverLogConsumptionHistory)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
