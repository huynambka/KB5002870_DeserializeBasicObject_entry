using System;
using System.Runtime.Serialization;
using Microsoft.Live.Storage.Infrastructure.ServiceException;

namespace Microsoft.Vroom.Exceptions;

[DataContract]
internal class ExpiredTokenVroomException : UnauthenticatedVroomException
{
	public override string DefaultPublicErrorMessage => "The provided token has expired";

	public ExpiredTokenVroomException(ErrorType errorType, string message = null)
		: base(errorType, message)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public ExpiredTokenVroomException(ErrorType errorType, Exception innerEx, string message = null)
		: base(errorType, innerEx, message)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public ExpiredTokenVroomException(SerializationInfo info, StreamingContext streamCtx)
		: base(info, streamCtx)
	{
	}
}
