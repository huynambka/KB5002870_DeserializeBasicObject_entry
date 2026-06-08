using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020038BA RID: 14522
	internal class SPComparableAppInfo
	{
		// Token: 0x06021A70 RID: 137840 RVA: 0x00BBD617 File Offset: 0x00BBB817
		public SPComparableAppInfo(string appName, DateTime appearanceDate)
		{
			this.AppName = appName;
			this.AppearanceDate = appearanceDate;
		}

		// Token: 0x1700A907 RID: 43271
		// (get) Token: 0x06021A71 RID: 137841 RVA: 0x00BBD62D File Offset: 0x00BBB82D
		// (set) Token: 0x06021A72 RID: 137842 RVA: 0x00BBD635 File Offset: 0x00BBB835
		internal string AppName { get; private set; }

		// Token: 0x1700A908 RID: 43272
		// (get) Token: 0x06021A73 RID: 137843 RVA: 0x00BBD63E File Offset: 0x00BBB83E
		// (set) Token: 0x06021A74 RID: 137844 RVA: 0x00BBD646 File Offset: 0x00BBB846
		internal DateTime AppearanceDate { get; private set; }

		// Token: 0x06021A75 RID: 137845 RVA: 0x00BBD650 File Offset: 0x00BBB850
		internal static void SortAppInfos(SPComparableAppInfo[] appInfos, SPAppSortingCriterion sortingCriterion)
		{
			switch (sortingCriterion)
			{
			case SPAppSortingCriterion.AppName:
				Array.Sort<SPComparableAppInfo>(appInfos, new SPComparableAppInfoAppNameBasedComparer());
				return;
			case SPAppSortingCriterion.AppearanceDate:
				Array.Sort<SPComparableAppInfo>(appInfos, new SPComparableAppInfoDescendingAppearanceDateBasedComparer());
				return;
			default:
				return;
			}
		}

		// Token: 0x06021A76 RID: 137846 RVA: 0x00BBD6A8 File Offset: 0x00BBB8A8
		internal static SPComparableAppInfo[] SearchAppInfos(SPComparableAppInfo[] appInfos, string keyword)
		{
			return Array.FindAll<SPComparableAppInfo>(appInfos, (SPComparableAppInfo appInfo) => appInfo.AppName.IndexOf(keyword, StringComparison.CurrentCultureIgnoreCase) != -1);
		}

		// Token: 0x0401B127 RID: 110887
		public const int MaximumNumberOfAllowedUIItems = 2000;
	}
}
