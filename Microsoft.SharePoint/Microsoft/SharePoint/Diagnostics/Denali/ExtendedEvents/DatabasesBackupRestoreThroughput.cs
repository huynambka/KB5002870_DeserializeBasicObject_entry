using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028E5 RID: 10469
	internal sealed class DatabasesBackupRestoreThroughput : SqlDenaliExtendedEvent
	{
		// Token: 0x170079F8 RID: 31224
		// (get) Token: 0x06018EA8 RID: 102056 RVA: 0x0092DD6F File Offset: 0x0092BF6F
		// (set) Token: 0x06018EA9 RID: 102057 RVA: 0x0092DD77 File Offset: 0x0092BF77
		public ulong Count { get; set; }

		// Token: 0x170079F9 RID: 31225
		// (get) Token: 0x06018EAA RID: 102058 RVA: 0x0092DD80 File Offset: 0x0092BF80
		// (set) Token: 0x06018EAB RID: 102059 RVA: 0x0092DD88 File Offset: 0x0092BF88
		public long Increment { get; set; }

		// Token: 0x170079FA RID: 31226
		// (get) Token: 0x06018EAC RID: 102060 RVA: 0x0092DD91 File Offset: 0x0092BF91
		// (set) Token: 0x06018EAD RID: 102061 RVA: 0x0092DD99 File Offset: 0x0092BF99
		public uint DatabaseId { get; set; }

		// Token: 0x170079FB RID: 31227
		// (get) Token: 0x06018EAE RID: 102062 RVA: 0x0092DDA2 File Offset: 0x0092BFA2
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_backup_restore_throughput";
			}
		}

		// Token: 0x06018EAF RID: 102063 RVA: 0x0092DDAC File Offset: 0x0092BFAC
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
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
