using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class SiteFeedWebPart : FeedWebPartBase
{
	protected override void OnInit(object sender, EventArgs e)
	{
		base.OnInit(sender, e);
		base.ShowPostBox = false;
		base.DisplayName = SPContext.Current.Web.Title;
		if (base.DisplayName == null || base.DisplayName.Length == 0)
		{
			base.DisplayName = SPContext.Current.Web.Name;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(object sender, EventArgs e)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Invalid comparison between Unknown and I4
		if (!UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current) || ((int)SPContext.Current.Web.AnonymousState == 2 && SPContext.Current.Web.CurrentUser == null))
		{
			((Control)(object)this).Visible = false;
			return;
		}
		if (((WebPart)(object)this).WebPartManager == null || ((WebPart)(object)this).WebPartManager.DisplayMode == WebPartManager.BrowseDisplayMode)
		{
			RegisterScripts();
			bool isSiteFeed = true;
			base.ShowPostBox = true;
			string url = SPContext.Current.Web.Url;
			SetUpInitialData(isSiteFeed, url);
			if (DeltaPage.IsRenderingDelta(((Control)(object)this).Page))
			{
				RegisterStartupScriptForPersistentFeed(isSiteFeed: true, url);
			}
		}
		((WebPart)this).OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		if (!UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current))
		{
			return;
		}
		if (((WebPart)(object)this).WebPartManager == null || ((WebPart)(object)this).WebPartManager.DisplayMode == WebPartManager.BrowseDisplayMode)
		{
			bool isSiteFeed = true;
			WriteInitialDataToPage(writer);
			if (!DeltaPage.IsRenderingDelta(((Control)(object)this).Page))
			{
				RegisterStartupScriptForPersistentFeed(isSiteFeed, SPContext.Current.Web.Url);
			}
		}
		base.RenderWebPart(writer);
	}
}
