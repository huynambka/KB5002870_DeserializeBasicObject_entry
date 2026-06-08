using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x020000DC RID: 220
	internal class RUMExtended : BaseSlapiEvent
	{
		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x00087E0C File Offset: 0x0008600C
		// (set) Token: 0x060007AE RID: 1966 RVA: 0x00087E14 File Offset: 0x00086014
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ActionName { get; private set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x00087E1D File Offset: 0x0008601D
		// (set) Token: 0x060007B0 RID: 1968 RVA: 0x00087E25 File Offset: 0x00086025
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ActionId { get; private set; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x00087E2E File Offset: 0x0008602E
		// (set) Token: 0x060007B2 RID: 1970 RVA: 0x00087E36 File Offset: 0x00086036
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid ActionGuid { get; private set; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x00087E3F File Offset: 0x0008603F
		// (set) Token: 0x060007B4 RID: 1972 RVA: 0x00087E47 File Offset: 0x00086047
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ActionDate { get; private set; }

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x00087E50 File Offset: 0x00086050
		// (set) Token: 0x060007B6 RID: 1974 RVA: 0x00087E58 File Offset: 0x00086058
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ActionType { get; private set; }

		// Token: 0x060007B7 RID: 1975 RVA: 0x00087E64 File Offset: 0x00086064
		public RUMExtended(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("ActionName", out obj))
			{
				this.ActionName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ActionId", out obj) && obj is int)
			{
				this.ActionId = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ActionGuid", out obj) && obj is Guid)
			{
				this.ActionGuid = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("ActionDate", out obj) && obj is long)
			{
				this.ActionDate = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ActionType", out obj) && obj is int)
			{
				this.ActionType = (int)obj;
			}
		}
	}
}
