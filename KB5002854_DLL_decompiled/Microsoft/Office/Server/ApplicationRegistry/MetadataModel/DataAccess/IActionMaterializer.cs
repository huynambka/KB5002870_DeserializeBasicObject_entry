using System;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal interface IActionMaterializer : IMetadataObjectMaterializer
{
	uint[] GetActionIdsForEntity(uint entityId);

	NamedActionDictionary GetNamedActionDictionary(uint[] actionIds);
}
