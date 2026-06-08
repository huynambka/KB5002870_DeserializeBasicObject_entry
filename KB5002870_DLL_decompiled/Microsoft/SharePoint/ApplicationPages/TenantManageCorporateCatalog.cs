using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class TenantManageCorporateCatalog : TenantAdminPageBase
{
	private const string CreateCorporateCatalogPageUrl = "TA_CreateCorporateCatalog.aspx";

	protected Button ButtonOK;

	protected InputFormControl InputFormCreateOrLinkAppCatalog;

	protected InputFormRadioButton RadioCreateNewAppCatalog;

	protected InputFormRadioButton RadioLinkExistingAppCatalog;

	protected TextBox TextBoxExistingAppCatalogSiteUrl;

	protected InputFormRequiredFieldValidator ExsitingAppCatalogSiteUrlValidator;

	protected InputFormCustomValidator ExistingAppCatalogSiteUrlCustomValidator;

	private SPTenantCorporateCuratedGalleryManager galleryManager;

	private SPTenantCorporateCuratedGalleryManager GalleryManager
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			if (galleryManager == null)
			{
				galleryManager = new SPTenantCorporateCuratedGalleryManager(SPContext.Current.Site);
			}
			return galleryManager;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (((SPCorporateCuratedGalleryManagerBase)GalleryManager).HostSiteUrl != null)
		{
			SPUtility.Redirect(((SPCorporateCuratedGalleryManagerBase)GalleryManager).HostSiteFullUrl.ToString(), (SPRedirectFlags)0, HttpContext.Current);
		}
		if (!((Page)(object)this).IsPostBack)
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
			if (SPUtility.ValidateFormDigest() && ((Control)(object)this).Page.IsValid)
			{
				string hostSite = SPEncode.UrlDecodeAsUrl(TextBoxExistingAppCatalogSiteUrl.Text.Trim());
				((SPCorporateCuratedGalleryManagerBase)GalleryManager).SetHostSite(hostSite);
				SPUtility.Redirect(((SPCorporateCuratedGalleryManagerBase)GalleryManager).HostSiteFullUrl.ToString(), (SPRedirectFlags)0, HttpContext.Current);
			}
		}
		else
		{
			string text = SPUrlUtility.CombineUrl(SPUtility.GetWebLayoutsFolder(SPContext.Current.Web), "TA_CreateCorporateCatalog.aspx");
			SPUtility.Redirect(text, (SPRedirectFlags)0, HttpContext.Current);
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
}
