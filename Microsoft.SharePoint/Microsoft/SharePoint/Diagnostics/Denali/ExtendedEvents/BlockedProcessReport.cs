using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002882 RID: 10370
	internal sealed class BlockedProcessReport : SqlDenaliExtendedEvent
	{
		// Token: 0x170077BE RID: 30654
		// (get) Token: 0x060189D1 RID: 100817 RVA: 0x00928B81 File Offset: 0x00926D81
		// (set) Token: 0x060189D2 RID: 100818 RVA: 0x00928B89 File Offset: 0x00926D89
		public ulong Duration { get; set; }

		// Token: 0x170077BF RID: 30655
		// (get) Token: 0x060189D3 RID: 100819 RVA: 0x00928B92 File Offset: 0x00926D92
		// (set) Token: 0x060189D4 RID: 100820 RVA: 0x00928B9A File Offset: 0x00926D9A
		public short DatabaseId { get; set; }

		// Token: 0x170077C0 RID: 30656
		// (get) Token: 0x060189D5 RID: 100821 RVA: 0x00928BA3 File Offset: 0x00926DA3
		// (set) Token: 0x060189D6 RID: 100822 RVA: 0x00928BAB File Offset: 0x00926DAB
		public int ObjectId { get; set; }

		// Token: 0x170077C1 RID: 30657
		// (get) Token: 0x060189D7 RID: 100823 RVA: 0x00928BB4 File Offset: 0x00926DB4
		// (set) Token: 0x060189D8 RID: 100824 RVA: 0x00928BBC File Offset: 0x00926DBC
		public uint IndexId { get; set; }

		// Token: 0x170077C2 RID: 30658
		// (get) Token: 0x060189D9 RID: 100825 RVA: 0x00928BC5 File Offset: 0x00926DC5
		// (set) Token: 0x060189DA RID: 100826 RVA: 0x00928BCD File Offset: 0x00926DCD
		public SqlserverLockMode LockMode { get; set; }

		// Token: 0x170077C3 RID: 30659
		// (get) Token: 0x060189DB RID: 100827 RVA: 0x00928BD6 File Offset: 0x00926DD6
		// (set) Token: 0x060189DC RID: 100828 RVA: 0x00928BDE File Offset: 0x00926DDE
		public long TransactionId { get; set; }

		// Token: 0x170077C4 RID: 30660
		// (get) Token: 0x060189DD RID: 100829 RVA: 0x00928BE7 File Offset: 0x00926DE7
		// (set) Token: 0x060189DE RID: 100830 RVA: 0x00928BEF File Offset: 0x00926DEF
		public SqlserverResourceOwnerType ResourceOwnerType { get; set; }

		// Token: 0x170077C5 RID: 30661
		// (get) Token: 0x060189DF RID: 100831 RVA: 0x00928BF8 File Offset: 0x00926DF8
		// (set) Token: 0x060189E0 RID: 100832 RVA: 0x00928C00 File Offset: 0x00926E00
		public string BlockedProcess { get; set; }

		// Token: 0x170077C6 RID: 30662
		// (get) Token: 0x060189E1 RID: 100833 RVA: 0x00928C09 File Offset: 0x00926E09
		// (set) Token: 0x060189E2 RID: 100834 RVA: 0x00928C11 File Offset: 0x00926E11
		public string DatabaseName { get; set; }

		// Token: 0x170077C7 RID: 30663
		// (get) Token: 0x060189E3 RID: 100835 RVA: 0x00928C1A File Offset: 0x00926E1A
		public override string EventName
		{
			get
			{
				return "sqlserver.blocked_process_report";
			}
		}

		// Token: 0x060189E4 RID: 100836 RVA: 0x00928C24 File Offset: 0x00926E24
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.IndexId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.LockMode = (SqlserverLockMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.TransactionId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.ResourceOwnerType = (SqlserverResourceOwnerType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.BlockedProcess = value;
				return;
			case 8:
				this.DatabaseName = value;
				return;
			default:
				return;
			}
		}
	}
}
