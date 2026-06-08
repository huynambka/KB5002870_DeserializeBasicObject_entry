using System;
using System.Web;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

internal sealed class HttpExceptionErrorHandler : ErrorCodeHandler
{
	protected override int? ExtractErrorCodeInternal(Exception exception)
	{
		if (exception is HttpException ex)
		{
			return ex.GetHttpCode();
		}
		return null;
	}
}
