using System;
using System.Runtime.Serialization;
using Microsoft.Live.Storage.Infrastructure.ServiceException;

namespace Microsoft.Vroom.Exceptions;

[DataContract]
internal class SslIsRequiredVroomException : UnauthenticatedVroomException
{
	public override string DefaultPublicErrorMessage => "SSL is required when accessing this endpoint";

	public SslIsRequiredVroomException(ErrorType errorType, string message = null)
		: base(errorType, message)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public SslIsRequiredVroomException(ErrorType errorType, Exception innerEx, string message = null)
		: base(errorType, innerEx, message)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public SslIsRequiredVroomException(SerializationInfo info, StreamingContext streamCtx)
		: base(info, streamCtx)
	{
	}
}
