using System;
using System.Runtime.Serialization;

namespace Microsoft.Ceres.Evaluation.Operators.PlugIns;

[Serializable]
public class NamedPlugInOverloadException : Exception
{
	public NamedPlugInOverloadException()
	{
	}

	public NamedPlugInOverloadException(string message)
		: base(message)
	{
	}

	public NamedPlugInOverloadException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected NamedPlugInOverloadException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
