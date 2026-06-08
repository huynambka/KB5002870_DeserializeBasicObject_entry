using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B15 RID: 11029
	internal sealed class BrokerTransmissionObjectWorktableSaveEnd : SqlExtendedEvent
	{
		// Token: 0x17008644 RID: 34372
		// (get) Token: 0x0601A931 RID: 108849 RVA: 0x0094A416 File Offset: 0x00948616
		// (set) Token: 0x0601A932 RID: 108850 RVA: 0x0094A41E File Offset: 0x0094861E
		public ulong AsbId { get; set; }

		// Token: 0x17008645 RID: 34373
		// (get) Token: 0x0601A933 RID: 108851 RVA: 0x0094A427 File Offset: 0x00948627
		// (set) Token: 0x0601A934 RID: 108852 RVA: 0x0094A42F File Offset: 0x0094862F
		public uint DatabaseId { get; set; }

		// Token: 0x17008646 RID: 34374
		// (get) Token: 0x0601A935 RID: 108853 RVA: 0x0094A438 File Offset: 0x00948638
		// (set) Token: 0x0601A936 RID: 108854 RVA: 0x0094A440 File Offset: 0x00948640
		public bool InitiatorFlag { get; set; }

		// Token: 0x17008647 RID: 34375
		// (get) Token: 0x0601A937 RID: 108855 RVA: 0x0094A449 File Offset: 0x00948649
		// (set) Token: 0x0601A938 RID: 108856 RVA: 0x0094A451 File Offset: 0x00948651
		public ulong UniqueId { get; set; }

		// Token: 0x17008648 RID: 34376
		// (get) Token: 0x0601A939 RID: 108857 RVA: 0x0094A45A File Offset: 0x0094865A
		// (set) Token: 0x0601A93A RID: 108858 RVA: 0x0094A462 File Offset: 0x00948662
		public bool IsSaved { get; set; }

		// Token: 0x17008649 RID: 34377
		// (get) Token: 0x0601A93B RID: 108859 RVA: 0x0094A46B File Offset: 0x0094866B
		// (set) Token: 0x0601A93C RID: 108860 RVA: 0x0094A473 File Offset: 0x00948673
		public bool IsNewRecord { get; set; }

		// Token: 0x1700864A RID: 34378
		// (get) Token: 0x0601A93D RID: 108861 RVA: 0x0094A47C File Offset: 0x0094867C
		// (set) Token: 0x0601A93E RID: 108862 RVA: 0x0094A484 File Offset: 0x00948684
		public Guid DialogId { get; set; }

		// Token: 0x1700864B RID: 34379
		// (get) Token: 0x0601A93F RID: 108863 RVA: 0x0094A48D File Offset: 0x0094868D
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_transmission_object_worktable_save_end";
			}
		}

		// Token: 0x0601A940 RID: 108864 RVA: 0x0094A494 File Offset: 0x00948694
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
