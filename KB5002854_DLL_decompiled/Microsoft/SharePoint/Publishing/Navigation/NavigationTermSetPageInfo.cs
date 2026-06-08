using System.Collections.Generic;

namespace Microsoft.SharePoint.Publishing.Navigation;

internal class NavigationTermSetPageInfo
{
	private HashSet<string> nonPublishedPagesPerWeb;

	internal string PagesLibraryUrl { get; set; }

	internal bool IsPagesLibraryExists { get; set; }

	internal bool IsPagesLibraryPermissionsSameAsWeb { get; set; }

	internal bool IsWebPermissionsDifferentThanContext { get; set; }

	internal NavigationTermSetPageInfo(string pagesLibraryUrl)
	{
		PagesLibraryUrl = pagesLibraryUrl;
	}

	internal bool IsUrlANonPublishedPage(string url)
	{
		bool result = false;
		if (nonPublishedPagesPerWeb != null)
		{
			result = nonPublishedPagesPerWeb.Contains(url);
		}
		return result;
	}

	internal void AddNonPublishedPage(string url)
	{
		if (nonPublishedPagesPerWeb == null)
		{
			nonPublishedPagesPerWeb = new HashSet<string>();
		}
		nonPublishedPagesPerWeb.Add(url);
	}
}
