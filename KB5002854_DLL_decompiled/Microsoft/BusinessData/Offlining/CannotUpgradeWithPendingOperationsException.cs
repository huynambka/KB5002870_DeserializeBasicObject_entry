using System;
using System.Runtime.Serialization;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.Offlining;

[Serializable]
public class CannotUpgradeWithPendingOperationsException : RuntimeException
{
	public CannotUpgradeWithPendingOperationsException()
	{
	}

	public CannotUpgradeWithPendingOperationsException(string message)
		: base(message)
	{
	}

	public CannotUpgradeWithPendingOperationsException(string message, Exception inner)
		: base(message, inner)
	{
	}

	protected CannotUpgradeWithPendingOperationsException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
