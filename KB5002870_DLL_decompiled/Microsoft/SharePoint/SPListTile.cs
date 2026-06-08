namespace Microsoft.SharePoint;

internal class SPListTile : SPCommonListTile
{
	internal override AppType AppType => AppType.List;

	internal SPListTile(SPList list, SPAppTileCollection collection)
		: base(list, collection)
	{
	}
}
