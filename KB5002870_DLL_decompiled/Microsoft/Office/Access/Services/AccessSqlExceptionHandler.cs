using System.Data.SqlClient;

namespace Microsoft.Office.Access.Services;

internal class AccessSqlExceptionHandler : AccessExceptionHandler
{
	internal AccessSqlExceptionHandler(SqlException exception)
		: this(exception, designTime: false)
	{
	}

	internal AccessSqlExceptionHandler(SqlException exception, bool designTime)
		: base(exception, exception.Number, GetAccessSqlExceptionMap(exception.Number, exception.Class, designTime))
	{
	}

	internal static AccessSqlExceptionMap GetAccessSqlExceptionMap(int errorNumber, int exceptionSeverity, bool designTime)
	{
		bool isHighSeverity = exceptionSeverity > 16;
		if (errorNumber == 547)
		{
			return new AccessConstraintExceptionMap(designTime);
		}
		return new AccessSqlExceptionMap(designTime, isHighSeverity);
	}
}
