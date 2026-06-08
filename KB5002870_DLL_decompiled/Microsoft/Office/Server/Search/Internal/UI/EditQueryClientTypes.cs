using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Internal.UI.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class EditQueryClientTypes : SearchAdminPageBase
{
	protected Literal pageTitle;

	protected Literal pageHeader;

	protected PageLevelError pageLevelWarning;

	protected EditQueryClientTypesControl editQueryClientTypesControl;

	protected override void OnInit(EventArgs eventArgs)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(eventArgs);
		DataVerification.ThrowIfNull(((Control)(object)this).Page.Request, "request");
		string value = ((Control)(object)this).Page.Request["level"];
		if (!Enum.TryParse<SearchObjectLevel>(value, ignoreCase: true, out var result) || result != SearchObjectLevel.SPSiteSubscription)
		{
			ErrorUtility.RedirectToStandardErrorPage(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.IncorrectSearchObjectLevel), new object[1] { string.Empty }));
		}
		else
		{
			editQueryClientTypesControl.Owner = new SearchObjectOwner(result);
			editQueryClientTypesControl.SearchApp = SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current);
		}
	}

	protected override void OnLoad(EventArgs eventArgs)
	{
		((LayoutsPageBase)this).OnLoad(eventArgs);
		pageTitle.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryClientTypes_PageTitle_Text));
		pageHeader.Text = pageTitle.Text;
	}
}
