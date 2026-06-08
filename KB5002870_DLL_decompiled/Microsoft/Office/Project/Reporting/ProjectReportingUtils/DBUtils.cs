using System;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using Microsoft.Office.Project.Server.DataAccessLayer;

namespace Microsoft.Office.Project.Reporting.ProjectReportingUtils;

internal static class DBUtils
{
	public static string GetString(IProjectServerDataReader dataReader, int nFieldIndex, bool fTrim)
	{
		if (dataReader == null || dataReader.IsDBNull(nFieldIndex))
		{
			return null;
		}
		if (fTrim)
		{
			return dataReader.GetString(nFieldIndex).Trim();
		}
		return dataReader.GetString(nFieldIndex);
	}

	public static string GetString(OleDbDataReader dataReader, int nFieldIndex, bool fTrim)
	{
		if (dataReader == null || dataReader.IsDBNull(nFieldIndex))
		{
			return null;
		}
		if (fTrim)
		{
			return dataReader.GetString(nFieldIndex).Trim();
		}
		return dataReader.GetString(nFieldIndex);
	}

	public static DateTime GetDateTime(IProjectServerDataReader dataReader, int nFieldIndex, DateTime defaultValue)
	{
		if (dataReader == null || dataReader.IsDBNull(nFieldIndex))
		{
			return defaultValue;
		}
		return dataReader.GetDateTime(nFieldIndex);
	}

	public static Guid GetGuid(IProjectServerDataReader dataReader, int nFieldIndex)
	{
		if (dataReader == null || dataReader.IsDBNull(nFieldIndex))
		{
			return Guid.Empty;
		}
		return dataReader.GetGuid(nFieldIndex);
	}

	public static Guid GetGuid(OleDbDataReader dataReader, int nFieldIndex)
	{
		if (dataReader == null || dataReader.IsDBNull(nFieldIndex))
		{
			return Guid.Empty;
		}
		return dataReader.GetGuid(nFieldIndex);
	}

	public static bool GetBool(IProjectServerDataReader dataReader, int nFieldIndex, bool defaultValue)
	{
		if (dataReader == null || dataReader.IsDBNull(nFieldIndex))
		{
			return defaultValue;
		}
		return dataReader.GetBoolean(nFieldIndex);
	}

	public static bool GetBoolFromByte(IProjectServerDataReader dataReader, int nFieldIndex, bool defaultValue)
	{
		if (dataReader == null || dataReader.IsDBNull(nFieldIndex))
		{
			return defaultValue;
		}
		if (dataReader.GetByte(nFieldIndex) != 0)
		{
			return true;
		}
		return false;
	}

	public static double GetDoubleFromDecimal(IProjectServerDataReader dataReader, int nFieldIndex, double defaultValue)
	{
		if (dataReader == null || dataReader.IsDBNull(nFieldIndex))
		{
			return defaultValue;
		}
		return decimal.ToDouble(dataReader.GetDecimal(nFieldIndex));
	}

	public static int GetInt(IProjectServerDataReader dataReader, int nFieldIndex, int nDefaultValue)
	{
		if (dataReader == null || dataReader.IsDBNull(nFieldIndex))
		{
			return nDefaultValue;
		}
		return dataReader.GetInt32(nFieldIndex);
	}

	public static string prepareString(string strText)
	{
		if (strText == null)
		{
			return "NULL";
		}
		return "'" + strText.Replace("'", "''") + "'";
	}

	public static string getODBCTimeStampFormat(DateTime dt)
	{
		if (dt == DateTime.MinValue)
		{
			return "NULL";
		}
		StringBuilder stringBuilder = new StringBuilder(32);
		stringBuilder.Append("{ts '");
		stringBuilder.Append(dt.Year.ToString("D4", CultureInfo.InvariantCulture));
		stringBuilder.Append("-");
		stringBuilder.Append(dt.Month.ToString("D2", CultureInfo.InvariantCulture));
		stringBuilder.Append("-");
		stringBuilder.Append(dt.Day.ToString("D2", CultureInfo.InvariantCulture));
		stringBuilder.Append(" ");
		stringBuilder.Append(dt.Hour.ToString("D2", CultureInfo.InvariantCulture));
		stringBuilder.Append(":");
		stringBuilder.Append(dt.Minute.ToString("D2", CultureInfo.InvariantCulture));
		stringBuilder.Append(":");
		stringBuilder.Append(dt.Second.ToString("D2", CultureInfo.InvariantCulture));
		stringBuilder.Append(".");
		stringBuilder.Append(dt.Millisecond.ToString("D3", CultureInfo.InvariantCulture));
		stringBuilder.Append("'}");
		return stringBuilder.ToString();
	}

	public static string GetODBCDateFormat(DateTime dt)
	{
		if (dt == DateTime.MinValue)
		{
			return "NULL";
		}
		StringBuilder stringBuilder = new StringBuilder(32);
		stringBuilder.Append("{d '");
		stringBuilder.Append(dt.Year.ToString("D4", CultureInfo.InvariantCulture));
		stringBuilder.Append("-");
		stringBuilder.Append(dt.Month.ToString("D2", CultureInfo.InvariantCulture));
		stringBuilder.Append("-");
		stringBuilder.Append(dt.Day.ToString("D2", CultureInfo.InvariantCulture));
		stringBuilder.Append("'}");
		return stringBuilder.ToString();
	}

	public static void RollbackAfterError(SqlTransaction transaction)
	{
		try
		{
			transaction?.Rollback();
		}
		catch (SqlException)
		{
		}
		catch (InvalidOperationException)
		{
		}
	}

	public static SqlParameter CreateDecimalSqlParameter(string strParameterName, byte nPrecision, byte nScale)
	{
		SqlParameter sqlParameter = new SqlParameter(strParameterName, SqlDbType.Decimal);
		sqlParameter.Precision = nPrecision;
		sqlParameter.Scale = nScale;
		return sqlParameter;
	}
}
