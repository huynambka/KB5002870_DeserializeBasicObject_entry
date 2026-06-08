using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.CloudApps;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AppAuthorizePageBase : StorefrontDialogBase
{
	protected Label LabelAppTitle;

	protected TextBox TxtAppId;

	protected TextBox TxtTitle;

	protected TextBox TxtRealm;

	protected TextBox TxtRedirectUrl;

	protected TextBox TxtPerm;

	protected PlaceHolder RawInputSection;

	protected PlaceHolder ConsentUISection;

	protected PlaceHolder ConsentUI;

	protected Image ImgGenericAppIcon;

	protected Image ImgAppIcon;

	protected Button BtnAllow;

	protected Button BtnDeny;

	protected Button BtnRegister;

	protected HtmlContainerControl RegisterError;

	protected HtmlContainerControl RegisterSuccess;

	protected Button BtnOk;

	protected Label SecretExpirationLabel;

	protected Label SecretExpirationInfoLabel;

	protected Label UnsafeAppLabel;

	private static SPAppPermissionRequestEventArgs s_EmptyAppPermissionArgs = new SPAppPermissionRequestEventArgs();

	protected string HtmlEncodedPageTitle { get; set; }

	protected override bool EnsureTenantAdministratorAllowed => true;

	protected bool DisplayRawInput
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["DisplayRawInput"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			((Control)(object)this).ViewState["DisplayRawInput"] = value;
		}
	}

	protected string ExistingAppId
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["ExistingAppId"];
			if (obj == null)
			{
				return null;
			}
			return (string)obj;
		}
		set
		{
			((Control)(object)this).ViewState["ExistingAppId"] = value;
		}
	}

	protected bool NeedCreateApp
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["NeedCreateApp"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			((Control)(object)this).ViewState["NeedCreateApp"] = value;
		}
	}

	protected bool NeedCreateInternalApp
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["NeedCreateInternalApp"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			((Control)(object)this).ViewState["NeedCreateInternalApp"] = value;
		}
	}

	protected bool NeedCreateAutoDeployedApp
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["NeedCreateAutoDeployedApp"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			((Control)(object)this).ViewState["NeedCreateAutoDeployedApp"] = value;
		}
	}

	protected string ConsentUIAppId
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["ConsentUIAppId"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			((Control)(object)this).ViewState["ConsentUIAppId"] = value;
		}
	}

	protected string ConsentUIAppTitle
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["ConsentUIAppTitle"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			((Control)(object)this).ViewState["ConsentUIAppTitle"] = value;
		}
	}

	protected string ConsentUIEulaUrl
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["ConsentUIEulaUrl"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			((Control)(object)this).ViewState["ConsentUIEulaUrl"] = value;
		}
	}

	protected string ConsentUIPrivacyUrl
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["ConsentUIPrivacyUrl"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			((Control)(object)this).ViewState["ConsentUIPrivacyUrl"] = value;
		}
	}

	internal string ConsentUIAppIconUrl
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["ConsentUIAppIconUrl"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			((Control)(object)this).ViewState["ConsentUIAppIconUrl"] = value;
		}
	}

	protected string ConsentUIAppPublisher
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["ConsentUIAppPublisher"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			((Control)(object)this).ViewState["ConsentUIAppPublisher"] = value;
		}
	}

	protected string ConsentUIAppRealm
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["ConsentUIAppRealm"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			((Control)(object)this).ViewState["ConsentUIAppRealm"] = value;
		}
	}

	protected string ConsentUIAppSecret
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["ConsentUIAppSecret"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			((Control)(object)this).ViewState["ConsentUIAppSecret"] = value;
		}
	}

	protected string ConsentUIAppRedirectUrl
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["ConsentUIAppRedirectUrl"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			((Control)(object)this).ViewState["ConsentUIAppRedirectUrl"] = value;
		}
	}

	protected bool ConsentUIAllowAppOnlyPolicy
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["ConsentUIAllowAppOnlyPolicy"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			((Control)(object)this).ViewState["ConsentUIAllowAppOnlyPolicy"] = value;
		}
	}

	protected string ConsentUIAppPermXml
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["ConsentUIAppPermXml"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			((Control)(object)this).ViewState["ConsentUIAppPermXml"] = value;
		}
	}

	internal virtual SPAppPrincipalIdentityProvider FallbackAppPrincipalIdentityProvider => SPAppPrincipalIdentityProvider.External;

	protected string ConsentUIAppPrincipalXml
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["ConsentUIAppPrincipalXml"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			((Control)(object)this).ViewState["ConsentUIAppPrincipalXml"] = value;
		}
	}

	protected string FullPermissionXml => ConsentUIAppPermXml + ConsentUIAppPrincipalXml;

	protected Guid ProductId
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["ProductId"];
			if (obj == null)
			{
				return Guid.Empty;
			}
			return (Guid)obj;
		}
		set
		{
			((Control)(object)this).ViewState["ProductId"] = value;
		}
	}

	private ReadOnlyCollection<SPAppPermissionProvider> Providers { get; set; }

	private bool RightsCheckPassed { get; set; }

	protected bool IsAppIdRevoked => AppRegistrationAdmin.IsAppIdDisabled(ConsentUIAppId);

	public AppAuthorizePageBase()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)1;
	}

	protected override void OnLoad(EventArgs e)
	{
		RightsCheckPassed = true;
		((LayoutsPageBase)this).OnLoad(e);
		RawInputSection.Visible = DisplayRawInput;
		ConsentUISection.Visible = !DisplayRawInput;
		bool flag = "IE".Equals(HttpContext.Current.Request.Browser.Browser, StringComparison.Ordinal);
		if (!DisplayRawInput && !string.IsNullOrEmpty(ConsentUIAppId) && !string.IsNullOrEmpty(ConsentUIAppTitle) && !string.IsNullOrEmpty(ConsentUIAppPermXml))
		{
			ConsentUI.Controls.Clear();
			CreateConsentUI(ConsentUI);
			UpdatePageTitleUsingAppTitle();
		}
		else
		{
			HtmlEncodedPageTitle = SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("appinv_pagetitle", new object[0]));
		}
		if (flag)
		{
			return;
		}
		string text = "";
		if ((SPPersistedObject)null != (SPPersistedObject)(object)SPFarm.Local)
		{
			ReadOnlyCollection<string> genericAllowedListValues = SPFarm.Local.GetGenericAllowedListValues(SPFarm.AllowIframeAppAuthorizePageDomainsListName);
			if (genericAllowedListValues == null)
			{
				genericAllowedListValues = SPFarm.Local.GetGenericAllowedListValues("AllowIframeAppAuthorizePageDomains2");
			}
			if (genericAllowedListValues != null)
			{
				foreach (string item in genericAllowedListValues)
				{
					text = text + " " + item;
				}
				((Control)(object)this).Context.Response.AddHeader("Content-Security-Policy", "frame-ancestors " + text + ";");
			}
		}
		((Control)(object)this).Context.Response.AddHeader("X-FRAME-OPTIONS", "DENY");
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (!((Page)(object)this).IsPostBack && ConsentUISection.Visible)
		{
			if (BtnAllow.Enabled)
			{
				BtnAllow.Focus();
			}
			else
			{
				BtnDeny.Focus();
			}
		}
	}

	internal SPAppPrincipalInfo LookupAppInfo(string appId)
	{
		SPMarketplaceAppPrincipalManager manager = SPMarketplaceAppPrincipalManager.GetManager(((UnsecuredLayoutsPageBase)this).Web);
		SPAppPrincipalIdentifier val = SPAppPrincipalIdentifier.Create(appId, FallbackAppPrincipalIdentityProvider, SPServiceContext.GetContext(((UnsecuredLayoutsPageBase)this).Web.Site));
		return manager.LookupAppPrincipalOrLookupFromMarketplace(val);
	}

	internal static SPAppPrincipalInfo LookupAppInfoFromMarketplace(string appId, SPWeb web, SPAppPrincipalIdentityProvider fallbackAppPrincipalIdentityProvider)
	{
		SPMarketplaceAppPrincipalManager manager = SPMarketplaceAppPrincipalManager.GetManager(web);
		SPAppPrincipalIdentifier val = SPAppPrincipalIdentifier.Create(appId, fallbackAppPrincipalIdentityProvider, SPServiceContext.Current);
		return manager.LookupAppPrincipalFromMarketplace(val);
	}

	internal IEnumerable<SPAppPrincipalCredentialReference> LookupAppCredentialInfo(SPAppPrincipalInfo appPrincipalInfo)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		SPAppPrincipal val = appPrincipalInfo.ToAppPrincipal(SPServiceContext.GetContext(((UnsecuredLayoutsPageBase)this).Web.Site));
		SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(((UnsecuredLayoutsPageBase)this).Web);
		if ((int)val.IdentityProvider.IdentityProviderType == 1 && !appPrincipalInfo.IsInternalDirectoryOnlyApp)
		{
			return manager.GetAppPrincipalCredentials(val);
		}
		return Enumerable.Empty<SPAppPrincipalCredentialReference>();
	}

	protected void CustValAppUri_ServerValidate(object sender, ServerValidateEventArgs args)
	{
		AppRegEditNewPage.ValidateAppUri(args);
	}

	protected void CustValAppEndpointAuthority_ServerValidate(object sender, ServerValidateEventArgs args)
	{
		if (args.Value.IndexOf("://", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			args.IsValid = false;
		}
	}

	internal SPAppMetadataDetail GetMetaData(string billingMarket, string contentMarket, int appCatalog, string appCatalogId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		SPAppMetadataDetail result = null;
		if (appCatalog == 0)
		{
			OfficeProxy.GetAppDetails(billingMarket, contentMarket, appCatalogId, ref result);
		}
		else
		{
			SPCorporateCatalogUtils val = new SPCorporateCatalogUtils();
			SPCorporateCatalogAccessorBase corporateCatalog = val.GetCorporateCatalog((SPAppMetadataCatalogType)appCatalog, SPContext.Current.Web);
			try
			{
				result = corporateCatalog.GetAppDetails(appCatalogId);
			}
			finally
			{
				((IDisposable)corporateCatalog)?.Dispose();
			}
		}
		return result;
	}

	protected void GetQueryParams(out string appInstanceId, out string appCatalogId, out int? appCatalog, out string contentMarket, out string billingMarket)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		appInstanceId = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "AppInstanceId");
		appCatalogId = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "appcatalogid");
		appCatalog = 0;
		contentMarket = null;
		billingMarket = null;
		if (!string.IsNullOrEmpty(appCatalogId))
		{
			appCatalog = SPRequestParameterUtility.TryGetValue<int?>(((Page)(object)this).Request, "catalog");
			if (!appCatalog.HasValue)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidQueryString", new object[1] { "catalog" }));
			}
			contentMarket = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "cm");
			billingMarket = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "bm");
		}
	}

	private static bool DeleteAppPrincipal(SPAppPrincipalManager appPrincipalManager, SPAppPrincipal appPrincipal)
	{
		bool result = false;
		try
		{
			try
			{
				appPrincipalManager.DeleteAppPrincipal(appPrincipal);
				result = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(25446598u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppManagement, (ULSTraceLevel)50, "Exception from BEC occurred, trying to delete from internal store only.  Err: {0}", new object[1] { ex });
				appPrincipalManager.DeleteFromInternalDirectory(appPrincipal.IdentityProvider, appPrincipal.NameIdentifier);
				result = true;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(25446599u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppManagement, (ULSTraceLevel)10, "Exception occurred while deleting the existing app principal.  Err: {0}", new object[1] { ex2 });
		}
		return result;
	}

	protected void BtnLookup_Click(object sender, EventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		ResetRegisterMessage();
		if (string.IsNullOrEmpty(TxtAppId.Text.Trim()))
		{
			return;
		}
		string text = TxtAppId.Text.Trim();
		SPAppPrincipalIdentifier val = SPAppPrincipalIdentifier.Create(text, SPAppPrincipalIdentityProvider.External, SPServiceContext.Current);
		SPAppPrincipal val2 = null;
		bool flag = false;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatRemoveAppPrincipal))
		{
			SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(SPServiceContext.Current);
			val2 = manager.LookupAppPrincipal(val);
			if (val2 != null)
			{
				SPAppPrincipalInfo val3 = LookupAppInfoFromMarketplace(text, ((UnsecuredLayoutsPageBase)this).Web, FallbackAppPrincipalIdentityProvider);
				if (val3 != null && val3.Title != val2.AppPrincipalInfo.Title)
				{
					ULS.SendTraceTag(24940555u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppManagement, (ULSTraceLevel)50, "Titles do not match, deleting app principals");
					flag = DeleteAppPrincipal(manager, val2);
				}
			}
		}
		if (flag)
		{
			val2 = SPMarketplaceAppPrincipalManager.GetManager(((UnsecuredLayoutsPageBase)this).Web).CreateUsingMarketplaceData(val, (SPAppPrincipalManager)null);
		}
		else if (val2 == null)
		{
			val2 = SPMarketplaceAppPrincipalManager.GetManager(((UnsecuredLayoutsPageBase)this).Web).LookupAppPrincipalOrCreateUsingMarketplaceData(val);
		}
		SPAppPrincipalInfo val4 = ((val2 == null) ? null : val2.AppPrincipalInfo);
		if (val4 != null)
		{
			TxtTitle.Text = val4.Title;
			TxtRedirectUrl.Text = ((val4.RedirectUrl == null) ? string.Empty : val4.RedirectUrl.ToString());
			TxtRealm.Text = val4.GetCommaSeparatedEndpointAuthorities();
			if (SPGlobal.IsSPO && DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AppAuthBackfillApplicationObject, ((UnsecuredLayoutsPageBase)this).Web))
			{
				BtnRegister.Visible = true;
			}
		}
		else
		{
			TxtTitle.Text = string.Empty;
			TxtRedirectUrl.Text = string.Empty;
			TxtRealm.Text = string.Empty;
			BtnRegister.Visible = false;
		}
	}

	protected void BtnCreate_Click(object sender, EventArgs e)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (((Page)(object)this).IsValid)
		{
			if (!SPUtility.ValidateFormDigest())
			{
				throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
			}
			ConsentUIAppId = TxtAppId.Text.Trim();
			ConsentUIAppTitle = TxtTitle.Text.Trim();
			ConsentUIAppPermXml = TxtPerm.Text.Trim();
			ConsentUIAppRedirectUrl = TxtRedirectUrl.Text.Trim();
			ConsentUIAppRealm = TxtRealm.Text.Trim();
			if (!string.IsNullOrEmpty(ConsentUIAppPermXml))
			{
				SPAppPermissionRequestXmlAppInfo val = SPAppPermissionProvider.ValidateAppPermissionRequestsAndExtractAppInfo(ConsentUIAppPermXml);
				ConsentUIAllowAppOnlyPolicy = val.AllowAppOnlyPolicy;
			}
			else
			{
				ConsentUIAllowAppOnlyPolicy = false;
			}
			ConsentUI.Controls.Clear();
			CreateConsentUI(ConsentUI);
			UpdatePageTitleUsingAppTitle();
			DisplayRawInput = false;
			RawInputSection.Visible = false;
			ConsentUISection.Visible = true;
		}
	}

	protected void BtnRegister_Click(object sender, EventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		if (!SPGlobal.IsSPO || !DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AppAuthBackfillApplicationObject, ((UnsecuredLayoutsPageBase)this).Web))
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Backfill_FeatureNotEnabled", new object[0]));
		}
		ResetRegisterMessage();
		try
		{
			ULS.SendTraceTag(7438880u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Calling BackfillApplication for app id: {0}", new object[1] { TxtAppId.Text.Trim() });
			SPAppProvider.Local.CreateApplicationObject(TxtAppId.Text.Trim());
			RegisterSuccess.Visible = true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7438881u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "Encountered exception during BackfillApplication. Error details: {0}", new object[1] { ex });
			string text = "";
			if (ex.Data.Contains("ErrorType"))
			{
				text = SPResource.GetString(CultureInfo.CurrentUICulture, "Backfill_" + (string)ex.Data["ErrorType"], new object[0]);
			}
			if (string.IsNullOrEmpty(text))
			{
				if (ex.Data.Contains("ErrorType"))
				{
					ULS.SendTraceTag(7438882u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Encountered unmapped error code '{0}' during BackfillApplication", new object[1] { (string)ex.Data["ErrorType"] });
				}
				text = SPResource.GetString(CultureInfo.CurrentUICulture, "Backfill_Error", new object[0]);
			}
			RegisterError.InnerHtml = text;
			RegisterError.Visible = true;
		}
	}

	private void ResetRegisterMessage()
	{
		RegisterSuccess.Visible = false;
		RegisterError.Visible = false;
	}

	protected string GrantAppAccess()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Invalid comparison between Unknown and I4
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatFixTenantAdminElevation) || RightsCheckPassed)
		{
			AppRegistrationAdmin val = new AppRegistrationAdmin(((UnsecuredLayoutsPageBase)this).Web);
			if (AppRegistrationAdmin.IsAppIdDisabled(ConsentUIAppId))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyKilledApp", new object[0]));
			}
			SPAppPrincipalInfo val2 = null;
			if (!string.IsNullOrEmpty(ExistingAppId))
			{
				val2 = LookupExistingAppPrincipal(val, ExistingAppId, ((UnsecuredLayoutsPageBase)this).Web, FallbackAppPrincipalIdentityProvider);
			}
			else
			{
				AppPrincipalDefinition val3 = default(AppPrincipalDefinition);
				((AppPrincipalDefinition)(ref val3)).AppId = ConsentUIAppId;
				((AppPrincipalDefinition)(ref val3)).Title = ConsentUIAppTitle;
				((AppPrincipalDefinition)(ref val3)).AppRealm = ConsentUIAppRealm;
				((AppPrincipalDefinition)(ref val3)).AppRedirectUrl = ConsentUIAppRedirectUrl;
				((AppPrincipalDefinition)(ref val3)).InternalApp = NeedCreateInternalApp;
				((AppPrincipalDefinition)(ref val3)).AppSecret = ConsentUIAppSecret;
				((AppPrincipalDefinition)(ref val3)).AutoDeployedApp = NeedCreateAutoDeployedApp;
				AppPrincipalDefinition val4 = val3;
				val2 = AppPrincipalHelper.GetAppPrincipalInfo(val4, ((UnsecuredLayoutsPageBase)this).Web, val, NeedCreateApp);
			}
			if (ConsentUIAllowAppOnlyPolicy)
			{
				AppPrincipalHelper.UpdateAppOnlyPolicy(val2, ((UnsecuredLayoutsPageBase)this).Web, ProductId, FullPermissionXml);
			}
			SPAppPrincipal val5 = val2.ToAppPrincipal(SPServiceContext.Current);
			if (Providers != null)
			{
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatALMChangesForLegacyApps))
				{
					AppPrincipalHelper.GrantPermissionToProviders((IEnumerable<SPAppPermissionProvider>)Providers, val5, val, true);
				}
				else
				{
					GrantPermissionToProviders(Providers, val5, val);
				}
			}
			SPAppPrincipalIdentityProvider identityProvider = val5.IdentityProvider;
			if (SPGlobal.IsSPO && (int)identityProvider.IdentityProviderType == 1 && DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AppAuthBackfillApplicationObject, ((UnsecuredLayoutsPageBase)this).Web))
			{
				CreateApplicationObjectForExistingServicePrincipal(val5);
			}
			return val2.Name;
		}
		ULS.SendTraceTag(24749068u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "App access not granted because rights check failed");
		return string.Empty;
	}

	private static SPAppPrincipalInfo LookupExistingAppPrincipal(AppRegistrationAdmin appRegistration, string appId, SPWeb web, SPAppPrincipalIdentityProvider fallbackAppPrincipalIdentityProvider)
	{
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		SPAppPrincipalInfo val = ((AppRegistration)appRegistration).GetAppInfo(appId, false);
		SPAppPrincipal val2 = null;
		bool flag = false;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatRemoveAppPrincipal) && val != null)
		{
			SPAppPrincipalInfo val3 = LookupAppInfoFromMarketplace(appId, web, fallbackAppPrincipalIdentityProvider);
			if (val3 != null && val.Title != val3.Title)
			{
				val2 = val.ToAppPrincipal(SPServiceContext.Current);
				if (val2 != null)
				{
					ULS.SendTraceTag(24940556u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppManagement, (ULSTraceLevel)50, "Titles do not match, deleting app principals");
					flag = DeleteAppPrincipal(SPAppPrincipalManager.GetManager(SPServiceContext.Current), val2);
				}
			}
		}
		if (flag || val == null)
		{
			SPAppPrincipalIdentifier val4 = SPAppPrincipalIdentifier.Create(appId, fallbackAppPrincipalIdentityProvider, SPServiceContext.Current);
			val2 = ((!flag) ? SPMarketplaceAppPrincipalManager.GetManager(web).LookupAppPrincipalOrCreateUsingMarketplaceData(val4) : SPMarketplaceAppPrincipalManager.GetManager(web).CreateUsingMarketplaceData(val4, (SPAppPrincipalManager)null));
			if (val2 != null)
			{
				val = val2.AppPrincipalInfo;
			}
		}
		if (val == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AzureAccessControlApplicationIdentifierNotExists", new object[1] { appId }));
		}
		return val;
	}

	private static void GrantPermissionToProviders(IEnumerable<SPAppPermissionProvider> providers, SPAppPrincipal appPrincipal, AppRegistrationAdmin appReg)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		SPAppPrincipalInfo appPrincipalInfo = appPrincipal.AppPrincipalInfo;
		foreach (SPAppPermissionProvider provider in providers)
		{
			provider.PermissionRequestContext.AppId = appPrincipalInfo.Name;
			provider.PermissionRequestContext.AppPrincipal = appPrincipal;
			provider.PermissionRequestContext.OnPermissionGranting(s_EmptyAppPermissionArgs);
		}
		foreach (SPAppPermissionProvider provider2 in providers)
		{
			provider2.PermissionRequestContext.OnPermissionGrant(s_EmptyAppPermissionArgs);
		}
		foreach (SPAppPermissionProvider provider3 in providers)
		{
			if (provider3.PermissionRequestContext.GetTenantScopedPermissions() != null)
			{
				SPAppPrincipalTenantPermissionInfo val = new SPAppPrincipalTenantPermissionInfo(appPrincipalInfo, ((object)provider3).GetType().GUID);
				val.Perm = provider3.PermissionRequestContext.GetTenantScopedPermissions();
				appReg.PutAppPermission(val);
			}
		}
	}

	private static void CreateApplicationObjectForExistingServicePrincipal(SPAppPrincipal appPrincipal)
	{
		try
		{
			string clientIdFromAppPrincipalEncodedClaim = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(appPrincipal.EncodedNameIdentifier);
			ULS.SendTraceTag(7438883u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Calling LinkServicePrincipal for app id: {0}", new object[1] { clientIdFromAppPrincipalEncodedClaim });
			SPAppProvider.Local.LinkServicePrincipalToDevTenant(appPrincipal);
			ULS.SendTraceTag(7438912u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Successfully called LinkServicePrincipal for app id: {0}", new object[1] { clientIdFromAppPrincipalEncodedClaim });
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7438913u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "Encountered exception during LinkServicePrincipal. Error details: {0}", new object[1] { ex });
			string text;
			if (ex.Data.Contains("ErrorType"))
			{
				if ((string)ex.Data["ErrorType"] != "Request_NoApplicationAssociated")
				{
					ULS.SendTraceTag(7438914u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Encountered unmapped error code '{0}' during LinkServicePrincipal.", new object[1] { (string)ex.Data["ErrorType"] });
					text = SPResource.GetString(CultureInfo.CurrentUICulture, "LinkServicePrincipal_Error", new object[0]);
				}
				else
				{
					text = SPResource.GetString(CultureInfo.CurrentUICulture, "LinkServicePrincipal_" + (string)ex.Data["ErrorType"], new object[0]);
				}
			}
			else
			{
				text = SPResource.GetString(CultureInfo.CurrentUICulture, "LinkServicePrincipal_Error", new object[0]);
			}
			ULS.SendTraceTag(7438916u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, text);
		}
	}

	private ReadOnlyCollection<SPAppPermissionProvider> CreateProviders(out XElement xePermissionRequests)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		xePermissionRequests = SPAppPermissionProvider.CreatePermissionsXElement(ConsentUIAppPermXml);
		ReadOnlyCollection<SPAppPermissionProvider> readOnlyCollection = SPAppPermissionProvider.CreateProviders();
		foreach (SPAppPermissionProvider item in readOnlyCollection)
		{
			SPAppPermissionRequestContext val = new SPAppPermissionRequestContext();
			val.AppId = ConsentUIAppId;
			val.PermissionRequestXml = xePermissionRequests;
			item.PermissionRequestContext = val;
		}
		return readOnlyCollection;
	}

	private void UpdatePageTitleUsingAppTitle()
	{
		string resourceString = ((UnsecuredLayoutsPageBase)this).GetResourceString("appinv_doyoutrust", new object[0]);
		HtmlEncodedPageTitle = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, resourceString, new object[1] { ConsentUIAppTitle }));
	}

	private void CreateConsentUI(Control container)
	{
		LabelAppTitle.Text = SPHttpUtility.HtmlEncode(ConsentUIAppTitle);
		Control control = null;
		if (!string.IsNullOrEmpty(ConsentUIAppId) && !string.IsNullOrEmpty(ConsentUIAppPermXml))
		{
			SPAppPermissionProvider.ValidateAppPermissionRequestsAndExtractAppInfo(ConsentUIAppPermXml);
			XElement xePermissionRequests = default(XElement);
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatALMChangesForLegacyApps))
			{
				Providers = AppPrincipalHelper.CreateProviders(ConsentUIAppId, ConsentUIAppPermXml, false, ref xePermissionRequests);
			}
			else
			{
				Providers = CreateProviders(out xePermissionRequests);
			}
			control = new PlaceHolder();
			bool flag = false;
			string appInstanceId = null;
			Guid result = Guid.Empty;
			string billingMarket = "";
			string contentMarket = "";
			int? appCatalog = 0;
			string appCatalogId = null;
			GetQueryParams(out appInstanceId, out appCatalogId, out appCatalog, out contentMarket, out billingMarket);
			SPAppMetadataDetail val = null;
			if (!string.IsNullOrEmpty(appCatalogId))
			{
				val = GetMetaData(billingMarket, contentMarket, appCatalog.Value, appCatalogId);
			}
			if (val != null)
			{
				ProductId = val.ProductId;
			}
			else if (!string.IsNullOrEmpty(appInstanceId) && Guid.TryParse(appInstanceId, out result))
			{
				SPAppInstance appInstance = SPAppCatalog.GetAppInstance(((UnsecuredLayoutsPageBase)this).Web, result);
				if (appInstance != null)
				{
					ProductId = appInstance.App.ProductId;
				}
			}
			string text = default(string);
			if (!SPAppPermissionProvider.GetCheckRequiredRightsResult(((UnsecuredLayoutsPageBase)this).Web, xePermissionRequests, ProductId, FullPermissionXml, ref flag, ref text))
			{
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatFixTenantAdminElevation))
				{
					RightsCheckPassed = false;
					ULS.SendTraceTag(24749069u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Do not have required rights.  Setting RightsCheckPassed = false");
				}
				if (flag && val != null)
				{
					val.BasicDetails.NeedsTenantAdminInstallationApproval = true;
				}
				control.Controls.Add(new LiteralControl("<div class='ms-error'>" + SPHttpUtility.HtmlEncode(text) + "</div><div>&#160;</div>"));
				BtnAllow.Enabled = false;
			}
			foreach (SPAppPermissionProvider provider in Providers)
			{
				Control control2 = provider.CreateControl(provider.PermissionRequestContext);
				if (control2 != null)
				{
					control.Controls.Add(new LiteralControl("\r\n<div>\r\n"));
					control.Controls.Add(control2);
					control.Controls.Add(new LiteralControl("\r\n</div>\r\n"));
				}
			}
		}
		if (control != null)
		{
			container.Controls.Add(control);
		}
		bool flag2 = false;
		if (!string.IsNullOrWhiteSpace(ConsentUIEulaUrl))
		{
			HtmlAnchor htmlAnchor = new HtmlAnchor();
			htmlAnchor.HRef = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(ConsentUIEulaUrl, true));
			htmlAnchor.InnerText = SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppEulaLinkLabel", new object[1] { ConsentUIAppPublisher });
			htmlAnchor.Target = "_blank";
			container.Controls.Add(htmlAnchor);
			flag2 = true;
		}
		if (!string.IsNullOrWhiteSpace(ConsentUIPrivacyUrl))
		{
			if (flag2)
			{
				container.Controls.Add(new HtmlGenericControl("br"));
			}
			HtmlAnchor htmlAnchor2 = new HtmlAnchor();
			htmlAnchor2.HRef = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(ConsentUIPrivacyUrl, true));
			htmlAnchor2.InnerText = SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppPrivacyLinkLabel", new object[1] { ConsentUIAppPublisher });
			htmlAnchor2.Target = "_blank";
			container.Controls.Add(htmlAnchor2);
		}
		if (string.IsNullOrWhiteSpace(ConsentUIAppIconUrl))
		{
			ImgAppIcon.Visible = false;
			ImgGenericAppIcon.Visible = true;
		}
		else
		{
			ImgAppIcon.ImageUrl = SPHttpUtility.UrlPathEncode(ConsentUIAppIconUrl, true);
			ImgAppIcon.Visible = true;
			ImgGenericAppIcon.Visible = false;
		}
		if (IsAppIdRevoked)
		{
			UnsafeAppLabel.Visible = true;
			UnsafeAppLabel.Text = SPHttpUtility.HtmlEncode(SPResource.GetString(CultureInfo.CurrentUICulture, "OfficeProxyKilledApp", new object[0]));
			BtnAllow.Enabled = false;
		}
	}
}
