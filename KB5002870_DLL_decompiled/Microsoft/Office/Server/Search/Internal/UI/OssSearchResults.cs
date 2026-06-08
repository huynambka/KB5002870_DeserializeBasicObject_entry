using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class OssSearchResults : LayoutsPageBase
{
	internal const SPBasePermissions PermissionMask = (SPBasePermissions)196608uL;

	protected override bool AllowAnonymousAccess => true;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)196608;

	protected override bool RequireDefaultLayoutsRights => false;

	protected override void OnPreInit(EventArgs e)
	{
		((LayoutsPageBase)this).OnPreInit(e);
		ULS.SendTraceTag(17892131u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SiteSearchPage::Start:{0}", DateTime.UtcNow.Ticks / 10000);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		((UnsecuredLayoutsPageBase)this).Render(writer);
		ULS.SendTraceTag(17892160u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "SiteSearchPage::End:{0}", DateTime.UtcNow.Ticks / 10000);
	}
}
