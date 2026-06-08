using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal interface IActionMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	uint[] GetActionIdsForEntity(uint entityId);

	NamedActionDictionary GetNamedActionDictionary(uint[] actionIds);
}
