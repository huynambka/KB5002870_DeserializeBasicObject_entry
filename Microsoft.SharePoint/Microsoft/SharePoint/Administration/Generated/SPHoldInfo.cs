using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000FF RID: 255
	internal class SPHoldInfo : BaseSlapiEvent
	{
		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x0008B520 File Offset: 0x00089720
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x0008B528 File Offset: 0x00089728
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid SiteId { get; private set; }

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x0008B531 File Offset: 0x00089731
		// (set) Token: 0x060009BF RID: 2495 RVA: 0x0008B539 File Offset: 0x00089739
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid HoldId { get; private set; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060009C0 RID: 2496 RVA: 0x0008B542 File Offset: 0x00089742
		// (set) Token: 0x060009C1 RID: 2497 RVA: 0x0008B54A File Offset: 0x0008974A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid CaseId { get; private set; }

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060009C2 RID: 2498 RVA: 0x0008B553 File Offset: 0x00089753
		// (set) Token: 0x060009C3 RID: 2499 RVA: 0x0008B55B File Offset: 0x0008975B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime HoldAddedDate { get; private set; }

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060009C4 RID: 2500 RVA: 0x0008B564 File Offset: 0x00089764
		// (set) Token: 0x060009C5 RID: 2501 RVA: 0x0008B56C File Offset: 0x0008976C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public DateTime HoldDeletedDate { get; private set; }

		// Token: 0x060009C6 RID: 2502 RVA: 0x0008B578 File Offset: 0x00089778
		public SPHoldInfo(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("SiteId", out obj) && obj is Guid)
			{
				this.SiteId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("HoldId", out obj) && obj is Guid)
			{
				this.HoldId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("CaseId", out obj) && obj is Guid)
			{
				this.CaseId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("HoldAddedDate", out obj) && obj is DateTime)
			{
				this.HoldAddedDate = (DateTime)obj;
			}
			if (entry.CustomProperties.TryGetValue("HoldDeletedDate", out obj) && obj is DateTime)
			{
				this.HoldDeletedDate = (DateTime)obj;
			}
		}
	}
}
