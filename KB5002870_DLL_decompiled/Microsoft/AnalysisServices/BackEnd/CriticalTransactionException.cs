using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices.BackEnd;

[Serializable]
public class CriticalTransactionException : StorageException
{
	public CriticalTransactionException()
	{
	}

	public CriticalTransactionException(StorageSRData data)
		: base(data)
	{
	}

	public CriticalTransactionException(string message)
		: base(message)
	{
	}

	public CriticalTransactionException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	public CriticalTransactionException(StorageSRData data, Exception innerException)
		: base(data, innerException)
	{
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
