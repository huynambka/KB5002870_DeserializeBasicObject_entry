using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

public enum DualChineseDropDownModes
{
	[Resources("", "", "DualChinese_SearchWP_DDScope_Both")]
	BothChinese,
	[Resources("", "", "DualChinese_SearchWP_DDScope_TC")]
	TraditionalChinese,
	[Resources("", "", "DualChinese_SearchWP_DDSCope_SC")]
	SimplifiedChinese
}
