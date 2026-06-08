using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AppInvPage : AppAuthorizePageBase
{
	protected PlaceHolder PlaceHolderRetrust;

	protected PlaceHolder PanelLocaleOptions;

	protected DropDownList DdlInstallationLocale;

	private string ReturnPage
	{
		get
		{
			string text = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "ret");
			if (!string.IsNullOrWhiteSpace(text))
			{
				text = HttpUtility.UrlDecode(text);
			}
			return text;
		}
	}

	private string AppInstanceId
	{
		get
		{
			object obj = ((Control)(object)this).ViewState["AppInstanceId"];
			return (string)obj;
		}
		set
		{
			((Control)(object)this).ViewState["AppInstanceId"] = value;
		}
	}

	private bool IsRetrustOperation
	{
		get
		{
			if (SPRequestParameterUtility.QueryStringEquals(((Page)(object)this).Request, "Manage", "1", StringComparison.OrdinalIgnoreCase))
			{
				return !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "AppInstanceId"));
			}
			return false;
		}
	}

	private bool IsInfoOnly => SPRequestParameterUtility.QueryStringEquals(((Page)(object)this).Request, "InfoOnly", "1", StringComparison.OrdinalIgnoreCase);

	private bool ReturnInstallationOptions => SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "ShowLocaleDropdown") != null;

	private bool ShowLocaleDropdown
	{
		get
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)(object)this).Request, "ShowLocaleDropdown");
			return value == "1";
		}
	}

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)(((LayoutsPageBase)this).RightsRequired | 0x2000000);

	protected override void OnLoad(EventArgs e)
	{
		if (!((Page)(object)this).IsPostBack)
		{
			string appInstanceId = null;
			string billingMarket = null;
			string contentMarket = null;
			int? appCatalog = 0;
			string appCatalogId = null;
			GetQueryParams(out appInstanceId, out appCatalogId, out appCatalog, out contentMarket, out billingMarket);
			if (!string.IsNullOrEmpty(appCatalogId))
			{
				SetControlStateUsingAppCatalogId(appInstanceId, billingMarket, contentMarket, appCatalog.Value, appCatalogId);
			}
			else if (!string.IsNullOrEmpty(appInstanceId))
			{
				SetControlStateUsingAppInstanceId(appInstanceId);
			}
		}
		base.OnLoad(e);
		if (!IsInfoOnly && !IsRetrustOperation)
		{
			return;
		}
		string resourceString = ((UnsecuredLayoutsPageBase)this).GetResourceString("appinv_appusesfollowingpermissions", new object[0]);
		base.HtmlEncodedPageTitle = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.InvariantCulture, resourceString, new object[1] { base.ConsentUIAppTitle }));
		BtnAllow.Visible = false;
		BtnDeny.Visible = false;
		if (IsRetrustOperation)
		{
			if (!base.IsAppIdRevoked)
			{
				PlaceHolderRetrust.Visible = true;
			}
			BtnOk.Visible = true;
		}
	}

	private void SetControlStateUsingAppCatalogId(string instanceId, string billingMarket, string contentMarket, int appCatalog, string appCatalogId)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Expected O, but got Unknown
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		ValidateAppCatalog(appCatalog, appCatalogId);
		SPAppMetadataDetail metaData = GetMetaData(billingMarket, contentMarket, appCatalog, appCatalogId);
		if (metaData == null)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidQueryString", new object[1] { "appcatalogid" }));
		}
		string text = metaData.BasicDetails.ThumbnailUrl;
		if (!string.IsNullOrEmpty(text) && appCatalog == 0 && text.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
		{
			text = "https://" + text.Substring("http://".Length);
		}
		string text2 = metaData.BasicDetails.PermissionsXML;
		if (string.IsNullOrWhiteSpace(text2))
		{
			text2 = SPAppPermissionProvider.EmptyPermissionRequestXml;
		}
		if (ShowLocaleDropdown)
		{
			PanelLocaleOptions.Visible = true;
			PopulateInstallLocaleList(metaData.BasicDetails.SupportedLocales);
		}
		SPAppPermissionRequestXmlAppInfo val = SPAppPermissionProvider.ValidateAppPermissionRequestsAndExtractAppInfo(text2);
		string text3 = val.AppPrincipal;
		SPAppPrincipalInfo val2 = null;
		bool flag = false;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatRemoveAppPrincipal) && !string.IsNullOrEmpty(text3))
		{
			val2 = AppAuthorizePageBase.LookupAppInfoFromMarketplace(text3, ((UnsecuredLayoutsPageBase)this).Web, FallbackAppPrincipalIdentityProvider);
			if (val2 == null)
			{
				ULS.SendTraceTag(24940557u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppManagement, (ULSTraceLevel)50, "The app principal for app instance {0} does not exists in the Marketplace", new object[1] { text3 });
			}
			else
			{
				base.ConsentUIAppTitle = val2.Title;
				flag = true;
			}
		}
		if (string.IsNullOrEmpty(instanceId) && string.IsNullOrEmpty(text3))
		{
			base.ExistingAppId = null;
			base.NeedCreateApp = true;
			base.NeedCreateInternalApp = val.InternalAppPrincipal;
			base.NeedCreateAutoDeployedApp = val.AutoDeployed;
			base.ConsentUIAppId = Guid.NewGuid().ToString("D");
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatRemoveAppPrincipal) || !flag)
			{
				base.ConsentUIAppTitle = metaData.BasicDetails.Title;
			}
			if (val.EndpointAuthorities.Count == 0 && !val.InternalAppPrincipal)
			{
				base.ConsentUIAppRealm = base.ConsentUIAppId;
			}
			else
			{
				base.ConsentUIAppRealm = SPAppPrincipalInfo.GetCommaSeparatedEndpointAuthorities((IList<string>)val.EndpointAuthorities);
			}
			if (!string.IsNullOrEmpty(val.RedirectUrl))
			{
				base.ConsentUIAppRedirectUrl = val.RedirectUrl;
			}
			if (!string.IsNullOrEmpty(val.AppSecret))
			{
				base.ConsentUIAppSecret = val.AppSecret;
			}
		}
		else
		{
			base.NeedCreateApp = false;
			if (string.IsNullOrEmpty(instanceId))
			{
				val2 = LookupAppInfo(text3);
				if (val2 == null)
				{
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AzureAccessControlApplicationIdentifierNotExists", new object[1] { text3 }));
				}
			}
			else
			{
				AppRegistration val3 = new AppRegistration(SPServiceContext.Current);
				SPAppInstance appInstanceById = ((UnsecuredLayoutsPageBase)this).Web.GetAppInstanceById(new Guid(instanceId));
				text3 = appInstanceById.AppPrincipalId;
				val2 = val3.GetAppInfo(text3);
			}
			base.ExistingAppId = text3;
			base.ConsentUIAppId = val2.Name;
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatRemoveAppPrincipal) || !flag)
			{
				base.ConsentUIAppTitle = val2.Title;
			}
			base.ConsentUIAppRealm = val2.GetCommaSeparatedEndpointAuthorities();
			base.ConsentUIAppRedirectUrl = ((val2.RedirectUrl == null) ? string.Empty : val2.RedirectUrl.ToString());
			if (appCatalog == 1)
			{
				PopulateCredentailExpirationWarning(val2);
			}
		}
		base.ConsentUIAllowAppOnlyPolicy = val.AllowAppOnlyPolicy;
		base.ConsentUIAppPermXml = text2;
		base.ConsentUIEulaUrl = metaData.eulaUrl;
		base.ConsentUIPrivacyUrl = metaData.PrivacyUrl;
		base.ConsentUIAppPublisher = metaData.BasicDetails.Publisher;
		base.ConsentUIAppIconUrl = text;
		base.DisplayRawInput = false;
	}

	private void SetControlStateUsingAppInstanceId(string appInstanceId)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Invalid comparison between Unknown and I4
		AppRegistration val = new AppRegistration(SPServiceContext.Current);
		SPAppInstance appInstanceById = ((UnsecuredLayoutsPageBase)this).Web.GetAppInstanceById(new Guid(appInstanceId));
		base.ExistingAppId = appInstanceById.AppPrincipalId;
		base.NeedCreateApp = false;
		base.ConsentUIAppId = appInstanceById.AppPrincipalId;
		SPAppPrincipalInfo appInfo = val.GetAppInfo(appInstanceById.AppPrincipalId, false);
		if (appInfo == null)
		{
			ULS.SendTraceTag(2185058u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppManagement, (ULSTraceLevel)20, "The app principal {0} for app instance {1} does not exists in the AppManagement shared service. Need to recreate it in the AppManagement service.", new object[2] { appInstanceById.AppPrincipalId, appInstanceById.Id });
			RecreateAppPrincipalInAppManagementService(appInstanceById);
			ULS.SendTraceTag(2185059u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppManagement, (ULSTraceLevel)50, "The app principal {0} for app instance {1} is recreated. Look it up again.", new object[2] { appInstanceById.AppPrincipalId, appInstanceById.Id });
			appInfo = val.GetAppInfo(appInstanceById.AppPrincipalId);
		}
		base.ConsentUIAppTitle = appInfo.Title;
		base.ConsentUIAppRealm = appInfo.GetCommaSeparatedEndpointAuthorities();
		base.ConsentUIAppRedirectUrl = ((appInfo.RedirectUrl == null) ? string.Empty : appInfo.RedirectUrl.ToString());
		SPAppManifest appManifest = appInstanceById.App.GetAppManifest(((UnsecuredLayoutsPageBase)this).Web);
		XElement appPermissionRequests = appManifest.AppPermissionRequests;
		base.ConsentUIAppPermXml = RebuildAppPermissionRequests(appPermissionRequests);
		base.ConsentUIAppPrincipalXml = appManifest.AppPrincipal.ToString();
		if (appPermissionRequests != null && appPermissionRequests.Attribute("AllowAppOnlyPolicy") != null)
		{
			base.ConsentUIAllowAppOnlyPolicy = XmlConvert.ToBoolean(appPermissionRequests.Attribute("AllowAppOnlyPolicy").Value);
		}
		AppInstanceId = appInstanceId;
		base.ConsentUIAppIconUrl = SPAppUtils.GetIconUrlForUI(appInstanceById, (ISPCorporateCatalogAccessor)null, ((UnsecuredLayoutsPageBase)this).Web);
		base.DisplayRawInput = false;
		if ((int)appInstanceById.App.Source == 2)
		{
			PopulateCredentailExpirationWarning(appInfo);
		}
	}

	private void RecreateAppPrincipalInAppManagementService(SPAppInstance appInstance)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		if (appInstance == null)
		{
			throw new ArgumentNullException("appInstance");
		}
		string clientIdFromAppPrincipalEncodedClaim = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(appInstance.AppPrincipalId);
		SPAppPrincipalManager manager = SPAppPrincipalManager.GetManager(((UnsecuredLayoutsPageBase)this).Web);
		SPAppPrincipalIdentityProvider identityProviderForEncodedAppIdentifier = SPAppPrincipalInfo.GetIdentityProviderForEncodedAppIdentifier(appInstance.AppPrincipalId);
		if (SPAppPrincipalIdentityProvider.Internal == identityProviderForEncodedAppIdentifier)
		{
			ULS.SendTraceTag(2185088u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppManagement, (ULSTraceLevel)50, "Recreating internal app principal {0} for app instance {1}.", new object[2] { clientIdFromAppPrincipalEncodedClaim, appInstance.Id });
			string title = appInstance.Title;
			SPAppManifest appManifest = appInstance.App.GetAppManifest(((UnsecuredLayoutsPageBase)this).Web);
			SPAppPermissionRequestXmlAppInfo val = SPAppPermissionProvider.ParseAppPermissionRequestXmlAppInfo(appManifest.AppPermissionRequests, appManifest.AppPrincipal);
			SPInternalAppPrincipalCreationParameters val2 = new SPInternalAppPrincipalCreationParameters(clientIdFromAppPrincipalEncodedClaim, title);
			if (val.EndpointAuthorities.Count > 0)
			{
				val2.ApplicationEndpointAuthorities.AddRange(val.EndpointAuthorities);
			}
			if (!string.IsNullOrEmpty(val.RedirectUrl))
			{
				val2.RedirectAddresses.Add(new Uri(val.RedirectUrl, UriKind.Absolute));
			}
			manager.CreateAppPrincipal(val2);
			ULS.SendTraceTag(2185089u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppManagement, (ULSTraceLevel)50, "Created internal app principal {0} for app instance {1}.", new object[2] { clientIdFromAppPrincipalEncodedClaim, appInstance.Id });
		}
		else
		{
			ULS.SendTraceTag(2185090u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppManagement, (ULSTraceLevel)50, "Looking up external app principal {0} for app instance {1}.", new object[2] { clientIdFromAppPrincipalEncodedClaim, appInstance.Id });
			SPAppPrincipal val3 = manager.LookupAppPrincipal(SPAppPrincipalIdentityProvider.External, SPAppPrincipalName.CreateFromAppPrincipalIdentifier(clientIdFromAppPrincipalEncodedClaim));
			if (val3 == null)
			{
				ULS.SendTraceTag(2185091u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppManagement, (ULSTraceLevel)20, "The app principal {0} for app instance {1} does not exists in the application directory.", new object[2] { appInstance.AppPrincipalId, appInstance.Id });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppNotExists", new object[1] { clientIdFromAppPrincipalEncodedClaim }));
			}
		}
	}

	private string RebuildAppPermissionRequests(XElement xeAppPermissionRequests)
	{
		if (xeAppPermissionRequests != null)
		{
			if (xeAppPermissionRequests != null)
			{
				XDocument xDocument = new XDocument();
				XElement xElement = new XElement("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPermissionRequests");
				if (xeAppPermissionRequests.Attribute("AllowAppOnlyPolicy") != null)
				{
					xElement.Add(xeAppPermissionRequests.Attribute("AllowAppOnlyPolicy"));
				}
				foreach (XElement item in xeAppPermissionRequests.Elements())
				{
					xElement.Add(item);
				}
				xDocument.Add(xElement);
				return GetPermissionXmlAsString(xDocument);
			}
		}
		XDocument xDocument2 = new XDocument();
		XElement content = new XElement("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPermissionRequests");
		xDocument2.Add(content);
		return GetPermissionXmlAsString(xDocument2);
	}

	private string GetPermissionXmlAsString(XDocument xdoc)
	{
		return xdoc.ToString();
	}

	private void ValidateAppCatalog(int appCatalog, string appCatalogId)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (appCatalog != 1 && appCatalog != 0 && appCatalog != 3)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidQueryString", new object[1] { "catalog" }));
		}
		if (appCatalog == 0 && appCatalogId.Length > 16)
		{
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidQueryString", new object[1] { "appcatalogid" }));
		}
	}

	private void PopulateInstallLocaleList(ReadOnlyCollection<int> supportedLocales)
	{
		DdlInstallationLocale.Items.Clear();
		if (supportedLocales == null)
		{
			supportedLocales = new ReadOnlyCollection<int>(new List<int>());
		}
		uint[] installedLanguages = GetInstalledLanguages();
		uint num = default(uint);
		foreach (int supportedLocale in supportedLocales)
		{
			try
			{
				CultureInfo cultureInfo = CultureInfo.GetCultureInfo(supportedLocale);
				if (DdlInstallationLocale.Items.FindByValue(cultureInfo.Name) == null && SPLanguageSettings.TryDetermineLanguage(installedLanguages, new uint[1] { (uint)supportedLocale }, (LanguageDecisionOptions)1, ref num))
				{
					ListItem item = new ListItem(cultureInfo.NativeName, cultureInfo.Name);
					DdlInstallationLocale.Items.Add(item);
				}
			}
			catch (CultureNotFoundException)
			{
				ULS.SendTraceTag(3547738u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppMarketplace, (ULSTraceLevel)20, "Skip unsupported locale {0}.", new object[1] { supportedLocale });
			}
		}
		int culture = SPAppInstallationLocaleSettings.CalculateEffectiveAppInstallationLocaleLcid(((UnsecuredLayoutsPageBase)this).Web, supportedLocales);
		CultureInfo cultureInfo2 = CultureInfo.GetCultureInfo(culture);
		ListItem listItem = DdlInstallationLocale.Items.FindByValue(cultureInfo2.Name);
		if (listItem != null)
		{
			listItem.Selected = true;
		}
	}

	private uint[] GetInstalledLanguages()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		List<uint> list = new List<uint>();
		foreach (SPLanguage item in (SPBaseCollection)SPLanguageSettings.GetGlobalInstalledLanguages(((UnsecuredLayoutsPageBase)this).Site.CompatibilityLevel))
		{
			SPLanguage val = item;
			list.Add((uint)val.LCID);
		}
		return Enumerable.ToArray(list);
	}

	private void PopulateCredentailExpirationWarning(SPAppPrincipalInfo appPrincipalInfo)
	{
		try
		{
			ULS.SendTraceTag(8708949u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)100, "Fetching app secret expiration date");
			DateTime now = DateTime.UtcNow;
			IEnumerable<SPAppPrincipalCredentialReference> source = LookupAppCredentialInfo(appPrincipalInfo);
			IEnumerable<SPAppPrincipalCredentialReference> source2 = from c in source
				where now.CompareTo(c.NotBefore) >= 0
				orderby c.NotAfter descending
				select c;
			SPAppPrincipalCredentialReference val = source2.FirstOrDefault();
			if (val == null)
			{
				return;
			}
			TimeSpan timeSpan = val.NotAfter.Subtract(now);
			if (timeSpan.TotalDays < 30.0)
			{
				SecretExpirationInfoLabel.Visible = true;
				SecretExpirationInfoLabel.Text = "<p>" + SPHttpUtility.NoEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("appinv_SecretInfo", new object[1] { "<a href=\"https://go.microsoft.com/fwlink/?LinkId=613386\" target=\"_blank\">https://go.microsoft.com/fwlink/?LinkId=613386</a>" })) + "</p>";
				if (timeSpan.TotalDays < 0.0)
				{
					ULS.SendTraceTag(8708950u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)100, "App secret has expired");
					SecretExpirationLabel.Visible = true;
					SecretExpirationLabel.Text = "<p>" + SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("appinv_SecretExpired", new object[0])) + "</p>";
				}
				else
				{
					ULS.SendTraceTag(8708951u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)100, "App secret expires in {0} days", new object[1] { timeSpan.TotalDays });
					SecretExpirationLabel.Visible = true;
					SecretExpirationLabel.Text = "<p>" + SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("appinv_SecretExpiresSoon", new object[0])) + "</p>";
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8708952u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "Exception while rendering the app secret expiration: {0}", new object[1] { ex.Message });
		}
	}

	protected void BtnDeny_Click(object sender, EventArgs e)
	{
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			string s = "<script type=\"text/javascript\">window.frameElement.commonModalDialogClose(0, null);</script>";
			((Page)(object)this).Response.Clear();
			((Page)(object)this).Response.Write(s);
			((Page)(object)this).Response.End();
		}
		else
		{
			RedirectToReturnPage();
		}
	}

	protected void BtnAllow_Click(object sender, EventArgs e)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		if (!((Page)(object)this).IsValid)
		{
			return;
		}
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		string text = GrantAppAccess();
		if (!string.IsNullOrEmpty(AppInstanceId))
		{
			SPAppPrincipalPermissionsManager val = new SPAppPrincipalPermissionsManager(((UnsecuredLayoutsPageBase)this).Web);
			val.AddAppInstanceAppPrincipalToAppWeb(new Guid(AppInstanceId));
		}
		if (((UnsecuredLayoutsPageBase)this).IsDialogMode)
		{
			string format = "<script type=\"text/javascript\">window.frameElement.commonModalDialogClose(1, '{0}');</script>";
			if (ReturnInstallationOptions)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("AppIdEncodedClaim", SPHttpUtility.EcmaScriptStringLiteralEncode(text));
				if (ShowLocaleDropdown)
				{
					dictionary.Add("InstallationLocale", DdlInstallationLocale.SelectedValue);
				}
				format = string.Format(CultureInfo.InvariantCulture, format, new object[1] { Serializer.Shared.SerializeToJson((object)dictionary) });
			}
			else
			{
				format = string.Format(CultureInfo.InvariantCulture, format, new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(text) });
			}
			((Page)(object)this).Response.Clear();
			((Page)(object)this).Response.Write(format);
			((Page)(object)this).Response.End();
		}
		else
		{
			RedirectToReturnPage();
		}
	}

	private void RedirectToReturnPage()
	{
		if (!string.IsNullOrWhiteSpace(ReturnPage))
		{
			SPUtility.Redirect(ReturnPage, (SPRedirectFlags)0, ((Control)(object)this).Context);
			return;
		}
		bool flag = default(bool);
		SPTenantAdmin.IsTenantAdminSite(((UnsecuredLayoutsPageBase)this).Web.Url, ref flag);
		if (flag)
		{
			SPUtility.Redirect(((UnsecuredLayoutsPageBase)this).Web.Url, (SPRedirectFlags)0, ((Control)(object)this).Context);
		}
		else
		{
			SPUtility.Redirect("settings.aspx", (SPRedirectFlags)21, ((Control)(object)this).Context);
		}
	}
}
