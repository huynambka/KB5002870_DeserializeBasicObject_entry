using System;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003817 RID: 14359
	internal interface IAssociationGroupMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x06021240 RID: 135744
		uint[] GetAssociationGroupIdsForEntityId(uint entityId);

		// Token: 0x06021241 RID: 135745
		NamedAssociationGroupDictionary GetNamedAssociationGroupDictionary(uint[] associationGroupIds);
	}
}
