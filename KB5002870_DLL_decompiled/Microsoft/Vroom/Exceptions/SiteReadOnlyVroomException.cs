using System;
using System.Runtime.Serialization;
using Microsoft.Live.Storage.Infrastructure.ServiceException;

namespace Microsoft.Vroom.Exceptions;

[DataContract]
internal class SiteReadOnlyVroomException : ServiceNotAvailableVroomException
{
	public override string DefaultPublicErrorMessage => "The target site is currently in read-only mode and is not available";

	public SiteReadOnlyVroomException(ErrorType errorType, long? retryAfterSeconds = null, string message = null)
		: base(errorType, retryAfterSeconds, message)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public SiteReadOnlyVroomException(ErrorType errorType, Exception innerEx, long? retryAfterSeconds = null, string message = null)
		: base(errorType, innerEx, retryAfterSeconds, message)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public SiteReadOnlyVroomException(SerializationInfo info, StreamingContext streamCtx)
		: base(info, streamCtx)
	{
	}
}
