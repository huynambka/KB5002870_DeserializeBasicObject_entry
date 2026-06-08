using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B97 RID: 11159
	internal sealed class GroupCommitValueChanged : SqlExtendedEvent
	{
		// Token: 0x170088B0 RID: 34992
		// (get) Token: 0x0601AE8B RID: 110219 RVA: 0x0094FD4D File Offset: 0x0094DF4D
		// (set) Token: 0x0601AE8C RID: 110220 RVA: 0x0094FD55 File Offset: 0x0094DF55
		public uint WaitersPerFlush { get; set; }

		// Token: 0x170088B1 RID: 34993
		// (get) Token: 0x0601AE8D RID: 110221 RVA: 0x0094FD5E File Offset: 0x0094DF5E
		// (set) Token: 0x0601AE8E RID: 110222 RVA: 0x0094FD66 File Offset: 0x0094DF66
		public ulong DurationMs { get; set; }

		// Token: 0x170088B2 RID: 34994
		// (get) Token: 0x0601AE8F RID: 110223 RVA: 0x0094FD6F File Offset: 0x0094DF6F
		// (set) Token: 0x0601AE90 RID: 110224 RVA: 0x0094FD77 File Offset: 0x0094DF77
		public uint Waiters { get; set; }

		// Token: 0x170088B3 RID: 34995
		// (get) Token: 0x0601AE91 RID: 110225 RVA: 0x0094FD80 File Offset: 0x0094DF80
		// (set) Token: 0x0601AE92 RID: 110226 RVA: 0x0094FD88 File Offset: 0x0094DF88
		public uint FlushesPerSec { get; set; }

		// Token: 0x170088B4 RID: 34996
		// (get) Token: 0x0601AE93 RID: 110227 RVA: 0x0094FD91 File Offset: 0x0094DF91
		// (set) Token: 0x0601AE94 RID: 110228 RVA: 0x0094FD99 File Offset: 0x0094DF99
		public uint NextSampleDurationMs { get; set; }

		// Token: 0x170088B5 RID: 34997
		// (get) Token: 0x0601AE95 RID: 110229 RVA: 0x0094FDA2 File Offset: 0x0094DFA2
		// (set) Token: 0x0601AE96 RID: 110230 RVA: 0x0094FDAA File Offset: 0x0094DFAA
		public uint NextSampleIndex { get; set; }

		// Token: 0x170088B6 RID: 34998
		// (get) Token: 0x0601AE97 RID: 110231 RVA: 0x0094FDB3 File Offset: 0x0094DFB3
		public override string EventName
		{
			get
			{
				return "sqlserver.group_commit_value_changed";
			}
		}

		// Token: 0x0601AE98 RID: 110232 RVA: 0x0094FDBC File Offset: 0x0094DFBC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.WaitersPerFlush = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DurationMs = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Waiters = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.FlushesPerSec = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.NextSampleDurationMs = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.NextSampleIndex = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
