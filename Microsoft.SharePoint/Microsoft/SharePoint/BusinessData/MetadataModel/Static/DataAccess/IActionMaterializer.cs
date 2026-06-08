using System;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x0200380F RID: 14351
	internal interface IActionMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x06021222 RID: 135714
		uint[] GetActionIdsForEntity(uint entityId);

		// Token: 0x06021223 RID: 135715
		NamedActionDictionary GetNamedActionDictionary(uint[] actionIds);
	}
}
