using System.Collections.Generic;

namespace Microsoft.SharePoint.FileSync;

internal class ChangeBatchTelemetryItems
{
	private List<ChangeBatchTelemetryItem> ChangeBatchItems;

	public int Count => ChangeBatchItems.Count;

	public ChangeBatchTelemetryItems()
	{
		ChangeBatchItems = new List<ChangeBatchTelemetryItem>();
	}

	public void AddItem(ChangeBatchTelemetryItem Item)
	{
		ChangeBatchItems.Add(Item);
	}

	public IEnumerable<ChangeBatchTelemetryItem> GetNextItem()
	{
		foreach (ChangeBatchTelemetryItem changeBatchItem in ChangeBatchItems)
		{
			yield return changeBatchItem;
		}
	}
}
