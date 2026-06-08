using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000124 RID: 292
	internal class EdiscoveryHoldUpdateLog : BaseSlapiEvent
	{
		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000E23 RID: 3619 RVA: 0x00092BA4 File Offset: 0x00090DA4
		// (set) Token: 0x06000E24 RID: 3620 RVA: 0x00092BAC File Offset: 0x00090DAC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid EDiscoverySiteId { get; private set; }

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000E25 RID: 3621 RVA: 0x00092BB5 File Offset: 0x00090DB5
		// (set) Token: 0x06000E26 RID: 3622 RVA: 0x00092BBD File Offset: 0x00090DBD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid CaseId { get; private set; }

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06000E27 RID: 3623 RVA: 0x00092BC6 File Offset: 0x00090DC6
		// (set) Token: 0x06000E28 RID: 3624 RVA: 0x00092BCE File Offset: 0x00090DCE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid HoldId { get; private set; }

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06000E29 RID: 3625 RVA: 0x00092BD7 File Offset: 0x00090DD7
		// (set) Token: 0x06000E2A RID: 3626 RVA: 0x00092BDF File Offset: 0x00090DDF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ActionType { get; private set; }

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06000E2B RID: 3627 RVA: 0x00092BE8 File Offset: 0x00090DE8
		// (set) Token: 0x06000E2C RID: 3628 RVA: 0x00092BF0 File Offset: 0x00090DF0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SourceType { get; private set; }

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000E2D RID: 3629 RVA: 0x00092BF9 File Offset: 0x00090DF9
		// (set) Token: 0x06000E2E RID: 3630 RVA: 0x00092C01 File Offset: 0x00090E01
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string HoldStatus { get; private set; }

		// Token: 0x06000E2F RID: 3631 RVA: 0x00092C0C File Offset: 0x00090E0C
		public EdiscoveryHoldUpdateLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("EDiscoverySiteId", out obj) && obj is Guid)
			{
				this.EDiscoverySiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("CaseId", out obj) && obj is Guid)
			{
				this.CaseId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("HoldId", out obj) && obj is Guid)
			{
				this.HoldId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("ActionType", out obj))
			{
				this.ActionType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SourceType", out obj))
			{
				this.SourceType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("HoldStatus", out obj))
			{
				this.HoldStatus = obj as string;
			}
		}
	}
}
