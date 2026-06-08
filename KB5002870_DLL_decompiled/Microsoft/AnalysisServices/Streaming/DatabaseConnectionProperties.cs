using System;

namespace Microsoft.AnalysisServices.Streaming;

internal sealed class DatabaseConnectionProperties
{
	public int? Retries { get; set; }

	public TimeSpan? Timeout { get; set; }
}
