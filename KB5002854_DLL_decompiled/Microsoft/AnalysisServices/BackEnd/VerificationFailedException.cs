using System;

namespace Microsoft.AnalysisServices.BackEnd;

internal class VerificationFailedException : Exception
{
	private static string GetExceptionMessage(string message)
	{
		return null;
	}

	public VerificationFailedException(string message = null)
		: base(GetExceptionMessage(message))
	{
	}
}
