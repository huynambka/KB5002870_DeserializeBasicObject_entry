using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.SharePoint;

namespace Microsoft.Vroom.Exceptions;

[DataContract]
internal class IssuerNameAndNameIdMismatchVroomException : UnauthenticatedVroomException
{
	public override string DefaultPublicErrorMessage => SPResource.GetString(CultureInfo.InvariantCulture, "UnknownNameId", new object[0]);

	public IssuerNameAndNameIdMismatchVroomException(ErrorType errorType, string message = null)
		: base(errorType, message)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public IssuerNameAndNameIdMismatchVroomException(ErrorType errorType, Exception innerEx, string message = null)
		: base(errorType, innerEx, message)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public IssuerNameAndNameIdMismatchVroomException(SerializationInfo info, StreamingContext streamCtx)
		: base(info, streamCtx)
	{
	}
}
