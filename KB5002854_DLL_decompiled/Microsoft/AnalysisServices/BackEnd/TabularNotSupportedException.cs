using System;

namespace Microsoft.AnalysisServices.BackEnd;

internal class TabularNotSupportedException : NotSupportedException
{
	public TabularNotSupportedException()
	{
	}

	public TabularNotSupportedException(string message)
		: base(message)
	{
	}
}
