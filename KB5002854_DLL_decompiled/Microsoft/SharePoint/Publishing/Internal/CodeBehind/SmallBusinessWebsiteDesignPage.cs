using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SmallBusinessWebsiteDesignPage : DesignPage
{
	protected override void OnInit(EventArgs e)
	{
		if (!((UnsecuredLayoutsPageBase)this).Site.IsSmallBusinessWebsite())
		{
			ULS.SendTraceTag(1360222u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Medium, "Attempted access to a SmallBusinessWebsite page but the feature is not activated.");
			SPUtility.HandleAccessDenied((Exception)new InvalidOperationException("SmallBusinessWebsiteFeatureNotActivated"));
		}
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}
}
