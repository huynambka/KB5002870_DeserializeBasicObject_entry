using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class QuerySyncVisibilityControl : WebControl
{
	private bool? shouldRender = null;

	internal static bool IsSyncSearchOptionKillSwitchActived => SPKillSwitch.IsActivated(new Guid("2E925A82-D218-4A35-B9E7-060D377F4BBA"), "5/15/2018", "FASTTWS_ForceShowSearchSyncOption");

	internal static bool IsSyncSearchOptionEnabled
	{
		get
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Expected O, but got Unknown
			bool retvalue = false;
			if (SPContext.IsCurrentContextInitialized && SPContext.Current != null && SPContext.Current.Site != null)
			{
				Guid siteId = SPContext.Current.Site.ID;
				SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
				{
					//IL_0006: Unknown result type (might be due to invalid IL or missing references)
					//IL_000c: Expected O, but got Unknown
					SPSite val = new SPSite(siteId);
					try
					{
						retvalue = val.RootWeb.AllProperties.ContainsKey("SyncSearchAllowed");
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				});
			}
			return retvalue;
		}
	}

	private bool ShouldRender
	{
		get
		{
			if (shouldRender.HasValue)
			{
				return shouldRender.Value;
			}
			shouldRender = IsSyncSearchOptionKillSwitchActived || IsSyncSearchOptionEnabled;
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
