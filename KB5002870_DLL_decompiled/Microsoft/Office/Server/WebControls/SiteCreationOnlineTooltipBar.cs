using System;
using System.Security.Permissions;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.WebControls;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SiteCreationOnlineTooltipBar : WebControl
{
	protected override void OnPreRender(EventArgs e)
	{
	}
}
