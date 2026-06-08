using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal interface IActionParameterMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	uint[] GetActionParameterIdsForAction(uint actionId);

	NamedActionParameterDictionary GetNamedActionParameterDictionary(uint[] actionParameterIds);
}
