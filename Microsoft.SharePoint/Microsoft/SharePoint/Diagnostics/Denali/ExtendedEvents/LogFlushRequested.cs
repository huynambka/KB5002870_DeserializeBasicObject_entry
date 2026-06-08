using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029A4 RID: 10660
	internal sealed class LogFlushRequested : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F13 RID: 32531
		// (get) Token: 0x0601999D RID: 104861 RVA: 0x009399D9 File Offset: 0x00937BD9
		// (set) Token: 0x0601999E RID: 104862 RVA: 0x009399E1 File Offset: 0x00937BE1
		public uint DatabaseId { get; set; }

		// Token: 0x17007F14 RID: 32532
		// (get) Token: 0x0601999F RID: 104863 RVA: 0x009399EA File Offset: 0x00937BEA
		// (set) Token: 0x060199A0 RID: 104864 RVA: 0x009399F2 File Offset: 0x00937BF2
		public SqlserverGroupCommitFlushReason Reason { get; set; }

		// Token: 0x17007F15 RID: 32533
		// (get) Token: 0x060199A1 RID: 104865 RVA: 0x009399FB File Offset: 0x00937BFB
		// (set) Token: 0x060199A2 RID: 104866 RVA: 0x00939A03 File Offset: 0x00937C03
		public uint Waiters { get; set; }

		// Token: 0x17007F16 RID: 32534
		// (get) Token: 0x060199A3 RID: 104867 RVA: 0x00939A0C File Offset: 0x00937C0C
		// (set) Token: 0x060199A4 RID: 104868 RVA: 0x00939A14 File Offset: 0x00937C14
		public ulong LogBlockId { get; set; }

		// Token: 0x17007F17 RID: 32535
		// (get) Token: 0x060199A5 RID: 104869 RVA: 0x00939A1D File Offset: 0x00937C1D
		public override string EventName
		{
			get
			{
				return "sqlserver.log_flush_requested";
			}
		}

		// Token: 0x060199A6 RID: 104870 RVA: 0x00939A24 File Offset: 0x00937C24
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Reason = (SqlserverGroupCommitFlushReason)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Waiters = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
