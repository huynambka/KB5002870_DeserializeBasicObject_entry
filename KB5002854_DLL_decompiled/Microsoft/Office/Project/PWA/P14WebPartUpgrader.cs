using Microsoft.SharePoint;

namespace Microsoft.Office.Project.PWA;

internal class P14WebPartUpgrader
{
	internal static void EnableAndUpgradePWAPagesFeature(SPWeb web)
	{
		UpgradedPWAPages.AdjustPWAPagesForNewFeature(web);
		PagePartEntry[] pagesAndParts = new PagePartEntry[2]
		{
			new PagePartEntry
			{
				Page = "default.aspx",
				WebpartType = "ProjectWorkspacesPart"
			},
			new PagePartEntry
			{
				Page = "approvals.aspx",
				WebpartType = "NonProjectTimePart"
			}
		};
		UpgradedPWAPages.RemoveWebParts(web, pagesAndParts);
	}
}
