using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class DeleteCatalogSourcePage : BasePublishingPage
{
	protected Label cleanUpItemsText;

	protected Label cleanUpSourceText;

	protected override void OnLoad(EventArgs e)
	{
		if (((Page)(object)this).IsPostBack)
		{
			return;
		}
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Rte.js", false);
		string text = SPUtility.ConcatUrls(((UnsecuredLayoutsPageBase)this).Site.Url, SPUtility.ConcatUrls(SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Site), "manageresultsources.aspx?level=spsite"));
		string text2 = ((Page)(object)this).Request.QueryString.Get("id");
		if (!string.IsNullOrEmpty(text2))
		{
			CatalogConnectionManager catalogConnectionManager = new CatalogConnectionManager(((UnsecuredLayoutsPageBase)this).Site);
			CatalogConnectionSettings catalogConnectionSettings = catalogConnectionManager.GetCatalogConnectionSettings(text2);
			if (catalogConnectionSettings != null)
			{
				if (!catalogConnectionSettings.RewriteCatalogItemUrls || string.IsNullOrEmpty(catalogConnectionSettings.CatalogItemUrlRewriteTemplate))
				{
					cleanUpItemsText.Text = (string)((TemplateControl)(object)this).GetGlobalResourceObject("cms", "ib_catalogdiscovery_deletecatalog_cleanup1");
				}
				else
				{
					cleanUpItemsText.Text = string.Format(CultureInfo.CurrentUICulture, (string)((TemplateControl)(object)this).GetGlobalResourceObject("cms", "ib_catalogdiscovery_deletecatalog_cleanup1withrewrite"), new object[1] { catalogConnectionSettings.CatalogItemUrlRewriteTemplate });
				}
				if (catalogConnectionSettings.ResultSourceId != Guid.Empty)
				{
					text = SPUtility.ConcatUrls(((UnsecuredLayoutsPageBase)this).Site.Url, SPUtility.ConcatUrls(SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Site), "EditResultSource.aspx")) + "?level=spsite&sourceid=" + SPHttpUtility.UrlKeyValueEncode(catalogConnectionSettings.ResultSourceId.ToString());
				}
			}
		}
		cleanUpSourceText.Text = string.Format(CultureInfo.CurrentUICulture, (string)((TemplateControl)(object)this).GetGlobalResourceObject("cms", "ib_catalogdiscovery_deletecatalog_cleanup2"), new object[1] { text });
		base.OnLoad(e);
	}
}
