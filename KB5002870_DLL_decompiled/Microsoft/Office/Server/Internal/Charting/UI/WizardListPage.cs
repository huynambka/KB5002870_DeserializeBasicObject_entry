using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Internal.Charting.UI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class WizardListPage : ChartAdminPageBase
{
	protected string storageKey;

	protected string processKey;

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		storageKey = ((Page)(object)this).Request["skey"];
		processKey = Guid.NewGuid().ToString();
		SaveInCurrentWorkingSet(processKey + "CWP_Url", ((Page)(object)this).Request.UrlReferrer.ToString());
		CommitCurrentWorkingSet();
	}
}
