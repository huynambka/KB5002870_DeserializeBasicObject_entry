using System;
using System.Net;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

internal sealed class WebExceptionErrorHandler : ErrorCodeHandler
{
	protected override int? ExtractErrorCodeInternal(Exception exception)
	{
		if (exception is WebException ex)
		{
			return (int)ex.Status;
		}
		return null;
	}
}
