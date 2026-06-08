namespace Microsoft.SharePoint.Utilities;

internal interface IUsageMap
{
	void Add(string item);

	int ChooseItem(string item, int itemsCount);
}
