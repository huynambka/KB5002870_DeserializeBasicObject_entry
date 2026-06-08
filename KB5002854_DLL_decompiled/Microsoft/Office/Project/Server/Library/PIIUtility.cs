using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Microsoft.Office.Project.Server.Library;

internal static class PIIUtility
{
	private static Regex s_regexDupKeys = new Regex("The duplicate key value is \\([^)]*\\)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	internal static string FormatForPIIScrub(object piiValue)
	{
		return string.Format(CultureInfo.InvariantCulture, "<name>{0}</name>", new object[1] { (piiValue != null) ? piiValue.ToString() : string.Empty });
	}

	internal static string GetMessageForULS(this Exception ex)
	{
		if (ex == null)
		{
			return string.Empty;
		}
		string message = ex.ToString();
		return GetPIITaggedMessage(ex, message);
	}

	internal static string GetStringForULS(this Exception ex)
	{
		if (ex == null)
		{
			return string.Empty;
		}
		string message = ex.ToString();
		return GetPIITaggedMessage(ex, message);
	}

	private static string GetPIITaggedMessage(Exception ex, string message)
	{
		SqlException ex2 = ex as SqlException;
		if (ex2 == null && ex.InnerException != null)
		{
			ex2 = ex.InnerException as SqlException;
		}
		if (ex2 != null && (ex2.Number == 2601 || ex2.Number == 2627))
		{
			Match match = s_regexDupKeys.Match(message);
			if (match != null && match.Success)
			{
				message = message.Replace(match.Value, FormatForPIIScrub(match.Value));
			}
		}
		return message;
	}
}
