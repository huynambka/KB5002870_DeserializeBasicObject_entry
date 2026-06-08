using System;
using System.Runtime.Serialization;
using Microsoft.Live.Storage.Infrastructure.ServiceException;

namespace Microsoft.Vroom.Exceptions;

[DataContract]
internal class InvalidRoleVroomException : UnauthenticatedVroomException
{
	public override string DefaultPublicErrorMessage => "The provided role is invalid";

	public InvalidRoleVroomException(ErrorType errorType, string message = null)
		: base(errorType, message)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public InvalidRoleVroomException(ErrorType errorType, Exception innerEx, string message = null)
		: base(errorType, innerEx, message)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public InvalidRoleVroomException(SerializationInfo info, StreamingContext streamCtx)
		: base(info, streamCtx)
	{
	}
}
