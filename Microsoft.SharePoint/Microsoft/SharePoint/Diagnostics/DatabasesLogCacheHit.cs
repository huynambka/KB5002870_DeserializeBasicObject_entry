using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B75 RID: 11125
	internal sealed class DatabasesLogCacheHit : SqlExtendedEvent
	{
		// Token: 0x170087ED RID: 34797
		// (get) Token: 0x0601ACE3 RID: 109795 RVA: 0x0094E17F File Offset: 0x0094C37F
		// (set) Token: 0x0601ACE4 RID: 109796 RVA: 0x0094E187 File Offset: 0x0094C387
		public ulong Count { get; set; }

		// Token: 0x170087EE RID: 34798
		// (get) Token: 0x0601ACE5 RID: 109797 RVA: 0x0094E190 File Offset: 0x0094C390
		// (set) Token: 0x0601ACE6 RID: 109798 RVA: 0x0094E198 File Offset: 0x0094C398
		public ushort DatabaseId { get; set; }

		// Token: 0x170087EF RID: 34799
		// (get) Token: 0x0601ACE7 RID: 109799 RVA: 0x0094E1A1 File Offset: 0x0094C3A1
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_log_cache_hit";
			}
		}

		// Token: 0x0601ACE8 RID: 109800 RVA: 0x0094E1A8 File Offset: 0x0094C3A8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
