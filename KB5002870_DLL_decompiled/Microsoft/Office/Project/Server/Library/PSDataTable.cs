using System;
using System.Data;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Library;

public class PSDataTable
{
	public static object GetColumn(DataRow row, string colName)
	{
		if (row == null || row.IsNull(colName))
		{
			return null;
		}
		return row[colName];
	}

	public static string GetColumnAsString(DataRow row, string colName)
	{
		return GetColumnAsString(row, colName, string.Empty);
	}

	public static string GetColumnAsString(DataRow row, string colName, string defaultValue)
	{
		if (row == null || row.IsNull(colName))
		{
			return defaultValue;
		}
		return Convert.ToString(row[colName], CultureInfo.InvariantCulture);
	}

	public static int GetColumnAsInt32(DataRow row, string colName)
	{
		return GetColumnAsInt32(row, colName, 0);
	}

	public static int GetColumnAsInt32(DataRow row, string colName, int defaultValue)
	{
		if (row == null || row.IsNull(colName))
		{
			return defaultValue;
		}
		return Convert.ToInt32(row[colName], CultureInfo.InvariantCulture);
	}

	public static Guid GetColumnAsGuid(DataRow row, string colName)
	{
		return GetColumnAsGuid(row, colName, Guid.Empty);
	}

	public static Guid GetColumnAsGuid(DataRow row, string colName, Guid defaultValue)
	{
		if (row == null || row.IsNull(colName))
		{
			return defaultValue;
		}
		return (Guid)row[colName];
	}

	public static DateTime GetColumnAsDateTime(DataRow row, string colName)
	{
		return GetColumnAsDateTime(row, colName, new DateTime(0L));
	}

	public static DateTime GetColumnAsDateTime(DataRow row, string colName, DateTime defaultValue)
	{
		if (row == null || row.IsNull(colName))
		{
			return defaultValue;
		}
		return (DateTime)row[colName];
	}

	public static bool GetColumnAsBoolean(DataRow row, string colName)
	{
		return GetColumnAsBoolean(row, colName, defaultValue: false);
	}

	public static bool GetColumnAsBoolean(DataRow row, string colName, bool defaultValue)
	{
		if (row == null || row.IsNull(colName))
		{
			return defaultValue;
		}
		return Convert.ToBoolean(row[colName], CultureInfo.InvariantCulture);
	}
}
