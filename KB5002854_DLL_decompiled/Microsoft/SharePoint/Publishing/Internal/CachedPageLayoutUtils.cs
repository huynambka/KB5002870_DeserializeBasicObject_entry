namespace Microsoft.SharePoint.Publishing.Internal;

internal class CachedPageLayoutUtils
{
	public static string GetPageLayoutId(PageLayout pageLayout)
	{
		return CachedListItemUtils.GetItemId(pageLayout.ListItem);
	}

	internal static string DetermineTitle(PageLayout pageLayout)
	{
		if (!string.IsNullOrEmpty(pageLayout.Title))
		{
			return pageLayout.Title;
		}
		return pageLayout.Name;
	}
}
