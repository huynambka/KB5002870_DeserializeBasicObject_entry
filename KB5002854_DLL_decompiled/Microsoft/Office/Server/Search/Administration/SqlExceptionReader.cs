using System;
using System.Data.SqlClient;
using System.Text;

namespace Microsoft.Office.Server.Search.Administration;

internal static class SqlExceptionReader
{
	public static string GetSqlErrorsAsString(Exception ex)
	{
		if (!(ex is SqlException ex2))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SqlError error in ex2.Errors)
		{
			string value = $"Sql Error. Class: {error.Class} LineNumber: {error.LineNumber} Message: {error.Message} Number: {error.Number} Procedure: {error.Procedure} Server: {error.Server} Source: {error.Source} State: {error.State}  ";
			stringBuilder.Append(value);
		}
		return stringBuilder.ToString();
	}
}
