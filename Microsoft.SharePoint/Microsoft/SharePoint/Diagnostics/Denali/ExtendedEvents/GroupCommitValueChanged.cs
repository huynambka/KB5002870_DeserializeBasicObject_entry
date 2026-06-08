using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002924 RID: 10532
	internal sealed class GroupCommitValueChanged : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B4D RID: 31565
		// (get) Token: 0x06019191 RID: 102801 RVA: 0x00930E4D File Offset: 0x0092F04D
		// (set) Token: 0x06019192 RID: 102802 RVA: 0x00930E55 File Offset: 0x0092F055
		public uint WaitersPerFlush { get; set; }

		// Token: 0x17007B4E RID: 31566
		// (get) Token: 0x06019193 RID: 102803 RVA: 0x00930E5E File Offset: 0x0092F05E
		// (set) Token: 0x06019194 RID: 102804 RVA: 0x00930E66 File Offset: 0x0092F066
		public ulong DurationMs { get; set; }

		// Token: 0x17007B4F RID: 31567
		// (get) Token: 0x06019195 RID: 102805 RVA: 0x00930E6F File Offset: 0x0092F06F
		// (set) Token: 0x06019196 RID: 102806 RVA: 0x00930E77 File Offset: 0x0092F077
		public uint Waiters { get; set; }

		// Token: 0x17007B50 RID: 31568
		// (get) Token: 0x06019197 RID: 102807 RVA: 0x00930E80 File Offset: 0x0092F080
		// (set) Token: 0x06019198 RID: 102808 RVA: 0x00930E88 File Offset: 0x0092F088
		public uint FlushesPerSec { get; set; }

		// Token: 0x17007B51 RID: 31569
		// (get) Token: 0x06019199 RID: 102809 RVA: 0x00930E91 File Offset: 0x0092F091
		// (set) Token: 0x0601919A RID: 102810 RVA: 0x00930E99 File Offset: 0x0092F099
		public uint NextSampleDurationMs { get; set; }

		// Token: 0x17007B52 RID: 31570
		// (get) Token: 0x0601919B RID: 102811 RVA: 0x00930EA2 File Offset: 0x0092F0A2
		// (set) Token: 0x0601919C RID: 102812 RVA: 0x00930EAA File Offset: 0x0092F0AA
		public uint NextSampleIndex { get; set; }

		// Token: 0x17007B53 RID: 31571
		// (get) Token: 0x0601919D RID: 102813 RVA: 0x00930EB3 File Offset: 0x0092F0B3
		public override string EventName
		{
			get
			{
				return "sqlserver.group_commit_value_changed";
			}
		}

		// Token: 0x0601919E RID: 102814 RVA: 0x00930EBC File Offset: 0x0092F0BC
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
