using System;
using System.Runtime.Serialization;

namespace Microsoft.Ceres.Evaluation.Operators.Graphs;

[Serializable]
public class OperatorGraphException : Exception
{
	public OperatorGraphException()
		: base("Tried to modify inactive operator graph")
	{
	}

	public OperatorGraphException(string message)
		: base(message)
	{
	}

	public OperatorGraphException(string message, Exception exception)
		: base(message, exception)
	{
	}

	protected OperatorGraphException(SerializationInfo serializationInfo, StreamingContext context)
		: base(serializationInfo, context)
	{
	}
}
