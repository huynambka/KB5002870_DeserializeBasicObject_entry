namespace Microsoft.AnalysisServices.BackEnd;

internal static class StorageSRProxy
{
	public static string Critical_CannotBeginTransaction_Advanced => StorageSR.Critical_CannotBeginTransaction_Advanced;

	public static string FailToConnectToServerExceptionMessage_Advanced(string dataSourceName)
	{
		return StorageSR.FailToConnectToServerExceptionMessage_Advanced(dataSourceName);
	}
}
