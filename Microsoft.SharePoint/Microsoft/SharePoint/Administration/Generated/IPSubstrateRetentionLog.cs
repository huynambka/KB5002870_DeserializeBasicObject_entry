using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000129 RID: 297
	internal class IPSubstrateRetentionLog : BaseSlapiEvent
	{
		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06000E9C RID: 3740 RVA: 0x0009386C File Offset: 0x00091A6C
		// (set) Token: 0x06000E9D RID: 3741 RVA: 0x00093874 File Offset: 0x00091A74
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime StartTime { get; private set; }

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06000E9E RID: 3742 RVA: 0x0009387D File Offset: 0x00091A7D
		// (set) Token: 0x06000E9F RID: 3743 RVA: 0x00093885 File Offset: 0x00091A85
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime EndTime { get; private set; }

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06000EA0 RID: 3744 RVA: 0x0009388E File Offset: 0x00091A8E
		// (set) Token: 0x06000EA1 RID: 3745 RVA: 0x00093896 File Offset: 0x00091A96
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ActionType { get; private set; }

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06000EA2 RID: 3746 RVA: 0x0009389F File Offset: 0x00091A9F
		// (set) Token: 0x06000EA3 RID: 3747 RVA: 0x000938A7 File Offset: 0x00091AA7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int TotalItems { get; private set; }

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06000EA4 RID: 3748 RVA: 0x000938B0 File Offset: 0x00091AB0
		// (set) Token: 0x06000EA5 RID: 3749 RVA: 0x000938B8 File Offset: 0x00091AB8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SuccessItems { get; private set; }

		// Token: 0x06000EA6 RID: 3750 RVA: 0x000938C4 File Offset: 0x00091AC4
		public IPSubstrateRetentionLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("StartTime", out obj) && obj is DateTime)
			{
				this.StartTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("EndTime", out obj) && obj is DateTime)
			{
				this.EndTime = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("ActionType", out obj))
			{
				this.ActionType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("TotalItems", out obj) && obj is int)
			{
				this.TotalItems = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SuccessItems", out obj) && obj is int)
			{
				this.SuccessItems = (int)obj;
			}
		}
	}
}
