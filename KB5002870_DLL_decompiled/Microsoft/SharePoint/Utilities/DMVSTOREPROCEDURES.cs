namespace Microsoft.SharePoint.Utilities;

internal static class DMVSTOREPROCEDURES
{
	public enum DMVQUERYENUM
	{
		GETTOPIOQUERY
	}

	private static string[] STOREPROCEDURES = new string[1] { "dbo.proc_GetIntensiveIOQuery" };

	public static string GetStoreProcedureName(DMVQUERYENUM query)
	{
		return STOREPROCEDURES[(int)query];
	}
}
