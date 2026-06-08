using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002BBA RID: 11194
	internal sealed class RpcCompleted : SqlExtendedEvent
	{
		// Token: 0x170089BC RID: 35260
		// (get) Token: 0x0601B0C6 RID: 110790 RVA: 0x009524FB File Offset: 0x009506FB
		// (set) Token: 0x0601B0C7 RID: 110791 RVA: 0x00952503 File Offset: 0x00950703
		public ulong Cpu { get; set; }

		// Token: 0x170089BD RID: 35261
		// (get) Token: 0x0601B0C8 RID: 110792 RVA: 0x0095250C File Offset: 0x0095070C
		// (set) Token: 0x0601B0C9 RID: 110793 RVA: 0x00952514 File Offset: 0x00950714
		public long Duration { get; set; }

		// Token: 0x170089BE RID: 35262
		// (get) Token: 0x0601B0CA RID: 110794 RVA: 0x0095251D File Offset: 0x0095071D
		// (set) Token: 0x0601B0CB RID: 110795 RVA: 0x00952525 File Offset: 0x00950725
		public ulong Reads { get; set; }

		// Token: 0x170089BF RID: 35263
		// (get) Token: 0x0601B0CC RID: 110796 RVA: 0x0095252E File Offset: 0x0095072E
		// (set) Token: 0x0601B0CD RID: 110797 RVA: 0x00952536 File Offset: 0x00950736
		public ulong Writes { get; set; }

		// Token: 0x170089C0 RID: 35264
		// (get) Token: 0x0601B0CE RID: 110798 RVA: 0x0095253F File Offset: 0x0095073F
		public override string EventName
		{
			get
			{
				return "sqlserver.rpc_completed";
			}
		}

		// Token: 0x0601B0CF RID: 110799 RVA: 0x00952548 File Offset: 0x00950748
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Cpu = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Duration = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Reads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Writes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
