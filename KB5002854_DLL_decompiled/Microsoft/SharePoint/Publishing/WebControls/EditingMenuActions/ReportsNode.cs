using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ReportsNode : ConsoleNode
{
	private const string Key = "CachedReports";

	public override SPBasePermissions UserRights => (SPBasePermissions)67108864;

	public override string NavigateUrl => SiteAdminUrls.GetUrl(SiteAdminPages.SiteManager) + "?rptmode=1&Source=" + SPHttpUtility.UrlKeyValueEncode(ConsoleUtilities.CleanDisplayModeUrl(CommonUtilities.CurrentUri.PathAndQuery));

	public ReportsNode()
	{
		if (SPContext.Current.Web.UIVersion >= 4)
		{
			base.DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("SiteActionsViewSiteContentReportsDisplayText"));
		}
		else
		{
			base.DisplayText = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("SiteActionsViewReportsDisplayText"));
		}
		base.Description = string.Format(CultureInfo.CurrentUICulture, Resources.GetString("SiteActionsViewReportsDescription"));
	}

	public ReportsNode(ConsoleNode node)
		: base(node)
	{
	}
}
