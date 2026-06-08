using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.AnalysisServices.BackEnd;

[Serializable]
public class InvalidRecoveryDataException : StorageException
{
	public InvalidRecoveryDataException()
	{
	}

	public InvalidRecoveryDataException(Exception inner)
		: base(inner.Message, inner)
	{
	}

	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
	}
}
