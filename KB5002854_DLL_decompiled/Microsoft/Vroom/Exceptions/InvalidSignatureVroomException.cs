using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.SharePoint;

namespace Microsoft.Vroom.Exceptions;

[DataContract]
internal class InvalidSignatureVroomException : UnauthenticatedVroomException
{
	public override string DefaultPublicErrorMessage => SPResource.GetString(CultureInfo.InvariantCulture, "InvalidTokenSignature", new object[0]);

	public InvalidSignatureVroomException(ErrorType errorType, string message = null)
		: base(errorType, message)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public InvalidSignatureVroomException(ErrorType errorType, Exception innerEx, string message = null)
		: base(errorType, innerEx, message)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public InvalidSignatureVroomException(SerializationInfo info, StreamingContext streamCtx)
		: base(info, streamCtx)
	{
	}
}
