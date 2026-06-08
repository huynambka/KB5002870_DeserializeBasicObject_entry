using System;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal interface IAssociationMaterializer : IMetadataObjectMaterializer
{
	uint[] GetAssociationIdsForDestinationEntityId(uint destinationEntityId);

	uint[] GetAssociationIdsForSourceEntityId(uint sourceEntityId);

	uint[] GetAssociationIdsForDataClassId(uint classId);

	uint GetAssociationIdByNameAndLobSystem(string associationName, uint lobSystemId);

	NamedAssociationDictionary GetNamedAssociationDictionary(uint[] associationids);
}
