using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls.EditingMenuActions;

internal sealed class AddReportAction : ConsoleAction
{
	private readonly string BaseUrl = SiteAdminUrls.GetUrl(SiteAdminPages.SiteManager) + "?Source=" + SPHttpUtility.UrlKeyValueEncode(CommonUtilities.CurrentUri.PathAndQuery) + "&rptmode=";

	private string reportId;

	public override SPBasePermissions UserRights => (SPBasePermissions)0;

	public override string NavigateUrl => BaseUrl + reportId;

	private AddReportAction()
	{
		DisplayText = string.Empty;
		reportId = string.Empty;
	}

	public AddReportAction(string reportId, string displayName)
	{
		this.reportId = reportId;
		DisplayText = displayName;
	}
}
