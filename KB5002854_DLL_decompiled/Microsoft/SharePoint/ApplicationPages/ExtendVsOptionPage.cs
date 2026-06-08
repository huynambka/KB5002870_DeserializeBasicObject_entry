using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ExtendVsOptionPage : GlobalAdminPageBase
{
	protected HyperLink LinkExtendVs;

	protected HyperLink LinkExtendVsInWebFarm;

	protected override bool AccessibleBySharePointAdminGroup => false;
}
