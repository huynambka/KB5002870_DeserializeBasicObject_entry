using System;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class TenantAdminManageMarketplaceSettings : TenantAdminPageBase
{
	protected HyperLink HyperLinkViewAppRequests;

	protected RadioButton RadioAllowPurchaseYes;

	protected RadioButton RadioAllowPurchaseNo;

	protected Label LabelMissingAppRequestsList;

	protected Label LabelCannotTurnOffAppPurchase;

	protected InputFormControl AppPurchaseSectionMessage;

	protected InputFormControl AppPurchaseSectionRadioButtons;

	protected Button ButtonOk;

	protected RadioButton RadioAllowAppsForOfficeFromStoreYes;

	protected RadioButton RadioAllowAppsForOfficeFromStoreNo;

	private SPMarketplaceSettings marketplacePlaceSettings;

	private OfficeExtensionSettingsBase officeExtensionSettings;

	private SPMarketplaceSettings MarketplaceSettings
	{
		get
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			if (marketplacePlaceSettings == null)
			{
				marketplacePlaceSettings = new SPMarketplaceSettings(SPContext.Current.Web);
			}
			return marketplacePlaceSettings;
		}
	}

	private OfficeExtensionSettingsBase OfficeExtensionSettings
	{
		get
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected O, but got Unknown
			if (officeExtensionSettings == null)
			{
				officeExtensionSettings = (OfficeExtensionSettingsBase)new TenantOfficeExtensionSettings(SPContext.Current.Web.Site.SiteSubscription);
			}
			return officeExtensionSettings;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		ConfigureControls();
	}

	protected void ButtonOk_Click(object sender, EventArgs e)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		if (MarketplaceSettings.HostSiteExist && MarketplaceSettings.CanPurchaseApps != RadioAllowPurchaseYes.Checked)
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					MarketplaceSettings.SetAppAcquisitionFlag(RadioAllowPurchaseYes.Checked);
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		if (OfficeExtensionSettings.AllowOfficeExtensionsFromMarketplace != RadioAllowAppsForOfficeFromStoreYes.Checked)
		{
			OfficeExtensionSettings.AllowOfficeExtensionsFromMarketplace = RadioAllowAppsForOfficeFromStoreYes.Checked;
		}
		SPUtility.Redirect(SPContext.Current.Web.Url, (SPRedirectFlags)16, HttpContext.Current);
	}

	private void ConfigureControls()
	{
		if (MarketplaceSettings.HostSiteExist)
		{
			if (!((Page)(object)this).IsPostBack)
			{
				((Control)(object)AppPurchaseSectionRadioButtons).Visible = true;
				((Control)(object)AppPurchaseSectionMessage).Visible = false;
				RadioAllowPurchaseYes.Checked = MarketplaceSettings.CanPurchaseApps;
				RadioAllowPurchaseNo.Checked = !MarketplaceSettings.CanPurchaseApps;
			}
			if (MarketplaceSettings.AppRequestsListFullPath != (SPResourcePath)null)
			{
				HyperLinkViewAppRequests.Visible = true;
				HyperLinkViewAppRequests.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "MarketplaceSettings_ViewAppRequests", new object[0]);
				HyperLinkViewAppRequests.NavigateUrl = SPResourcePath.GetDecodedUrlOrDefault(MarketplaceSettings.AppRequestsListFullPath);
				LabelMissingAppRequestsList.Visible = false;
			}
			else
			{
				HyperLinkViewAppRequests.Visible = false;
				LabelMissingAppRequestsList.Visible = true;
				LabelMissingAppRequestsList.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "MarketplaceSettings_MissingAppRequestsList", new object[0]);
			}
		}
		else
		{
			((Control)(object)AppPurchaseSectionRadioButtons).Visible = false;
			((Control)(object)AppPurchaseSectionMessage).Visible = true;
			LabelCannotTurnOffAppPurchase.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "MarketplaceSettings_CannotTurnOffAppPurchase", new object[0]);
			HyperLinkViewAppRequests.Visible = false;
			LabelMissingAppRequestsList.Text = SPResource.GetString(CultureInfo.CurrentUICulture, "MarketplaceSettings_MissingCorporateCatalogSite", new object[0]);
		}
		if (!((Page)(object)this).IsPostBack)
		{
			RadioAllowAppsForOfficeFromStoreYes.Checked = OfficeExtensionSettings.AllowOfficeExtensionsFromMarketplace;
			RadioAllowAppsForOfficeFromStoreNo.Checked = !OfficeExtensionSettings.AllowOfficeExtensionsFromMarketplace;
		}
	}
}
