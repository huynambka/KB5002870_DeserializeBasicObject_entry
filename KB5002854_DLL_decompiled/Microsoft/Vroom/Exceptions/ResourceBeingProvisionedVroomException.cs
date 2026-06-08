using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.SharePoint;

namespace Microsoft.Vroom.Exceptions;

[DataContract]
internal class ResourceBeingProvisionedVroomException : ItemNotFoundVroomException
{
	private const string MySiteProvisioningStr = "FileService_MySiteProvisioningError";

	public override string DefaultPublicErrorMessage => SPResource.GetString(CultureInfo.InvariantCulture, "FileService_MySiteProvisioningError", new object[0]);

	public ResourceBeingProvisionedVroomException(ErrorType errorType, string message = null)
		: base(errorType, message)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public ResourceBeingProvisionedVroomException(ErrorType errorType, Exception innerEx, string message = null)
		: base(errorType, innerEx, message)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	public ResourceBeingProvisionedVroomException(SerializationInfo info, StreamingContext streamCtx)
		: base(info, streamCtx)
	{
	}
}
