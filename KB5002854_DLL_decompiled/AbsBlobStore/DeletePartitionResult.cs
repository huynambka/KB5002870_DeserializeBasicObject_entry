using System;
using System.Collections.Generic;

namespace AbsBlobStore;

public class DeletePartitionResult
{
	public IList<Tuple<string, Exception>> ComponentErrorCodes = new List<Tuple<string, Exception>>();

	public ErrorCodes ErrorCode { get; internal set; }

	public DeletePartitionResult()
	{
		ErrorCode = ErrorCodes.OperationPending;
	}

	public void CopyFrom(DeletePartitionResult other)
	{
		ErrorCode = other.ErrorCode;
		ComponentErrorCodes = other.ComponentErrorCodes;
	}

	public void AddComponentErrorsFrom(DeletePartitionResult other)
	{
		foreach (Tuple<string, Exception> componentErrorCode in other.ComponentErrorCodes)
		{
			ComponentErrorCodes.Add(componentErrorCode);
		}
	}
}
