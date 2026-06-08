using System;
using System.Collections.Generic;
using System.Net;
using Microsoft.Live.Storage.Infrastructure.ServiceException;
using Microsoft.SharePoint.Client;
using Microsoft.Vroom.Exceptions;

namespace Microsoft.FileServices.Exceptions;

internal class VroomClientServiceException : ClientServiceException
{
	public VroomClientServiceException(MonitoringData apiMonitoringData, VroomServiceException vroomServiceException)
		: base(((Exception)(object)vroomServiceException).Message, (Exception)(object)vroomServiceException)
	{
		if (vroomServiceException == null)
		{
			throw new ArgumentNullException("vroomServiceException");
		}
		base.ErrorInformation = new ErrorInformation
		{
			HttpStatusCode = ((ServiceException)vroomServiceException).DefaultHttpStatus,
			Message = ((ServiceException)vroomServiceException).PublicErrorMessage,
			RESTfulErrorCode = ((ServiceException)vroomServiceException).PublicErrorCode,
			InstanceAnnotations = new List<ErrorInstanceAnnotation>(),
			AdditionalHeaders = new WebHeaderCollection()
		};
	}
}
