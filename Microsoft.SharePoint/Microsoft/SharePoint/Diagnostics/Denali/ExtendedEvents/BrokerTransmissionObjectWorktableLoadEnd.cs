using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028A6 RID: 10406
	internal sealed class BrokerTransmissionObjectWorktableLoadEnd : SqlDenaliExtendedEvent
	{
		// Token: 0x170078CA RID: 30922
		// (get) Token: 0x06018C0D RID: 101389 RVA: 0x0092B17A File Offset: 0x0092937A
		// (set) Token: 0x06018C0E RID: 101390 RVA: 0x0092B182 File Offset: 0x00929382
		public ulong AsbId { get; set; }

		// Token: 0x170078CB RID: 30923
		// (get) Token: 0x06018C0F RID: 101391 RVA: 0x0092B18B File Offset: 0x0092938B
		// (set) Token: 0x06018C10 RID: 101392 RVA: 0x0092B193 File Offset: 0x00929393
		public uint DatabaseId { get; set; }

		// Token: 0x170078CC RID: 30924
		// (get) Token: 0x06018C11 RID: 101393 RVA: 0x0092B19C File Offset: 0x0092939C
		// (set) Token: 0x06018C12 RID: 101394 RVA: 0x0092B1A4 File Offset: 0x009293A4
		public bool InitiatorFlag { get; set; }

		// Token: 0x170078CD RID: 30925
		// (get) Token: 0x06018C13 RID: 101395 RVA: 0x0092B1AD File Offset: 0x009293AD
		// (set) Token: 0x06018C14 RID: 101396 RVA: 0x0092B1B5 File Offset: 0x009293B5
		public SqlserverBrokerTransmissionObjectWorktableLoadResult Result { get; set; }

		// Token: 0x170078CE RID: 30926
		// (get) Token: 0x06018C15 RID: 101397 RVA: 0x0092B1BE File Offset: 0x009293BE
		// (set) Token: 0x06018C16 RID: 101398 RVA: 0x0092B1C6 File Offset: 0x009293C6
		public ulong UniqueId { get; set; }

		// Token: 0x170078CF RID: 30927
		// (get) Token: 0x06018C17 RID: 101399 RVA: 0x0092B1CF File Offset: 0x009293CF
		// (set) Token: 0x06018C18 RID: 101400 RVA: 0x0092B1D7 File Offset: 0x009293D7
		public Guid DialogId { get; set; }

		// Token: 0x170078D0 RID: 30928
		// (get) Token: 0x06018C19 RID: 101401 RVA: 0x0092B1E0 File Offset: 0x009293E0
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_object_worktable_load_end";
			}
		}

		// Token: 0x06018C1A RID: 101402 RVA: 0x0092B1E8 File Offset: 0x009293E8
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
