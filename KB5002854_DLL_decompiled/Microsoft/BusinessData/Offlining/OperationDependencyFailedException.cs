using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.BusinessData.Offlining;

[Serializable]
public sealed class OperationDependencyFailedException : RuntimeException
{
	private int operationId;

	public int OperationId => operationId;

	public OperationDependencyFailedException()
	{
	}

	public OperationDependencyFailedException(string message)
		: base(message)
	{
	}

	public OperationDependencyFailedException(string message, Exception inner)
		: base(message, inner)
	{
	}

	private OperationDependencyFailedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		operationId = info.GetInt32("operationId");
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		info.AddValue("operationId", operationId);
	}

	public OperationDependencyFailedException(string message, Exception inner, IOperation operation)
		: base(message, inner)
	{
		if (operation != null)
		{
			operationId = operation.Id;
		}
	}
}
