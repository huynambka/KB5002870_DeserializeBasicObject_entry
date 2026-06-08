using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class TA_CreateSiteCollectionConfirmation : TenantAdminPageBase
{
	protected HyperLink LinkRootWeb;

	protected Literal desc;

	protected override void OnLoad(EventArgs e)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		base.OnLoad(e);
		if (!((Page)(object)this).IsPostBack)
		{
			string valueCheckType = SPRequestParameterUtility.GetValueCheckType<Guid>(((Page)(object)this).Request, "SiteId");
			SPSite contextSite = SPControl.GetContextSite(((Control)(object)this).Context);
			SPUrlZone zone = contextSite.Zone;
			SPSite val = new SPSite(new Guid(valueCheckType), zone);
			try
			{
				string url = val.Url;
				LinkRootWeb.Text = SPHttpUtility.HtmlEncode(url);
				LinkRootWeb.NavigateUrl = SPHttpUtility.UrlPathEncode(url, true);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			((Control)(object)this).DataBind();
		}
	}

	protected void OkButtonClick(object sender, EventArgs e)
	{
		((Page)(object)this).Response.Clear();
		((Page)(object)this).Response.Write("<script type=\"text/javascript\">window.top.location.reload(true);</script>");
		((Page)(object)this).Response.End();
	}
}
