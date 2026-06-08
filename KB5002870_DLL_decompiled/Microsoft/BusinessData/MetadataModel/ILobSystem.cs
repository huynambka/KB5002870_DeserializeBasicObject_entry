using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.BusinessData.MetadataModel;

public interface ILobSystem : IMetadataObject, ILobSystemStruct, IMetadataStruct
{
	IMetadataCatalog Catalog { get; }

	INamedLobSystemInstanceDictionary GetLobSystemInstances();

	INamespacedDataClassDictionaryDictionary GetDataClasses();

	INamespacedEntityDictionaryDictionary GetEntities();
}
