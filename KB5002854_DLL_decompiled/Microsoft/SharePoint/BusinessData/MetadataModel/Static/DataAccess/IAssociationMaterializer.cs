using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal interface IAssociationMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	uint[] GetAssociationIdsForDestinationEntityId(uint destinationEntityId);

	uint[] GetAssociationIdsForSourceEntityId(uint sourceEntityId);

	uint[] GetAssociationIdsForDataClassId(uint classId);

	uint[] GetAssociationIdsForAssociationGroupId(uint associationGroupId, out bool[] reverseBits);

	NamedAssociationDictionary GetNamedAssociationDictionary(uint[] associationids);

	IList<IAssociation> GetAssociationsList(uint[] associationids);
}
