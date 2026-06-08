using System;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003830 RID: 14384
	internal interface ITypeDescriptorMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x060212BF RID: 135871
		uint GetRootTypeDescriptorId(uint parameterId);

		// Token: 0x060212C0 RID: 135872
		uint[] GetChildTypeDescriptorIds(uint typeDescriptorId);

		// Token: 0x060212C1 RID: 135873
		TypeDescriptorCollection GetTypeDescriptorCollection(uint[] typeDescriptorIds);

		// Token: 0x060212C2 RID: 135874
		uint[] GetTypeDescriptorIdsForFilterDescriptor(uint filterDescriptorId);
	}
}
