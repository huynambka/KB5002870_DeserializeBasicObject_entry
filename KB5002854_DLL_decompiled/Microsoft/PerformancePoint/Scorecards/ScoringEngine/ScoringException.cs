using System;

namespace Microsoft.PerformancePoint.Scorecards.ScoringEngine;

[Serializable]
internal class ScoringException : Exception
{
	private ErrorCode errorCode;

	public ScoringException()
	{
	}

	public ScoringException(string message, ErrorCode errorCode)
		: base(message)
	{
		this.errorCode = errorCode;
	}
}
