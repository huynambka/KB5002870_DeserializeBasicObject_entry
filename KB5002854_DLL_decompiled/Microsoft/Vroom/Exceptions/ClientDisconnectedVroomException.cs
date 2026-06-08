using System;
using System.Net;
using System.Runtime.Serialization;
using Microsoft.Live.Storage.Infrastructure.ServiceException;

namespace Microsoft.Vroom.Exceptions;

[DataContract]
internal class ClientDisconnectedVroomException : VroomServiceException
{
	public override HttpStatusCode DefaultHttpStatus => HttpStatusCode.BadRequest;

	public override string DefaultPublicErrorMessage => "Client disconnected";

	public ClientDisconnectedVroomException()
		: base((ErrorType)0, (string)null)
	{
	}

	public ClientDisconnectedVroomException(ErrorType errorType, Exception innerEx, string message = null)
		: this()
	{
	}

	protected ClientDisconnectedVroomException(SerializationInfo info, StreamingContext streamCtx)
		: this()
	{
	}
}
