using System;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal interface ILobSystemInstanceMaterializer : IMetadataObjectMaterializer
{
	uint[] GetLobSystemInstanceIds();

	uint[] GetLobSystemInstanceIdsForSystem(uint systemId);

	NamedLobSystemInstanceDictionary GetNamedLobSystemInstanceDictionary(uint[] lobSystemInstanceIds);

	LobSystemInstance GetLobSystemInstanceByName(string name, uint[] lobSystemInstanceIds);
}
