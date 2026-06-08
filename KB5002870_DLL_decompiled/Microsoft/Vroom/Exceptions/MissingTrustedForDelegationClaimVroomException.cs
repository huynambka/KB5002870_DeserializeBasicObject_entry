using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.SharePoint;

namespace Microsoft.Vroom.Exceptions;

[DataContract]
internal class MissingTrustedForDelegationClaimVroomException : AccessDeniedVroomException
{
	public override string DefaultPublicErrorMessage => SPResource.GetString(CultureInfo.InvariantCulture, "ActorNotTrustedForDelegation", new object[0]);

	public MissingTrustedForDelegationClaimVroomException(ErrorType errorType, string message = null)
		: base(errorType, message)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public MissingTrustedForDelegationClaimVroomException(ErrorType errorType, Exception innerEx, string message = null)
		: base(errorType, innerEx, message)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public MissingTrustedForDelegationClaimVroomException(SerializationInfo info, StreamingContext streamCtx)
		: base(info, streamCtx)
	{
	}
}
