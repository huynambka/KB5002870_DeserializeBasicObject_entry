using System;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200382D RID: 14381
	internal interface IMethodMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x060212B9 RID: 135865
		uint[] GetMethodIdsForDataClass(uint dataClassId);

		// Token: 0x060212BA RID: 135866
		NamedMethodDictionary GetNamedMethodDictionary(uint[] methodIds);
	}
}
