using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal interface IEntityMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	uint[] GetEntityIdsForSystem(uint lobSystemId);

	uint[] GetSourceEntityIdsForAssociation(uint associationId);

	uint GetDestinationEntityIdForAssociation(uint associationId);

	NamespacedEntityDictionaryDictionary GetNamedEntityDictionary(uint[] entityIds);

	NamespacedEntityDictionaryDictionary GetNamespacedEntityDictionaryDictionary(string wildcardedNamespace, string wildcardedName);

	Entity GetEntityByNameAndNamespace(string @namespace, string name);

	IEntityReference GetDestinationReferenceForAssociation(uint associationId);

	IEntityReferenceCollection GetSourceReferencesForAssociation(uint associationId);
}
