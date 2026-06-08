namespace Microsoft.SharePoint;

internal class SPDocLibTile : SPListTile
{
	internal override AppType AppType => AppType.Doclib;

	internal SPDocLibTile(SPList doclib, SPAppTileCollection collection)
		: base(doclib, collection)
	{
	}
}
