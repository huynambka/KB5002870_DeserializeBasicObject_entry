using System;
using System.Runtime.Serialization;
using Microsoft.Live.Storage.Infrastructure.ServiceException;

namespace Microsoft.Vroom.Exceptions;

[DataContract]
internal class InternalAuthErrorVroomException : UnauthenticatedVroomException
{
	public override string DefaultPublicErrorMessage => "An error occured during authentication";

	public InternalAuthErrorVroomException(ErrorType errorType, string message = null)
		: base(errorType, message)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public InternalAuthErrorVroomException(ErrorType errorType, Exception innerEx, string message = null)
		: base(errorType, innerEx, message)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public InternalAuthErrorVroomException(SerializationInfo info, StreamingContext streamCtx)
		: base(info, streamCtx)
	{
	}
}
