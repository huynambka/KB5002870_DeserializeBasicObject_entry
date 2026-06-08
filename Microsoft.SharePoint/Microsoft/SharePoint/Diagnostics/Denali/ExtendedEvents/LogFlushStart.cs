using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029A6 RID: 10662
	internal sealed class LogFlushStart : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F1E RID: 32542
		// (get) Token: 0x060199B5 RID: 104885 RVA: 0x00939B83 File Offset: 0x00937D83
		// (set) Token: 0x060199B6 RID: 104886 RVA: 0x00939B8B File Offset: 0x00937D8B
		public uint DatabaseId { get; set; }

		// Token: 0x17007F1F RID: 32543
		// (get) Token: 0x060199B7 RID: 104887 RVA: 0x00939B94 File Offset: 0x00937D94
		// (set) Token: 0x060199B8 RID: 104888 RVA: 0x00939B9C File Offset: 0x00937D9C
		public uint FileId { get; set; }

		// Token: 0x17007F20 RID: 32544
		// (get) Token: 0x060199B9 RID: 104889 RVA: 0x00939BA5 File Offset: 0x00937DA5
		// (set) Token: 0x060199BA RID: 104890 RVA: 0x00939BAD File Offset: 0x00937DAD
		public ulong LogBlockId { get; set; }

		// Token: 0x17007F21 RID: 32545
		// (get) Token: 0x060199BB RID: 104891 RVA: 0x00939BB6 File Offset: 0x00937DB6
		// (set) Token: 0x060199BC RID: 104892 RVA: 0x00939BBE File Offset: 0x00937DBE
		public uint WriteSize { get; set; }

		// Token: 0x17007F22 RID: 32546
		// (get) Token: 0x060199BD RID: 104893 RVA: 0x00939BC7 File Offset: 0x00937DC7
		// (set) Token: 0x060199BE RID: 104894 RVA: 0x00939BCF File Offset: 0x00937DCF
		public uint Rows { get; set; }

		// Token: 0x17007F23 RID: 32547
		// (get) Token: 0x060199BF RID: 104895 RVA: 0x00939BD8 File Offset: 0x00937DD8
		// (set) Token: 0x060199C0 RID: 104896 RVA: 0x00939BE0 File Offset: 0x00937DE0
		public uint PendingWrites { get; set; }

		// Token: 0x17007F24 RID: 32548
		// (get) Token: 0x060199C1 RID: 104897 RVA: 0x00939BE9 File Offset: 0x00937DE9
		// (set) Token: 0x060199C2 RID: 104898 RVA: 0x00939BF1 File Offset: 0x00937DF1
		public uint PendingBytes { get; set; }

		// Token: 0x17007F25 RID: 32549
		// (get) Token: 0x060199C3 RID: 104899 RVA: 0x00939BFA File Offset: 0x00937DFA
		public override string EventName
		{
			get
			{
				return "sqlserver.log_flush_start";
			}
		}

		// Token: 0x060199C4 RID: 104900 RVA: 0x00939C04 File Offset: 0x00937E04
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.WriteSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.Rows = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.PendingWrites = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.PendingBytes = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
