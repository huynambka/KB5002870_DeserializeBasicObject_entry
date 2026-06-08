using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal interface IMethodInstanceMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	uint[] GetMethodInstanceIdsForMethod(uint methodId);

	NamedMethodInstanceDictionary GetNamedMethodInstanceDictionary(uint[] methodInstanceIds);

	uint[] GetMethodInstanceIdsForDataClass(uint dataClassId);

	uint GetFinderMethodInstanceIdForEntity(uint entityId);

	uint GetSpecificFinderMethodInstanceIdForEntity(uint entityId);

	uint GetCheckAccessMethodInstanceIdForEntity(uint entityId);
}
