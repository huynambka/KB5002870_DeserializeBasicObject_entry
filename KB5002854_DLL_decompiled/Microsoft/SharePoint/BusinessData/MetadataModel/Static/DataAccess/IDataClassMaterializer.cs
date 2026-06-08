using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal interface IDataClassMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	uint[] GetDataClassIdsForSystem(uint systemId);

	NamespacedDataClassDictionaryDictionary GetNamedDataClassDictionary(uint[] dataClassIds);
}
