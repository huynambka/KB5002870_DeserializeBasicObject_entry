using System;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003827 RID: 14375
	internal interface IIdentifierMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x060212A4 RID: 135844
		uint[] GetIdentifierIdsForEntity(uint entityId);

		// Token: 0x060212A5 RID: 135845
		IdentifierCollection GetIdentifierCollection(uint[] identifierIds);
	}
}
