using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.Data;

internal static class SqlUtils
{
	public static SqlCommand BuildSafeSqlCommand(SqlSession session, string sqlCommandText, params string[] parameters)
	{
		if (session == null)
		{
			throw new ArgumentNullException("session");
		}
		if (string.IsNullOrWhiteSpace(sqlCommandText))
		{
			throw new ArgumentException("Cannot sanitize an empty (or null) command text", "sqlCommandText");
		}
		if (parameters == null || parameters.Length == 0)
		{
			throw new ArgumentException("Missing parameters", "parameters");
		}
		if (parameters.Where((string param) => string.IsNullOrWhiteSpace(param)).Any())
		{
			throw new ArgumentException("Cannot use parameters with null or empty string values", "parameters");
		}
		string text = "@safeCommandText";
		string format = "@input{0}";
		string text2 = sqlCommandText;
		try
		{
			using SqlCommand sqlCommand = new SqlCommand();
			sqlCommand.CommandType = CommandType.Text;
			string[] array = new string[parameters.Length];
			for (int num = 0; num < parameters.Length; num++)
			{
				array[num] = string.Format(CultureInfo.InvariantCulture, format, new object[1] { num });
				sqlCommand.Parameters.Add(array[num], SqlDbType.NVarChar, parameters[num].Length).Value = parameters[num];
			}
			SqlParameter sqlParameter = sqlCommand.Parameters.Add(text, SqlDbType.NVarChar, 5000);
			sqlParameter.Direction = ParameterDirection.Output;
			text2 = (sqlCommand.CommandText = string.Format(CultureInfo.InvariantCulture, "SET {0} =", new object[1] { text }) + string.Format(CultureInfo.InvariantCulture, sqlCommandText, array));
			session.ExecuteNonQuery(sqlCommand);
			string text4 = sqlParameter.Value as string;
			if (string.IsNullOrWhiteSpace(text4))
			{
				throw new InvalidOperationException("Failed to obtain the safe SQL command text");
			}
			return new SqlCommand(text4);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1980055u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Unexpected, "Failed to run make safe command ({0}) with exception: {1}", text2, ex.ToString());
			throw;
		}
	}

	public static bool IsSqlExceptionMatch(Exception exception, params SqlExceptionNumber[] errorCodes)
	{
		if (!(exception is SqlException ex))
		{
			return false;
		}
		return errorCodes.Contains((SqlExceptionNumber)ex.Number);
	}
}
