namespace Microsoft.Office.Server.Search.Query.Common;

internal class LogHelper
{
	private const int MAX_LENGTH = 1000;

	internal static string FormatLogString(string logString)
	{
		if (string.IsNullOrEmpty(logString))
		{
			return string.Empty;
		}
		if (logString.Length <= 1000)
		{
			return logString;
		}
		return logString.Substring(0, 1000);
	}
}
