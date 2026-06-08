using System;
using System.Data.SqlClient;

namespace Microsoft.Office.ServiceInfrastructure.Runtime.SystemHealth;

internal sealed class SqlExceptionErrorHandler : ErrorCodeHandler
{
	protected override int? ExtractErrorCodeInternal(Exception exception)
	{
		if (exception is SqlException ex)
		{
			return ex.ErrorCode;
		}
		return null;
	}
}
