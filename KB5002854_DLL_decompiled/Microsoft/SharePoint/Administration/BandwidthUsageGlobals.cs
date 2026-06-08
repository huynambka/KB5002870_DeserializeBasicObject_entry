namespace Microsoft.SharePoint.Administration;

internal static class BandwidthUsageGlobals
{
	internal const int ValueColumnSize = 2048;

	internal const int InstallLocationColumnSize = 2048;

	internal const string TableName = "BandwidthUsage";

	internal const string IndexProductId = "IX_BandwidthUsage_ProductId";

	internal const string IndexComponentId = "IX_BandwidthUsage_ComponentId";

	internal const int CustomAppErrorMaxLength = 1024;
}
