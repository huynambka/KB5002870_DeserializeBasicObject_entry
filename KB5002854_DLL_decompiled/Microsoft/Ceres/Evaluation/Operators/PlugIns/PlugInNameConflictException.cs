using System;
using System.Runtime.Serialization;

namespace Microsoft.Ceres.Evaluation.Operators.PlugIns;

[Serializable]
public class PlugInNameConflictException : Exception
{
	public PlugInNameConflictException()
	{
	}

	public PlugInNameConflictException(string message)
		: base(message)
	{
	}

	public PlugInNameConflictException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	protected PlugInNameConflictException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
