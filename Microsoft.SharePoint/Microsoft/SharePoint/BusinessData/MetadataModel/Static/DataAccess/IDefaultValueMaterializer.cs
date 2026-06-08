using System;
using System.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200381E RID: 14366
	internal interface IDefaultValueMaterializer
	{
		// Token: 0x1700A7EF RID: 42991
		// (get) Token: 0x0602126D RID: 135789
		uint CacheInvalidationStamp { get; }

		// Token: 0x0602126E RID: 135790
		void InvalidateCachedRelationships();

		// Token: 0x0602126F RID: 135791
		IDictionary GetDefaultValuesForTypeDescriptor(uint typeDescriptorId);
	}
}
