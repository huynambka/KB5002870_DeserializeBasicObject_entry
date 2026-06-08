using System;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003824 RID: 14372
	internal interface IFilterDescriptorMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x06021294 RID: 135828
		uint[] GetFilterDescriptorIdsForMethod(uint methodId);

		// Token: 0x06021295 RID: 135829
		FilterDescriptorCollection GetUserInputFilterDescriptorCollection(uint[] filterDescriptorIds);

		// Token: 0x06021296 RID: 135830
		FilterDescriptorCollection GetSystemFilterDescriptorCollection(uint[] filterDescriptorIds);

		// Token: 0x06021297 RID: 135831
		FilterDescriptorCollection GetAllFilterDescriptorCollection(uint[] filterDescriptorIds);
	}
}
