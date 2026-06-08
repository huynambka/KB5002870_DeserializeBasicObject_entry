using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal interface IAssociationGroupMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	uint[] GetAssociationGroupIdsForEntityId(uint entityId);

	NamedAssociationGroupDictionary GetNamedAssociationGroupDictionary(uint[] associationGroupIds);
}
