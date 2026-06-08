using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020038AE RID: 14510
	internal interface IQueryableAppRelatedInfo
	{
		// Token: 0x1700A8E9 RID: 43241
		// (get) Token: 0x060219ED RID: 137709
		Guid TenantId { get; }

		// Token: 0x1700A8EA RID: 43242
		// (get) Token: 0x060219EE RID: 137710
		Guid ProductId { get; }
	}
}
