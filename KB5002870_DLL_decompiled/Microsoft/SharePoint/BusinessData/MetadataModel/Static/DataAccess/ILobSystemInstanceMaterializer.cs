using Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Static.DataAccess;

internal interface ILobSystemInstanceMaterializer : IMetadataObjectMaterializer, ICachedObjectMaterializer, ICachedRelationshipMaterializer, ICachedMaterializer
{
	uint[] GetLobSystemInstanceIdsForSystem(uint systemId);

	NamedLobSystemInstanceDictionary GetNamedLobSystemInstanceDictionary(uint[] lobSystemInstanceIds);

	LobSystemInstance GetLobSystemInstanceByName(string name, uint[] lobSystemInstanceIds);
}
