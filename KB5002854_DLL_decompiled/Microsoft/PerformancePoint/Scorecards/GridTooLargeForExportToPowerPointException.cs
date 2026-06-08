using System;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridTooLargeForExportToPowerPointException : BpmException
{
	public GridTooLargeForExportToPowerPointException()
	{
	}

	public GridTooLargeForExportToPowerPointException(string message)
		: base(message)
	{
	}

	public GridTooLargeForExportToPowerPointException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
