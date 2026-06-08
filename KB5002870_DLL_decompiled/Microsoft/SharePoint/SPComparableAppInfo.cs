using System;

namespace Microsoft.SharePoint;

internal class SPComparableAppInfo
{
	public const int MaximumNumberOfAllowedUIItems = 2000;

	internal string AppName { get; private set; }

	internal DateTime AppearanceDate { get; private set; }

	public SPComparableAppInfo(string appName, DateTime appearanceDate)
	{
		AppName = appName;
		AppearanceDate = appearanceDate;
	}

	internal static void SortAppInfos(SPComparableAppInfo[] appInfos, SPAppSortingCriterion sortingCriterion)
	{
		switch (sortingCriterion)
		{
		case SPAppSortingCriterion.AppName:
			Array.Sort(appInfos, new SPComparableAppInfoAppNameBasedComparer());
			break;
		case SPAppSortingCriterion.AppearanceDate:
			Array.Sort(appInfos, new SPComparableAppInfoDescendingAppearanceDateBasedComparer());
			break;
		}
	}

	internal static SPComparableAppInfo[] SearchAppInfos(SPComparableAppInfo[] appInfos, string keyword)
	{
		return Array.FindAll(appInfos, (SPComparableAppInfo appInfo) => appInfo.AppName.IndexOf(keyword, StringComparison.CurrentCultureIgnoreCase) != -1);
	}
}
