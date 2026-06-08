using System;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003808 RID: 14344
	internal interface IMetadataObjectMaterializer : ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x060211FA RID: 135674
		void InvalidateCache();

		// Token: 0x060211FB RID: 135675
		MetadataObject GetById(uint id);
	}
}
