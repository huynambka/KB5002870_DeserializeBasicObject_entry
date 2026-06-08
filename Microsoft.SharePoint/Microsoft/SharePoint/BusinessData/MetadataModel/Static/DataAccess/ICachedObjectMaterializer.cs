using System;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003806 RID: 14342
	internal interface ICachedObjectMaterializer : ICachedMaterializer
	{
		// Token: 0x060211F6 RID: 135670
		void InvalidateCachedObjects();

		// Token: 0x1700A7DA RID: 42970
		// (get) Token: 0x060211F7 RID: 135671
		uint ObjectCacheInvalidationStamp { get; }
	}
}
