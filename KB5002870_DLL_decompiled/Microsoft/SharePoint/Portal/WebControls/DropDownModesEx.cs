using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

public enum DropDownModesEx
{
	[Resources("", "", "SearchBox_DDMode7")]
	HideScopeDD_DefaultContextual,
	[Resources("", "", "SearchBox_DDMode1")]
	HideScopeDD,
	[Resources("", "", "SearchBox_DDMode2")]
	ShowDD,
	[Resources("", "", "SearchBox_DDMode3")]
	ShowDD_DefaultURL,
	[Resources("", "", "SearchBox_DDMode4")]
	ShowDD_DefaultContextual,
	[Resources("", "", "SearchBox_DDMode5")]
	ShowDD_NoContextual,
	[Resources("", "", "SearchBox_DDMode6")]
	ShowDD_NoContextual_DefaultURL
}
