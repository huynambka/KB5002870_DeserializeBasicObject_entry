using System;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators;

internal class DocvizOperatorException : Exception
{
	public DocvizOperatorException(string record)
		: base(record)
	{
	}

	public DocvizOperatorException(string message, Exception record)
		: base(message, record)
	{
	}
}
