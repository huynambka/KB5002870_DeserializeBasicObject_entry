using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B70 RID: 11120
	internal sealed class DatabasesBackupRestoreThroughput : SqlExtendedEvent
	{
		// Token: 0x170087DA RID: 34778
		// (get) Token: 0x0601ACB8 RID: 109752 RVA: 0x0094DEA1 File Offset: 0x0094C0A1
		// (set) Token: 0x0601ACB9 RID: 109753 RVA: 0x0094DEA9 File Offset: 0x0094C0A9
		public ulong Count { get; set; }

		// Token: 0x170087DB RID: 34779
		// (get) Token: 0x0601ACBA RID: 109754 RVA: 0x0094DEB2 File Offset: 0x0094C0B2
		// (set) Token: 0x0601ACBB RID: 109755 RVA: 0x0094DEBA File Offset: 0x0094C0BA
		public long Increment { get; set; }

		// Token: 0x170087DC RID: 34780
		// (get) Token: 0x0601ACBC RID: 109756 RVA: 0x0094DEC3 File Offset: 0x0094C0C3
		// (set) Token: 0x0601ACBD RID: 109757 RVA: 0x0094DECB File Offset: 0x0094C0CB
		public ushort DatabaseId { get; set; }

		// Token: 0x170087DD RID: 34781
		// (get) Token: 0x0601ACBE RID: 109758 RVA: 0x0094DED4 File Offset: 0x0094C0D4
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_backup_restore_throughput";
			}
		}

		// Token: 0x0601ACBF RID: 109759 RVA: 0x0094DEDC File Offset: 0x0094C0DC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Increment = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
