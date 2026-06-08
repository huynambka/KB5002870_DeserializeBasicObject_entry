using System;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200382C RID: 14380
	internal interface IMethodInstanceMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x060212B3 RID: 135859
		uint[] GetMethodInstanceIdsForMethod(uint methodId);

		// Token: 0x060212B4 RID: 135860
		NamedMethodInstanceDictionary GetNamedMethodInstanceDictionary(uint[] methodInstanceIds);

		// Token: 0x060212B5 RID: 135861
		uint[] GetMethodInstanceIdsForDataClass(uint dataClassId);

		// Token: 0x060212B6 RID: 135862
		uint GetFinderMethodInstanceIdForEntity(uint entityId);

		// Token: 0x060212B7 RID: 135863
		uint GetSpecificFinderMethodInstanceIdForEntity(uint entityId);

		// Token: 0x060212B8 RID: 135864
		uint GetCheckAccessMethodInstanceIdForEntity(uint entityId);
	}
}
