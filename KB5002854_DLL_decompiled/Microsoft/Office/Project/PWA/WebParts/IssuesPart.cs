using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class IssuesPart : PWSListTemplatePart
{
	protected override PWSListTemplateType _PWSListTemplateType => PWSListTemplateType.Issues;

	protected override void PWA_OnInit(EventArgs e)
	{
		base.PWA_OnInit(e);
		RibbonScriptManager.ManualInitRibbon(((Control)(object)this).Page, PjContext);
		LogUserEngagement("Issues");
	}
}
