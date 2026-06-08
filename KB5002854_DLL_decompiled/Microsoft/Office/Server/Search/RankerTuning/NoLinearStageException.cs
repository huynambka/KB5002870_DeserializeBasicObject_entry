using System;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal class NoLinearStageException : Exception
{
	internal NoLinearStageException(Guid modelId)
		: base($"ModelId={modelId}: {ExceptionsStrings.NoLinearStageException}")
	{
	}
}
