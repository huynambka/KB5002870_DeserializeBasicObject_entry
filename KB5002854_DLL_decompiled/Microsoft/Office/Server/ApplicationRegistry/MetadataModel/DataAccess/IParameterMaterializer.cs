using System;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel.DataAccess;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
internal interface IParameterMaterializer : IMetadataObjectMaterializer
{
	uint[] GetParameterIdsForMethod(uint methodId);

	ParameterCollection GetParameterCollection(uint[] parameterIds);

	ParameterCollection GetInputParameterCollection(uint[] parameterIds);
}
