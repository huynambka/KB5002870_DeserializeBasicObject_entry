using System;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal interface IActionParameterMaterializer : IMetadataObjectMaterializer
{
	uint[] GetActionParameterIdsForAction(uint actionId);

	NamedActionParameterDictionary GetNamedActionParameterDictionary(uint[] actionParameterIds);
}
