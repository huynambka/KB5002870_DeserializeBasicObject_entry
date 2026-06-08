using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class ManageCorporateCatalog : DialogAdminPageBase
{
	private const string CreateCorporateCatalogPageUrl = "/_admin/CreateCorporateCatalog.aspx";

	protected WebApplicationSelector WebApplicationSelector;

	protected InputFormControl InputFormAppCatalogSiteInfo;

	protected HyperLink HyperLinkHostSiteUrl;

	protected Label LabelPrimaryAdministrator;

	protected HyperLink HyperLinkAppCatalogSiteSettings;

	protected Button ButtonOK;

	protected InputFormControl InputFormCreateOrLinkAppCatalog;

	protected InputFormRadioButton RadioCreateNewAppCatalog;

	protected InputFormRadioButton RadioLinkExistingAppCatalog;

	protected TextBox TextBoxExistingAppCatalogSiteUrl;

	protected InputFormRequiredFieldValidator ExsitingAppCatalogSiteUrlValidator;

	protected InputFormCustomValidator ExistingAppCatalogSiteUrlCustomValidator;

	private SPCorporateCuratedGalleryManager galleryManager;

	private SPCorporateCuratedGalleryManager GalleryManager
	{
		get
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected O, but got Unknown
			if (galleryManager == null && (SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)WebApplicationSelector).CurrentItem != (SPPersistedObject)null)
			{
				galleryManager = new SPCorporateCuratedGalleryManager(((ContextSelector<SPWebApplication>)(object)WebApplicationSelector).CurrentItem);
			}
			return galleryManager;
		}
	}

	public void OnContextChange(object sender, EventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		SPWebApplication currentItem = ((ContextSelector<SPWebApplication>)(object)WebApplicationSelector).CurrentItem;
		if ((SPPersistedObject)(object)currentItem != (SPPersistedObject)null)
		{
			galleryManager = new SPCorporateCuratedGalleryManager(currentItem);
			ConfigControls();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!base.IsPostBack)
		{
			((CheckBox)(object)RadioCreateNewAppCatalog).Checked = true;
			((CheckBox)(object)RadioLinkExistingAppCatalog).Checked = false;
		}
		TextBoxExistingAppCatalogSiteUrl.Enabled = ((CheckBox)(object)RadioLinkExistingAppCatalog).Checked;
		((WebControl)(object)ExistingAppCatalogSiteUrlCustomValidator).Enabled = ((CheckBox)(object)RadioLinkExistingAppCatalog).Checked;
		((WebControl)(object)ExsitingAppCatalogSiteUrlValidator).Enabled = ((CheckBox)(object)RadioLinkExistingAppCatalog).Checked;
	}

	protected void ButtonOK_Click(object sender, EventArgs e)
	{
		if (((CheckBox)(object)RadioLinkExistingAppCatalog).Checked)
		{
			if (SPUtility.ValidateFormDigest() && Page.IsValid)
			{
				string hostSite = SPEncode.UrlDecodeAsUrl(TextBoxExistingAppCatalogSiteUrl.Text.Trim());
				((SPCorporateCuratedGalleryManagerBase)GalleryManager).SetHostSite(hostSite);
				ConfigControls();
			}
		}
		else
		{
			SPUtility.Redirect("/_admin/CreateCorporateCatalog.aspx", (SPRedirectFlags)0, HttpContext.Current);
		}
	}

	protected void ValidateExistingAppCatalogSiteUrl(object sender, ServerValidateEventArgs e)
	{
		InputFormCustomValidator val = (InputFormCustomValidator)((sender is InputFormCustomValidator) ? sender : null);
		string empty = string.Empty;
		if (val != null && e != null)
		{
			string value = e.Value;
			if (!((SPCorporateCuratedGalleryManagerBase)GalleryManager).ValidateHostSiteUrl(value, ref empty))
			{
				((BaseValidator)(object)val).ErrorMessage = empty;
				e.IsValid = false;
			}
			else
			{
				e.IsValid = true;
			}
		}
	}

	private void ConfigControls()
	{
		string text = null;
		string text2 = null;
		string text3 = null;
		if (((SPCorporateCuratedGalleryManagerBase)GalleryManager).TryGetHostSiteInfo(ref text, ref text2, ref text3))
		{
			((Control)(object)InputFormCreateOrLinkAppCatalog).Visible = false;
			ButtonOK.Visible = false;
			((Control)(object)InputFormAppCatalogSiteInfo).Visible = true;
			HyperLinkHostSiteUrl.NavigateUrl = SPHttpUtility.UrlPathEncode(text, true);
			HyperLinkHostSiteUrl.Text = SPEncode.HtmlEncode(text);
			LabelPrimaryAdministrator.Text = SPEncode.HtmlEncode(text2);
			HyperLinkAppCatalogSiteSettings.NavigateUrl = SPHttpUtility.UrlPathEncode(text3, true);
		}
		else
		{
			((Control)(object)InputFormAppCatalogSiteInfo).Visible = false;
			((Control)(object)InputFormCreateOrLinkAppCatalog).Visible = true;
		}
	}
}
