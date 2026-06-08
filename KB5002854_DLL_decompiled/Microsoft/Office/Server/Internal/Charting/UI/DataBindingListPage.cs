using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Internal.Charting.UI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class DataBindingListPage : ChartAdminPageBase
{
	protected Button btnSave;

	private string processKey;

	private string chartWebPartUrl;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		chartWebPartUrl = ((Page)(object)this).Request.UrlReferrer.ToString();
		processKey = Guid.NewGuid().ToString();
		chartWebPartUrl = (string)FetchFromCurrentWorkingSet(processKey + "CWP_Url");
		CommitCurrentWorkingSet();
	}
}
