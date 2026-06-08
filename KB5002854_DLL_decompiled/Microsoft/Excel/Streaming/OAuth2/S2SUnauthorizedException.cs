using System;
using Microsoft.AnalysisServices.Streaming;

namespace Microsoft.Excel.Streaming.OAuth2;

[Serializable]
public class S2SUnauthorizedException : Exception
{
	public S2SUnauthorizedException(string message)
		: base(message)
	{
		ServerPool.Diagnostics.LogInformationWithoutPII("Streaming::S2SUnauthorizedException.cs Ctor");
	}
}
