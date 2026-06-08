using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class SiteCreatedConfirmPage : DialogAdminPageBase
{
	protected HyperLink LinkRootWeb;

	protected Literal desc;

	protected override string[] RequiredPageParameters => new string[1] { "SiteId" };

	public override string PageToRedirectOnOK => "/applications.aspx";

	protected override string PageToRedirectOnMissingPageParameter => "/_admin/CreateSite.aspx";

	protected override void OnLoad(EventArgs e)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			SPSite contextSite = SPControl.GetContextSite(Context);
			SPUrlZone zone = contextSite.Zone;
			SPSite val = new SPSite(SPRequestParameterUtility.GetValue<Guid?>(base.Request, "SiteId").Value, zone);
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
			DataBind();
		}
		string text = (base.IsPopUI ? AdminUtil.GetResource("sitecreated_pagedesc_dialog") : AdminUtil.GetResource("sitecreated_pagedesc"));
		desc.Text = SPHttpUtility.HtmlEncode(text);
	}

	protected void OkButtonClick(object sender, EventArgs e)
	{
		EndOperation();
	}
}
