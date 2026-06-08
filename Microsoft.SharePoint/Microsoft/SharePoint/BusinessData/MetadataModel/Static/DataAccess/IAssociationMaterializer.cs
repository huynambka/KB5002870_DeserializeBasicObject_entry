using System;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess
{
	// Token: 0x02003819 RID: 14361
	internal interface IAssociationMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
	{
		// Token: 0x06021249 RID: 135753
		uint[] GetAssociationIdsForDestinationEntityId(uint destinationEntityId);

		// Token: 0x0602124A RID: 135754
		uint[] GetAssociationIdsForSourceEntityId(uint sourceEntityId);

		// Token: 0x0602124B RID: 135755
		uint[] GetAssociationIdsForDataClassId(uint classId);

		// Token: 0x0602124C RID: 135756
		uint[] GetAssociationIdsForAssociationGroupId(uint associationGroupId, out bool[] reverseBits);

		// Token: 0x0602124D RID: 135757
		NamedAssociationDictionary GetNamedAssociationDictionary(uint[] associationids);

		// Token: 0x0602124E RID: 135758
		IList<IAssociation> GetAssociationsList(uint[] associationids);
	}
}
