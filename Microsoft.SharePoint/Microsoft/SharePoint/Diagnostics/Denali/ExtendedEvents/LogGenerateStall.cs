using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029A7 RID: 10663
	internal sealed class LogGenerateStall : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F26 RID: 32550
		// (get) Token: 0x060199C6 RID: 104902 RVA: 0x00939CBB File Offset: 0x00937EBB
		// (set) Token: 0x060199C7 RID: 104903 RVA: 0x00939CC3 File Offset: 0x00937EC3
		public uint DatabaseId { get; set; }

		// Token: 0x17007F27 RID: 32551
		// (get) Token: 0x060199C8 RID: 104904 RVA: 0x00939CCC File Offset: 0x00937ECC
		// (set) Token: 0x060199C9 RID: 104905 RVA: 0x00939CD4 File Offset: 0x00937ED4
		public uint PendingWrites { get; set; }

		// Token: 0x17007F28 RID: 32552
		// (get) Token: 0x060199CA RID: 104906 RVA: 0x00939CDD File Offset: 0x00937EDD
		// (set) Token: 0x060199CB RID: 104907 RVA: 0x00939CE5 File Offset: 0x00937EE5
		public uint PendingBytes { get; set; }

		// Token: 0x17007F29 RID: 32553
		// (get) Token: 0x060199CC RID: 104908 RVA: 0x00939CEE File Offset: 0x00937EEE
		public override string EventName
		{
			get
			{
				return "sqlserver.log_generate_stall";
			}
		}

		// Token: 0x060199CD RID: 104909 RVA: 0x00939CF8 File Offset: 0x00937EF8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PendingWrites = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PendingBytes = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
