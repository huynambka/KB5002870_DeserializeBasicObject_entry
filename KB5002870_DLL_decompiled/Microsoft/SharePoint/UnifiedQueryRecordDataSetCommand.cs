namespace Microsoft.SharePoint;

internal class UnifiedQueryRecordDataSetCommand
{
	private const uint OptimalQueryPageSizeDefault = 1000u;

	internal uint OptimalQueryPageSize { get; private set; }

	internal string SessionCommand { get; private set; }

	internal UnifiedQueryRecordDataSetCommand(bool useLargeDataSetCommand)
	{
		if (useLargeDataSetCommand)
		{
			SessionCommand = "ReturnLargeSet";
		}
		else
		{
			SessionCommand = "ReturnNextPreviewPage";
		}
		OptimalQueryPageSize = 1000u;
	}
}
