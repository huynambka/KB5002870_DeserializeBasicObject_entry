using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.PWA;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class HomeWebPartPage : PJBaseWebPartPage
{
	public override Guid PageUID => PageGuid.Default;

	protected override void Render(HtmlTextWriter writer)
	{
		if (_master != null)
		{
			_master.PageBrowserTitle = PJUtility.GetLocalizedString("SITEMAP_PROJECT_WEB_APP");
		}
		base.Render(writer);
	}

	protected override void OnLoad(EventArgs e)
	{
		SPUserEngagement.WriteLog("PJO_PWA_Homepage_PageLoad", (Dictionary<string, object>)null);
		base.OnLoad(e);
	}
}
