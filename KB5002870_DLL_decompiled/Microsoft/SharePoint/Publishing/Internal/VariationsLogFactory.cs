namespace Microsoft.SharePoint.Publishing.Internal;

internal static class VariationsLogFactory
{
	internal static IVariationsLog CreateLogger(string title, LongRunningOperationJob.OperationType operationType, SPWeb web)
	{
		if (web.Site.CompatibilityLevel < 15)
		{
			return new LongRunningOperationLogger(title, operationType, web);
		}
		return new VariationsLog(web.Site.ID, operationType, title);
	}
}
