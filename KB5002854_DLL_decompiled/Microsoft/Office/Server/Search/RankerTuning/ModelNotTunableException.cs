using System;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class ModelNotTunableException : Exception
{
	internal ModelNotTunableException(Guid modelId)
		: base($"ModelId={modelId}: {ExceptionsStrings.ModelNotTunableException}")
	{
	}
}
