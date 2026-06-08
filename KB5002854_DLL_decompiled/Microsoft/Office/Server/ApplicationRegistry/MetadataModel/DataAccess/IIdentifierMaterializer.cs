using System;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal interface IIdentifierMaterializer : IMetadataObjectMaterializer
{
	uint[] GetIdentifierIdsForEntity(uint entityId);

	IdentifierCollection GetIdentifierCollection(uint[] identifierIds);
}
