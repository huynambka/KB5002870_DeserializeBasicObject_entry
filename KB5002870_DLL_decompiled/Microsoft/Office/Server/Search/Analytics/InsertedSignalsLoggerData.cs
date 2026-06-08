using System;

namespace Microsoft.Office.Server.Search.Analytics;

internal class InsertedSignalsLoggerData
{
	public string InsertionPointValue { get; set; }

	public int NumberOfSignals { get; set; }

	public long NumberOfCharactersInBatch { get; set; }

	public string Exception { get; set; }

	public int NumberOfWrittenSignals { get; set; }

	public DateTime InsertionTime { get; set; }

	public long DurationInMilliseconds { get; set; }

	public bool IsClientError { get; set; }

	public string SignalsSource { get; set; }

	public int NumberOfDifferentUsers { get; set; }
}
