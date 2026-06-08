using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000FE RID: 254
	internal class SPModernGroup : BaseSlapiEvent
	{
		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060009B7 RID: 2487 RVA: 0x0008B498 File Offset: 0x00089698
		// (set) Token: 0x060009B8 RID: 2488 RVA: 0x0008B4A0 File Offset: 0x000896A0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060009B9 RID: 2489 RVA: 0x0008B4A9 File Offset: 0x000896A9
		// (set) Token: 0x060009BA RID: 2490 RVA: 0x0008B4B1 File Offset: 0x000896B1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid GroupId { get; private set; }

		// Token: 0x060009BB RID: 2491 RVA: 0x0008B4BC File Offset: 0x000896BC
		public SPModernGroup(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("SiteId", out obj) && obj is Guid)
			{
				this.SiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("GroupId", out obj) && obj is Guid)
			{
				this.GroupId = (Guid)obj;
			}
		}
	}
}
