using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.BusinessData.MetadataModel;

public interface ILobSystemInstance : IMetadataObject, IMetadataStruct
{
	object CurrentConnection { get; }

	ILobSystem GetLobSystem();

	INamespacedDataClassDictionaryDictionary GetDataClasses();

	INamespacedEntityDictionaryDictionary GetEntities();

	void OpenConnection();

	void CloseConnection();

	void FlushConnections();

	void AssociateConnection(object connection);

	void DisassociateConnection();
}
