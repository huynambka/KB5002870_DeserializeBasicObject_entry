using System;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003807 RID: 14343
	internal interface ICachedRelationshipMaterializer : ICachedMaterializer
	{
		// Token: 0x060211F8 RID: 135672
		void InvalidateCachedRelationships();

		// Token: 0x1700A7DB RID: 42971
		// (get) Token: 0x060211F9 RID: 135673
		uint RelationshipCacheInvalidationStamp { get; }
	}
}
