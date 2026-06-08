using System;

namespace Microsoft.AnalysisServices.Turtle;

internal class OopsException : Exception
{
	internal OopsException()
		: this("oops")
	{
	}

	internal OopsException(string message)
		: base(message)
	{
	}

	internal OopsException(string format, params object[] args)
		: this(string.Format(format, args))
	{
	}
}
