using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Access.Services.Host;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Access.Services.MossHost.UI;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[CLSCompliant(false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class AccessSiteActions : SiteActions
{
	public override string Text => SPUtility.GetLocalizedString("$Resources:AccsvcWss,Options;", "AccsvcWss", Microsoft.Office.Access.Services.Host.MossHost.GetContextSite().Web.Language);
}
