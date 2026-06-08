using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028A7 RID: 10407
	internal sealed class BrokerTransmissionObjectWorktableSaveBegin : SqlDenaliExtendedEvent
	{
		// Token: 0x170078D1 RID: 30929
		// (get) Token: 0x06018C1C RID: 101404 RVA: 0x0092B284 File Offset: 0x00929484
		// (set) Token: 0x06018C1D RID: 101405 RVA: 0x0092B28C File Offset: 0x0092948C
		public ulong AsbId { get; set; }

		// Token: 0x170078D2 RID: 30930
		// (get) Token: 0x06018C1E RID: 101406 RVA: 0x0092B295 File Offset: 0x00929495
		// (set) Token: 0x06018C1F RID: 101407 RVA: 0x0092B29D File Offset: 0x0092949D
		public uint DatabaseId { get; set; }

		// Token: 0x170078D3 RID: 30931
		// (get) Token: 0x06018C20 RID: 101408 RVA: 0x0092B2A6 File Offset: 0x009294A6
		// (set) Token: 0x06018C21 RID: 101409 RVA: 0x0092B2AE File Offset: 0x009294AE
		public bool InitiatorFlag { get; set; }

		// Token: 0x170078D4 RID: 30932
		// (get) Token: 0x06018C22 RID: 101410 RVA: 0x0092B2B7 File Offset: 0x009294B7
		// (set) Token: 0x06018C23 RID: 101411 RVA: 0x0092B2BF File Offset: 0x009294BF
		public ulong UniqueId { get; set; }

		// Token: 0x170078D5 RID: 30933
		// (get) Token: 0x06018C24 RID: 101412 RVA: 0x0092B2C8 File Offset: 0x009294C8
		// (set) Token: 0x06018C25 RID: 101413 RVA: 0x0092B2D0 File Offset: 0x009294D0
		public Guid DialogId { get; set; }

		// Token: 0x170078D6 RID: 30934
		// (get) Token: 0x06018C26 RID: 101414 RVA: 0x0092B2D9 File Offset: 0x009294D9
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_object_worktable_save_begin";
			}
		}

		// Token: 0x06018C27 RID: 101415 RVA: 0x0092B2E0 File Offset: 0x009294E0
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
				this.DialogId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
