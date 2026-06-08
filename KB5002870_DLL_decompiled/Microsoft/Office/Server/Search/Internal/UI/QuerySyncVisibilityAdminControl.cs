using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Internal.UI;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class QuerySyncVisibilityAdminControl : WebControl
{
	internal static readonly Guid SearchAllowSyncOptionInTenantKillSwitchGuid = new Guid("2B72DF60-4ABF-4F57-8EFF-A07DB4FC0EE3");

	private bool? shouldRender = null;

	private bool ShouldRender
	{
		get
		{
			if (shouldRender.HasValue)
			{
				return shouldRender.Value;
			}
			shouldRender = SPKillSwitch.IsActivated(SearchAllowSyncOptionInTenantKillSwitchGuid, "5/15/2018", "FASTTWS_TenandAdminShowSyncSearchOption");
			return ShouldRender;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		if (ShouldRender)
		{
			base.Render(output);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderBeginTag(HtmlTextWriter output)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void RenderEndTag(HtmlTextWriter output)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (ShouldRender)
		{
			base.CreateChildControls();
		}
		else
		{
			Controls.Clear();
		}
	}
}
