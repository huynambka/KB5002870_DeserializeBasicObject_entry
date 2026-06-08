using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028A8 RID: 10408
	internal sealed class BrokerTransmissionObjectWorktableSaveEnd : SqlDenaliExtendedEvent
	{
		// Token: 0x170078D7 RID: 30935
		// (get) Token: 0x06018C29 RID: 101417 RVA: 0x0092B366 File Offset: 0x00929566
		// (set) Token: 0x06018C2A RID: 101418 RVA: 0x0092B36E File Offset: 0x0092956E
		public ulong AsbId { get; set; }

		// Token: 0x170078D8 RID: 30936
		// (get) Token: 0x06018C2B RID: 101419 RVA: 0x0092B377 File Offset: 0x00929577
		// (set) Token: 0x06018C2C RID: 101420 RVA: 0x0092B37F File Offset: 0x0092957F
		public uint DatabaseId { get; set; }

		// Token: 0x170078D9 RID: 30937
		// (get) Token: 0x06018C2D RID: 101421 RVA: 0x0092B388 File Offset: 0x00929588
		// (set) Token: 0x06018C2E RID: 101422 RVA: 0x0092B390 File Offset: 0x00929590
		public bool InitiatorFlag { get; set; }

		// Token: 0x170078DA RID: 30938
		// (get) Token: 0x06018C2F RID: 101423 RVA: 0x0092B399 File Offset: 0x00929599
		// (set) Token: 0x06018C30 RID: 101424 RVA: 0x0092B3A1 File Offset: 0x009295A1
		public ulong UniqueId { get; set; }

		// Token: 0x170078DB RID: 30939
		// (get) Token: 0x06018C31 RID: 101425 RVA: 0x0092B3AA File Offset: 0x009295AA
		// (set) Token: 0x06018C32 RID: 101426 RVA: 0x0092B3B2 File Offset: 0x009295B2
		public bool IsSaved { get; set; }

		// Token: 0x170078DC RID: 30940
		// (get) Token: 0x06018C33 RID: 101427 RVA: 0x0092B3BB File Offset: 0x009295BB
		// (set) Token: 0x06018C34 RID: 101428 RVA: 0x0092B3C3 File Offset: 0x009295C3
		public bool IsNewRecord { get; set; }

		// Token: 0x170078DD RID: 30941
		// (get) Token: 0x06018C35 RID: 101429 RVA: 0x0092B3CC File Offset: 0x009295CC
		// (set) Token: 0x06018C36 RID: 101430 RVA: 0x0092B3D4 File Offset: 0x009295D4
		public Guid DialogId { get; set; }

		// Token: 0x170078DE RID: 30942
		// (get) Token: 0x06018C37 RID: 101431 RVA: 0x0092B3DD File Offset: 0x009295DD
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_object_worktable_save_end";
			}
		}

		// Token: 0x06018C38 RID: 101432 RVA: 0x0092B3E4 File Offset: 0x009295E4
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
				this.IsSaved = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.IsNewRecord = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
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
