using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000EC RID: 236
	internal class ProjectUsageData : BaseSlapiEvent
	{
		// Token: 0x17000238 RID: 568
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x00089720 File Offset: 0x00087920
		// (set) Token: 0x060008A0 RID: 2208 RVA: 0x00089728 File Offset: 0x00087928
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060008A1 RID: 2209 RVA: 0x00089731 File Offset: 0x00087931
		// (set) Token: 0x060008A2 RID: 2210 RVA: 0x00089739 File Offset: 0x00087939
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string SiteUrl { get; private set; }

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060008A3 RID: 2211 RVA: 0x00089742 File Offset: 0x00087942
		// (set) Token: 0x060008A4 RID: 2212 RVA: 0x0008974A File Offset: 0x0008794A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Action { get; private set; }

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060008A5 RID: 2213 RVA: 0x00089753 File Offset: 0x00087953
		// (set) Token: 0x060008A6 RID: 2214 RVA: 0x0008975B File Offset: 0x0008795B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Entity { get; private set; }

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x00089764 File Offset: 0x00087964
		// (set) Token: 0x060008A8 RID: 2216 RVA: 0x0008976C File Offset: 0x0008796C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Source { get; private set; }

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060008A9 RID: 2217 RVA: 0x00089775 File Offset: 0x00087975
		// (set) Token: 0x060008AA RID: 2218 RVA: 0x0008977D File Offset: 0x0008797D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid EntityUid { get; private set; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060008AB RID: 2219 RVA: 0x00089786 File Offset: 0x00087986
		// (set) Token: 0x060008AC RID: 2220 RVA: 0x0008978E File Offset: 0x0008798E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PropertyBag { get; private set; }

		// Token: 0x060008AD RID: 2221 RVA: 0x00089798 File Offset: 0x00087998
		public ProjectUsageData(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("SiteId", out obj) && obj is Guid)
			{
				this.SiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("SiteUrl", out obj))
			{
				this.SiteUrl = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Action", out obj))
			{
				this.Action = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Entity", out obj))
			{
				this.Entity = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Source", out obj))
			{
				this.Source = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("EntityUid", out obj) && obj is Guid)
			{
				this.EntityUid = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("PropertyBag", out obj))
			{
				this.PropertyBag = obj as string;
			}
		}
	}
}
