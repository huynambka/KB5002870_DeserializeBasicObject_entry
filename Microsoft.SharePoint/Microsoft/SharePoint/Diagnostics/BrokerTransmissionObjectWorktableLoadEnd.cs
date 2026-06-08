using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B13 RID: 11027
	internal sealed class BrokerTransmissionObjectWorktableLoadEnd : SqlExtendedEvent
	{
		// Token: 0x17008637 RID: 34359
		// (get) Token: 0x0601A915 RID: 108821 RVA: 0x0094A22A File Offset: 0x0094842A
		// (set) Token: 0x0601A916 RID: 108822 RVA: 0x0094A232 File Offset: 0x00948432
		public ulong AsbId { get; set; }

		// Token: 0x17008638 RID: 34360
		// (get) Token: 0x0601A917 RID: 108823 RVA: 0x0094A23B File Offset: 0x0094843B
		// (set) Token: 0x0601A918 RID: 108824 RVA: 0x0094A243 File Offset: 0x00948443
		public uint DatabaseId { get; set; }

		// Token: 0x17008639 RID: 34361
		// (get) Token: 0x0601A919 RID: 108825 RVA: 0x0094A24C File Offset: 0x0094844C
		// (set) Token: 0x0601A91A RID: 108826 RVA: 0x0094A254 File Offset: 0x00948454
		public bool InitiatorFlag { get; set; }

		// Token: 0x1700863A RID: 34362
		// (get) Token: 0x0601A91B RID: 108827 RVA: 0x0094A25D File Offset: 0x0094845D
		// (set) Token: 0x0601A91C RID: 108828 RVA: 0x0094A265 File Offset: 0x00948465
		public SqlserverBrokerTransmissionObjectWorktableLoadResult Result { get; set; }

		// Token: 0x1700863B RID: 34363
		// (get) Token: 0x0601A91D RID: 108829 RVA: 0x0094A26E File Offset: 0x0094846E
		// (set) Token: 0x0601A91E RID: 108830 RVA: 0x0094A276 File Offset: 0x00948476
		public ulong UniqueId { get; set; }

		// Token: 0x1700863C RID: 34364
		// (get) Token: 0x0601A91F RID: 108831 RVA: 0x0094A27F File Offset: 0x0094847F
		// (set) Token: 0x0601A920 RID: 108832 RVA: 0x0094A287 File Offset: 0x00948487
		public Guid DialogId { get; set; }

		// Token: 0x1700863D RID: 34365
		// (get) Token: 0x0601A921 RID: 108833 RVA: 0x0094A290 File Offset: 0x00948490
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_object_worktable_load_end";
			}
		}

		// Token: 0x0601A922 RID: 108834 RVA: 0x0094A298 File Offset: 0x00948498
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
				this.Result = (SqlserverBrokerTransmissionObjectWorktableLoadResult)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.UniqueId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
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
