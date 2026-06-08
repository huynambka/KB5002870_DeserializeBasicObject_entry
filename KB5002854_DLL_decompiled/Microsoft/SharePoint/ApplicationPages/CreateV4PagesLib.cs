using System;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class CreateV4PagesLib : LayoutsPageBase
{
	protected Label infoLabel;

	protected Control btnConfirm;

	protected Control btnCancel;

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)2048))
			{
				infoLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CreateV4PagesLibAskCreateLib", new object[0]));
				return;
			}
			infoLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("CreateV4PagesLibContactSiteOwner", new object[0]));
			btnConfirm.Visible = false;
			btnCancel.Visible = false;
		}
	}

	protected void BtnConfirm_Click(object sender, EventArgs e)
	{
		if (!((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)2048))
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		if (((UnsecuredLayoutsPageBase)this).Web.SitePagesLibrary == null)
		{
			SPList val = ((UnsecuredLayoutsPageBase)this).Web.Lists.EnsureSitePagesLibrary();
			if (val != null && val.ItemCount == 0)
			{
				SPUtility.AddDefaultWikiContent(val);
			}
		}
		if (((UnsecuredLayoutsPageBase)this).Web.SiteAssetsLibrary == null)
		{
			((UnsecuredLayoutsPageBase)this).Web.Lists.EnsureSiteAssetsLibrary();
		}
		string text = ((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl;
		if (text.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(0, text.Length - 1);
		}
		StringBuilder stringBuilder = new StringBuilder(text);
		stringBuilder.Append("/" + SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + "/CreateWebPage.aspx");
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "Source");
		if (!string.IsNullOrEmpty(value))
		{
			stringBuilder.Append("?Source=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(value));
		}
		SPUtility.Redirect(stringBuilder.ToString(), (SPRedirectFlags)1, ((Control)(object)this).Context);
	}
}
