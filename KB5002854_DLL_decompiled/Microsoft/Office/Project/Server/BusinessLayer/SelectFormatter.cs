namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class SelectFormatter
{
	private const string strAND = " AND ";

	private const string strEQUAL = " = ";

	public const string TRUE = " 1 ";

	public const string FALSE = " 0 ";

	public static string Select(string A, string B)
	{
		return A + " = " + B;
	}

	public static string Select(string A, string B, string C, string D)
	{
		return A + " = " + B + " AND " + C + " = " + D;
	}
}
