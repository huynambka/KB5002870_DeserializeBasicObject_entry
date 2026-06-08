using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices.BackEnd;

[Serializable]
public class TransactionCreationFailureException : Exception
{
	public TransactionCreationFailureException()
	{
	}

	public TransactionCreationFailureException(string message)
		: base(message)
	{
	}

	public TransactionCreationFailureException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public TransactionCreationFailureException(StorageSRData data)
		: base(data.Text, new StorageException(data))
	{
	}

	public TransactionCreationFailureException(StorageSRData data, Exception innerException)
		: base(data.Text, new StorageException(data, innerException))
	{
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
