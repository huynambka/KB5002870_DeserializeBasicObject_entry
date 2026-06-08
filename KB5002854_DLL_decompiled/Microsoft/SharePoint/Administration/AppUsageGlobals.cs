namespace Microsoft.SharePoint.Administration;

internal static class AppUsageGlobals
{
	internal const int ValueColumnSize = 2048;

	internal const int InstallLocationColumnSize = 2048;

	internal const string TableName = "AppUsage";

	internal const string IndexAppId = "IX_AppUsage_AppId";

	internal const string IndexAppInstanceId = "IX_AppUsage_AppInstanceId";

	internal const int CustomAppErrorMaxLength = 1024;
}
