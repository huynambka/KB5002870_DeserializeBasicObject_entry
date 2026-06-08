using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AllAppsPage : LayoutsPageBase
{
	protected enum AppType
	{
		None,
		List,
		App,
		Feature
	}

	protected class SPAppUIStateWrapper
	{
		private AppUIStateWrapper info;

		public SPAppUIState State => info.State;

		public string AdminMessage => info.AdminMessage;

		public string NonAdminMessage => info.NonAdminMessage;

		public string ClientActionFunction => info.ClientActionFunction;

		public bool CalloutEnabled => info.CalloutEnabled;

		public bool UninstallEnabled => info.UninstallEnabled;

		public bool Disabled => info.Disabled;

		public bool Updatable => info.Updatable;

		public bool HasErrorStyle => info.HasErrorStyle;

		public bool RetryForRemove => info.RetryForRemove;

		internal SPAppUIStateWrapper(AppUIStateWrapper state)
		{
			info = state;
		}
	}

	private static readonly Guid SPListNextWebOptOut = new Guid("52E14B6F-B1BB-4969-B89B-C4FAA56745EF");

	private static readonly Guid SPListNextSiteOptOut = new Guid("E3540C7D-6BEA-403C-A224-1A12EAFEE4C4");

	private static readonly Guid SiteHubOptOutKillSwitch = new Guid("58BA274F-4591-4CC5-B154-B80774D47C26");

	protected ClusteredSPLinkButton diidRecycleBin;

	protected ClusteredSPLinkButton diidIOSiteWorkflows;

	protected ClusteredSPLinkButton diidSiteSettings;

	protected SPBaseType spBaseType = (SPBaseType)(-1);

	protected bool bBaseTypeInited;

	protected int citemsRecycled;

	protected SPListTemplateType spListTemplate = (SPListTemplateType)(-1);

	protected SPListTemplateType spListTemplateFilter = (SPListTemplateType)(-1);

	protected bool bShowExternalDataListCountInfo;

	protected string strSpecialGrouping;

	protected string pageUrl;

	protected DateTime mostRecentTime = DateTime.MinValue;

	protected object mostRecentItem;

	protected bool appRecycleBinSupported;

	protected bool appInErrorUnInstallSupported;

	protected ArrayList rgRgs = new ArrayList();

	protected int iCategorySize = 6;

	protected ArrayList rgCustom = new ArrayList();

	protected SPListCollection spLists;

	protected SPListCollection spListsIssue;

	protected string L_szCustom_Text;

	protected string L_szWebpages_Text;

	protected ArrayList createPageTmplColl;

	protected bool bIsMWS;

	protected bool bIsCreatePage;

	protected Label LabelPageDescription;

	protected SPLinkButton diidIONewList;

	protected SPLinkButton diidIORssLink;

	private static readonly Guid MonitoredAppsUIFeatureGuid = new Guid("1b811cfe-8c78-4982-aad7-e5c112e397d1");

	protected SortedList<string, object> rgApps;

	private SPOutOfBoxAppCatalog _appCatalog;

	private List<SPAppInstance> updatableInstances;

	private SPTenantCorporateCatalogAccessor m_cca;

	private SPSiteCollectionCorporateCatalogAccessor m_sccca;

	private bool IsAjaxCommand
	{
		get
		{
			if (string.Compare(HttpContext.Current.Request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase) == 0 && SPRequestParameterUtility.QueryStringEquals(HttpContext.Current.Request, "AjaxCommand", "1", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			return false;
		}
	}

	protected override bool AllowAnonymousAccess => true;

	protected int RecycleBinItemCount => citemsRecycled;

	private SPOutOfBoxAppCatalog AppCatalog
	{
		get
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected O, but got Unknown
			if (_appCatalog == null)
			{
				_appCatalog = new SPOutOfBoxAppCatalog(((UnsecuredLayoutsPageBase)this).Web);
			}
			return _appCatalog;
		}
	}

	protected string MajorBuildVersion => 16.ToString(CultureInfo.InvariantCulture);

	protected string RecycleBinLinkText
	{
		get
		{
			string format = (string)((TemplateControl)this).GetGlobalResourceObject("wss", "allapps_recyclebin");
			return string.Format(CultureInfo.InvariantCulture, format, new object[1] { RecycleBinItemCount });
		}
	}

	protected bool RecycleBinEnabled => ((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication.RecycleBinEnabled;

	protected string CalloutIcon
	{
		get
		{
			bool isRightToLeft = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft;
			string text = "ecbbutton" + (isRightToLeft ? "rtl" : "");
			string text2 = text + ".png";
			return SPUtility.GetThemedImageUrl(SPUtility.ContextImagesRoot + text2, text);
		}
	}

	private bool DonMTSettingsLinkSoftBlock
	{
		get
		{
			if (SPUtility.IsCompatibilityLevel15Up && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DonMTSettingsLinkSoftBlock) && ((UnsecuredLayoutsPageBase)this).Web.WebTemplateId == 21)
			{
				return !((UnsecuredLayoutsPageBase)this).Web.Site.WebApplication.IsUserLicensedForEntity("MySites");
			}
			return false;
		}
	}

	protected bool UserHasAppInstallRights
	{
		get
		{
			if (!DonMTSettingsLinkSoftBlock)
			{
				if (!((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)1073741824) && !((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)2048))
				{
					if (SPAppAdministrationSecurityContext.CheckForInstallRights(((UnsecuredLayoutsPageBase)this).Web) && SPUtility.CanInstallApps())
					{
						return !((UnsecuredLayoutsPageBase)this).Web.IsAppWeb;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	protected string AddAnAppUrl
	{
		get
		{
			string text = "addanapp.aspx?Source=" + SPHttpUtility.UrlKeyValueEncode(SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web)) + "viewlsts.aspx";
			return SPUtility.GetWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web) + text;
		}
	}

	private List<SPAppInstance> UpdatableInstances
	{
		get
		{
			if (updatableInstances == null)
			{
				updatableInstances = new List<SPAppInstance>();
			}
			return updatableInstances;
		}
	}

	protected string UpdatableAppJSON
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("var g_updatableApps = [");
			bool flag = true;
			foreach (SPAppInstance updatableInstance in UpdatableInstances)
			{
				if (!flag)
				{
					stringBuilder.Append(",");
				}
				else
				{
					flag = false;
				}
				stringBuilder.Append("'");
				stringBuilder.Append(updatableInstance.Id.ToString("D"));
				stringBuilder.Append("'");
			}
			stringBuilder.Append("];");
			return stringBuilder.ToString();
		}
	}

	private SPSiteCollectionCorporateCatalogAccessor SiteCollectionCorporateCatalogAccessor
	{
		get
		{
			//IL_001c: Expected O, but got Unknown
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected O, but got Unknown
			if (m_sccca == null)
			{
				try
				{
					m_sccca = new SPSiteCollectionCorporateCatalogAccessor(((UnsecuredLayoutsPageBase)this).Web);
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					ULS.SendTraceTag(2418139u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "viewlsts.aspx:  There was an error trying to get the app details from site with id:{0}. {1}", new object[2]
					{
						((UnsecuredLayoutsPageBase)this).Web.ID,
						((object)ex2).ToString()
					});
				}
			}
			return m_sccca;
		}
	}

	private SPTenantCorporateCatalogAccessor TenantCorporateCatalogAccessor
	{
		get
		{
			//IL_001c: Expected O, but got Unknown
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected O, but got Unknown
			if (m_cca == null)
			{
				try
				{
					m_cca = new SPTenantCorporateCatalogAccessor(((UnsecuredLayoutsPageBase)this).Web);
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					ULS.SendTraceTag(20726299u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "viewlsts.aspx:  There was an error trying to get the app details from site with id:{0}. {1}", new object[2]
					{
						((UnsecuredLayoutsPageBase)this).Web.ID,
						((object)ex2).ToString()
					});
				}
			}
			return m_cca;
		}
	}

	protected string ThemedSPCommonUrl => SPUtility.GetThemedImageUrl(SPUtility.GetImagesRoot(((UnsecuredLayoutsPageBase)this).Web.Site) + "spcommon.png", "spcommon");

	protected override string MobilePageUrl => SPMobileUtility.GetApplicationPath() + SPMobileUtility.GetHomePageFileNameForVersion(SPUtility.ContextCompatibilityLevel);

	protected override bool ShouldClientRender(out string manifestName, out string scenarioName)
	{
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Invalid comparison between Unknown and I4
		manifestName = "SiteHub";
		scenarioName = "SiteHub";
		bool result = false;
		if (SPContext.Current == null || SPContext.Current.Web == null)
		{
			return false;
		}
		SPWeb web = SPContext.Current.Web;
		if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SiteHubNext))
		{
			HttpCookie httpCookie = HttpContext.Current.Request.Cookies["splnu"];
			if (httpCookie == null || httpCookie.Value != "0")
			{
				result = true;
			}
			if (!SPKillSwitch.IsActivated(SiteHubOptOutKillSwitch, "6/28/2016", "Opt out of SiteHubNext using web, site or tenant switches"))
			{
				if (web.Site != null && web.Site.Features[SPListNextSiteOptOut] != null)
				{
					ULS.SendTraceTag(19399507u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "SiteHubNext - Site OFF");
					SPUserEngagement.WriteLog("SiteHubNext_SiteOFF", (Dictionary<string, object>)null);
					return false;
				}
				if (web.Features[SPListNextWebOptOut] != null)
				{
					ULS.SendTraceTag(19399508u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "SiteHubNext - Web OFF");
					SPUserEngagement.WriteLog("SiteHubNext_WebOFF", (Dictionary<string, object>)null);
					return false;
				}
				if ((!SPFarm.IsSPO && (int)SPFarm.Local.SPListUserExperienceVersion == 1) || (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNextSettings) && web.SiteSubscriptionSettingsCache.SPListNewUXOff))
				{
					string arg = (SPFarm.IsSPO ? "Tenant" : "Farm Setting");
					ULS.SendTraceTag(19399509u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, $"SiteHubNext - {arg} OFF");
					SPUserEngagement.WriteLog($"SiteHubNext_{arg}OFF", (Dictionary<string, object>)null);
					return false;
				}
			}
		}
		return result;
	}

	protected string GetListLaunchUrl(SPList list)
	{
		return SPAppUtils.GetTarget(list);
	}

	protected string GetRootFolderOfList(SPList list)
	{
		return list.RootFolderUrl;
	}

	protected virtual void GetAllApps()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		spLists = ((UnsecuredLayoutsPageBase)this).Web.GetListsOfType(spBaseType, spBaseType, true);
		spLists.IncludeRootFolder = true;
		int num2 = 0;
		if (spLists != null)
		{
			num = ((SPBaseCollection)spLists).Count;
		}
		if (spLists != null)
		{
			citemsRecycled = spLists.RecycleBinCount;
		}
		ULS.SendTraceTag(1447370u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "viewlsts.aspx:  Processing site lists in site: {0}.", new object[1] { ((UnsecuredLayoutsPageBase)this).Web.ID });
		rgApps = new SortedList<string, object>(StringComparer.CurrentCultureIgnoreCase);
		for (int i = 0; i < num; i++)
		{
			SPList val = spLists[i];
			if (!val.Hidden)
			{
				rgApps.Add(string.Concat(val.Title, val.ID, num2++.ToString(CultureInfo.InvariantCulture)), val);
				StoreMostRecent(val);
			}
		}
		ULS.SendTraceTag(1447371u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "viewlsts.aspx:  Processing app instances in site: {0}.", new object[1] { ((UnsecuredLayoutsPageBase)this).Web.ID });
		IList<SPAppInstance> appInstances = SPAppCatalog.GetAppInstances(((UnsecuredLayoutsPageBase)this).Web);
		ULS.SendTraceTag(2172429u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "viewlsts.aspx: SPAppCatalog.GetAppInstances() returned {0} apps.", new object[1] { appInstances.Count });
		foreach (SPAppInstance item in appInstances)
		{
			SPTenantAppUtils.LogAppInstanceInfo(item, (ULSTraceLevel)100);
			string text = ((item.Title == null) ? "" : item.Title);
			rgApps.Add(string.Concat(text, item.Id, num2++.ToString(CultureInfo.InvariantCulture)), item);
			StoreMostRecent(item);
		}
		ULS.SendTraceTag(1447372u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)100, "viewlsts.aspx:  Processing site app features in site: {0}.", new object[1] { ((UnsecuredLayoutsPageBase)this).Web.ID });
		foreach (SPFeature item2 in (IEnumerable<SPFeature>)((UnsecuredLayoutsPageBase)this).Web.Features)
		{
			try
			{
				if ((SPPersistedObject)(object)item2.Definition != (SPPersistedObject)null && item2.Definition.ShowInStoreFront)
				{
					string text2 = "";
					CultureInfo cultureInfo = (item2.Definition.SupportsLanguage(CultureInfo.CurrentUICulture) ? CultureInfo.CurrentUICulture : SPContext.Current.Web.LanguageCulture);
					text2 = item2.Definition.GetTitleWithDefault(cultureInfo);
					rgApps.Add(string.Concat(text2, item2.Definition.Id, num2++.ToString(CultureInfo.InvariantCulture)), item2);
					StoreMostRecent(item2);
				}
			}
			catch (NullReferenceException)
			{
				ULS.SendTraceTag(1447373u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "viewlsts.aspx:  There was an error trying to access the information for one of the app features in site with id:{0}.", new object[1] { ((UnsecuredLayoutsPageBase)this).Web.ID });
			}
		}
		pageUrl = "viewlsts.aspx";
	}

	protected string GetTitleWithDefaultForFeature(SPFeature f)
	{
		CultureInfo cultureInfo = (f.Definition.SupportsLanguage(CultureInfo.CurrentUICulture) ? CultureInfo.CurrentUICulture : SPContext.Current.Web.LanguageCulture);
		return f.Definition.GetTitleWithDefault(cultureInfo);
	}

	protected string GetServerRelativeUrl(string url)
	{
		return SPAppUtils.GetServerRelativeUrl(url, SPContext.Current.Web);
	}

	protected string GetAppStatusMessage(object appObj)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		string text = "";
		if (appObj is SPList)
		{
			SPList val = (SPList)appObj;
			text = GetLastUpdatedText("allapps_updatedMessage", val.LastItemUserModifiedDate);
		}
		else if (appObj is SPAppInstance)
		{
			SPAppInstance instance = (SPAppInstance)appObj;
			SPAppUIStateWrapper uIStateWrapperFromInstance = GetUIStateWrapperFromInstance(instance, ((UnsecuredLayoutsPageBase)this).Web);
			if (SPAppAdministrationSecurityContext.CheckForInstallRights(((UnsecuredLayoutsPageBase)this).Web))
			{
				if (uIStateWrapperFromInstance.AdminMessage != null)
				{
					text = GetResourceStringWithEncode(uIStateWrapperFromInstance.AdminMessage);
				}
			}
			else if (uIStateWrapperFromInstance.NonAdminMessage != null)
			{
				text = GetResourceStringWithEncode(uIStateWrapperFromInstance.NonAdminMessage);
			}
			if (uIStateWrapperFromInstance.ClientActionFunction != null)
			{
				text = InsertActionLink(text, instance, uIStateWrapperFromInstance.ClientActionFunction);
			}
		}
		else if (appObj is SPFeature)
		{
			SPFeature val2 = (SPFeature)appObj;
			text = GetLastUpdatedText("allapps_installedAgoMessage", val2.TimeActivated);
		}
		return text;
	}

	private string GetResourceStringWithEncode(string resource)
	{
		return SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString(resource, new object[0]));
	}

	protected string GetAppProblemLink(SPAppInstance instance)
	{
		if (string.IsNullOrEmpty(instance.App.AssetId))
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder(SPAppMetadataDetail.GetTakedownUrl(instance.App.AssetId, instance.App.ContentMarket));
		return stringBuilder.ToString();
	}

	private bool IsFeatureEnabled(Guid featureId)
	{
		return (SPPersistedObject)(object)SPFarm.Local.FeatureDefinitions[featureId] != (SPPersistedObject)null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).RequiresHighReliability = true;
		((LayoutsPageBase)this).OnPreInit(e);
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DonMTSettingsLinkSoftBlock))
		{
			((UnsecuredLayoutsPageBase)this).RedirectToOneDrivePageIfDonMTSettingIsOn();
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		if (IsAjaxCommand)
		{
			if (HttpContext.Current.Request.ContentLength > 10240)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "RequestSizeTooBig", new object[0]));
			}
			return;
		}
		((LayoutsPageBase)this).OnLoad(e);
		strSpecialGrouping = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "grouping");
		L_szCustom_Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szCustom_Text", new object[0]);
		if (((UnsecuredLayoutsPageBase)this).Web.UIVersion > 3)
		{
			L_szWebpages_Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szWebpages_TextV4", new object[0]);
		}
		else
		{
			L_szWebpages_Text = ((UnsecuredLayoutsPageBase)this).GetResourceString("viewlsts_L_szWebpages_Text", new object[0]);
		}
		SPSimpleUsageAndULSMonitoredScope val = new SPSimpleUsageAndULSMonitoredScope("Apps.AllApps.GetAllApps", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])null);
		try
		{
			GetAllApps();
			if (((DeltaPage)this).IsClientRender)
			{
				SPPageContextInfo pageContextInfo = ((DeltaPage)this).PageContextInfo;
				if (pageContextInfo != null)
				{
					pageContextInfo.RecycleBinItemCount = citemsRecycled;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		appRecycleBinSupported = ((UnsecuredLayoutsPageBase)this).Site.ContentDatabase.SupportsAppRecycleBin;
		if (DonMTSettingsLinkSoftBlock)
		{
			((Control)(object)diidIOSiteWorkflows).Visible = false;
			((Control)(object)diidSiteSettings).Visible = false;
		}
		appInErrorUnInstallSupported = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AppInErrorUnInstall, (SPWeb)null);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.js", false);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "callout.js", false);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "SP.UI.AllApps.js", false);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		if (!IsAjaxCommand)
		{
			((SPLinkButton)diidRecycleBin).Text = RecycleBinLinkText;
		}
	}

	private string InsertActionLink(string message, SPAppInstance instance, string actionFunction)
	{
		message = string.Format(CultureInfo.InvariantCulture, message, new object[2]
		{
			"<a href=\"javascript:" + SPHttpUtility.HtmlEncode(actionFunction) + "('" + instance.Id.ToString("D").ToLower() + "');\">",
			"</a>"
		});
		return message;
	}

	protected override void Render(HtmlTextWriter writer)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		if (IsAjaxCommand)
		{
			HttpRequest request = HttpContext.Current.Request;
			HttpResponse response = HttpContext.Current.Response;
			if (SPUtility.ValidateFormDigest())
			{
				int num = Convert.ToInt32(request.InputStream.Length, CultureInfo.InvariantCulture);
				byte[] array = new byte[num];
				request.InputStream.Read(array, 0, num);
				string input = Encoding.UTF8.GetString(array);
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				Dictionary<string, object> command = (Dictionary<string, object>)javaScriptSerializer.DeserializeObject(input);
				Dictionary<string, object> dictionary = ProcessCommand(command);
				string text = null;
				text = ((dictionary == null) ? "null" : javaScriptSerializer.Serialize(dictionary));
				response.ContentType = "application/json";
				writer.Write(text);
				return;
			}
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		((UnsecuredLayoutsPageBase)this).Render(writer);
		if (SPContext.Current == null || SPContext.Current.Web == null || SPContext.Current.Web.Site == null)
		{
			return;
		}
		SPSiteSubscription siteSubscription = SPContext.Current.Web.Site.SiteSubscription;
		if (siteSubscription == null)
		{
			return;
		}
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, true);
		bool flag = default(bool);
		if (settings == null || !settings.TryGetProperty("NewSubsiteInModernOff", ref flag))
		{
			flag = false;
		}
		writer.AddAttribute("type", "text/javascript");
		if (!SPKillSwitch.IsActivated(CSPHelpers.SPFXCSPKillSwitch, "2018/04/02", "SPFX CSP"))
		{
			CSPHelpers.AddCSPNonceAttribute(writer);
		}
		else
		{
			string value = SPThreadContext.Items[DeltaPage.s_CSPKey] as string;
			if (!string.IsNullOrEmpty(value))
			{
				writer.AddAttribute("nonce", value);
			}
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Script);
		writer.Write($"var g_hideNewSubsite = {flag.ToString().ToLowerInvariant()};");
		writer.RenderEndTag();
	}

	private bool ManageDeploymentEnabled(Guid appIdGuid, SPAppInstance appInstance)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		bool result = false;
		if (((UnsecuredLayoutsPageBase)this).Web.CurrentUser != null && ((UnsecuredLayoutsPageBase)this).Web.CurrentUser.IsSiteAdmin)
		{
			if (appInstance == null)
			{
				appInstance = SPAppCatalog.GetAppInstance(((UnsecuredLayoutsPageBase)this).Web, appIdGuid);
			}
			result = (int)appInstance.Status == 5;
		}
		return result;
	}

	private AppType ConvertToInternalAppType(AppType appType)
	{
		return (AppType)(appType switch
		{
			AppType.List => 1, 
			AppType.App => 2, 
			AppType.Feature => 4, 
			_ => throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "AppType is not valid. Value: '{0}'", new object[1] { appType.ToString() })), 
		});
	}

	private Dictionary<string, object> AppendPropertiesToDictionary(SPAppProperties appProperties, Dictionary<string, object> dict)
	{
		dict["appsettingsenabled"] = appProperties.AppSettingsEnabled;
		dict["description"] = appProperties.Description;
		dict["eulaurl"] = appProperties.EulaUrl;
		dict["isanonymous"] = appProperties.IsAnonymous;
		dict["managedeploymentenabled"] = appProperties.ManagedDeploymentEnabled;
		dict["managepermissionsenabled"] = appProperties.ManagePermissionsEnabled;
		dict["manageseatsenabled"] = appProperties.ManageSeatsEnabled;
		dict["monitoringenabled"] = appProperties.MonitoringEnabled;
		dict["publisher"] = appProperties.Publisher;
		dict["putremovefirst"] = appProperties.IsDisabled;
		dict["removeenabled"] = appProperties.RemoveEnabled;
		dict["sideloadupgradeenabled"] = appProperties.SideLoadEnabled;
		dict["supporturl"] = appProperties.SupportUrl;
		dict["viewinmarketplaceenabled"] = appProperties.ViewInMarketPlaceEnabled;
		return dict;
	}

	private Dictionary<string, object> ProcessCommand(Dictionary<string, object> command)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Expected O, but got Unknown
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		switch ((string)command["command"])
		{
		case "getcalloutinfo":
		{
			string input = (string)command["productid"];
			Guid result3 = Guid.Empty;
			Guid.TryParse(input, out result3);
			string text3 = (string)command["contentMarket"];
			bool flag = (bool)command["isTenantApp"];
			int num = Convert.ToInt32(command["apptype"], CultureInfo.InvariantCulture);
			if (num != 0)
			{
				AppType val2 = ConvertToInternalAppType((AppType)num);
				int num2 = Convert.ToInt32(command["appsource"], CultureInfo.InvariantCulture);
				string text4 = (string)command["assetid"];
				string text5 = (string)command["appid"];
				Guid result4 = Guid.Empty;
				if (!Guid.TryParse(text5, out result4))
				{
					ULS.SendTraceTag(1716311u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)20, "viewlsts.aspx:  Invalid appId passed in callout page callback.  AppId: {0} in site with id:{1}.", new object[2]
					{
						text5,
						((UnsecuredLayoutsPageBase)this).Web.ID
					});
					return null;
				}
				SPAppProperties appProperties = SPAppTileProperties.GetAppProperties(result4, val2, result3, (SPAppSource)num2, text4, text3, flag);
				AppendPropertiesToDictionary(appProperties, dictionary);
			}
			break;
		}
		case "getappinfo":
		{
			string text = (string)command["appids"];
			string[] array = text.Split('|');
			ArrayList arrayList = new ArrayList(array.Length);
			Hashtable hashtable = new Hashtable(array.Length);
			if (array.Length > 1)
			{
				IList<SPAppInstance> appInstances = SPAppCatalog.GetAppInstances(((UnsecuredLayoutsPageBase)this).Web);
				foreach (SPAppInstance item in appInstances)
				{
					hashtable.Add(item.Id, item);
				}
			}
			else
			{
				Guid result = Guid.Empty;
				Guid.TryParse(array[0], out result);
				try
				{
					SPAppInstance appInstance = SPAppCatalog.GetAppInstance(((UnsecuredLayoutsPageBase)this).Web, result);
					hashtable.Add(result, appInstance);
				}
				catch (InvalidOperationException)
				{
				}
			}
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				Guid result2 = Guid.Empty;
				if (Guid.TryParse(text2, out result2))
				{
					SPAppInstance val = null;
					if (hashtable.ContainsKey(result2))
					{
						val = (SPAppInstance)hashtable[result2];
					}
					Dictionary<string, object> dictionary2 = null;
					if (val != null)
					{
						dictionary2 = GetAppInstanceJSON(val);
					}
					else
					{
						dictionary2 = GetUninstalledAppInstanceJSON(result2);
						ULS.SendTraceTag(2204832u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "viewlsts.aspx:  Appstate callback was not able to find app instance with Id: {0} in site {1}.  Assuming it was deleted.", new object[2]
						{
							text2,
							((UnsecuredLayoutsPageBase)this).Web.ID
						});
					}
					arrayList.Add(dictionary2);
				}
				else
				{
					ULS.SendTraceTag(2204833u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_General, (ULSTraceLevel)50, "viewlsts.aspx:  Appstate callback was not able to find app with Id: {0} in site {1}", new object[2]
					{
						text2,
						((UnsecuredLayoutsPageBase)this).Web.ID
					});
				}
			}
			dictionary["appinfo"] = arrayList;
			break;
		}
		}
		return dictionary;
	}

	protected string GetItemCountText(int itemCount)
	{
		string localizedCountValue = SPLocUtility.GetLocalizedCountValue(((UnsecuredLayoutsPageBase)this).GetResourceString("allapps_itemcount", new object[0]), ((UnsecuredLayoutsPageBase)this).GetResourceString("allapps_numberOfItemsIntervals", new object[0]), itemCount);
		return string.Format(CultureInfo.InvariantCulture, localizedCountValue, new object[1] { itemCount });
	}

	protected string GetLastUpdatedText(string resource, DateTime time)
	{
		string resourceString = ((UnsecuredLayoutsPageBase)this).GetResourceString(resource, new object[0]);
		resourceString = string.Format(CultureInfo.InvariantCulture, resourceString, new object[1] { SPUtility.TimeDeltaAsString(time, DateTime.UtcNow) });
		return SPHttpUtility.HtmlEncode(resourceString);
	}

	protected string GetAppLaunchUrl(SPAppInstance instance)
	{
		string result = string.Empty;
		if (instance.LaunchUrl != null)
		{
			result = SPAppUtils.GetTarget(instance, ((UnsecuredLayoutsPageBase)this).Web);
		}
		return result;
	}

	protected string GetAppSettingsUrl(SPAppInstance instance)
	{
		if (instance != null && !(instance.SettingsPageUrl == null))
		{
			return instance.SettingsPageUrl.ToString();
		}
		return null;
	}

	protected string GetFeatureIdForList(SPList list)
	{
		return list.TemplateFeatureId.ToString("D").ToLower();
	}

	protected string GetListThumbnailUrl(SPList list)
	{
		return SPAppUtils.GetListThumbnailAddress(list, ((UnsecuredLayoutsPageBase)this).Web, AppCatalog);
	}

	protected string GetAssetIdForList(SPList list)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		return SPOutOfBoxAppId.GetOOBAppId(list.TemplateFeatureId, list.BaseTemplate);
	}

	protected string GetAssetIdForFeature(SPFeatureDefinition def)
	{
		return SPOutOfBoxAppId.GetOOBAppId(def);
	}

	protected bool GetAppUpdateAvailable(SPAppInstance app)
	{
		return app.App.IsUpdateAvailable;
	}

	protected string GetAppVersion(SPAppInstance app)
	{
		return app.App.Version.ToString();
	}

	protected string GetAnchorString(string resource, string beginAnchor, string endAnchor)
	{
		string resourceString = ((UnsecuredLayoutsPageBase)this).GetResourceString(resource, new object[0]);
		return string.Format(CultureInfo.InvariantCulture, resourceString, new object[2] { beginAnchor, endAnchor });
	}

	protected string GetOAuthIdFromAppInstance(SPAppInstance instance)
	{
		return instance.AppPrincipalId;
	}

	protected string GetAssetIdFromAppInstance(SPAppInstance instance)
	{
		return instance.App.AssetId;
	}

	protected string GetContentMarketFromAppInstance(SPAppInstance instance)
	{
		return instance.App.ContentMarket;
	}

	protected bool IsDonMTFlightEnabled()
	{
		if (SPContext.Current != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DonMTSettingsLinkSoftBlock);
		}
		return false;
	}

	private void StoreMostRecent(object obj)
	{
		DateTime creationTime = GetCreationTime(obj);
		if (creationTime > mostRecentTime)
		{
			mostRecentTime = creationTime;
			mostRecentItem = obj;
		}
	}

	private DateTime GetCreationTime(object obj)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		DateTime result = DateTime.MinValue;
		if (obj is SPList)
		{
			if (((UnsecuredLayoutsPageBase)this).Web.Created.AddMinutes(2.0) < ((SPList)obj).Created)
			{
				result = ((SPList)obj).Created;
			}
		}
		else if (obj is SPAppInstance)
		{
			result = ((SPAppInstance)obj).UtcCreationTime;
		}
		else if (obj is SPFeature)
		{
			result = ((SPFeature)obj).TimeActivated;
		}
		return result;
	}

	protected bool ShouldHaveRecentHighlight(object obj)
	{
		DateTime creationTime = GetCreationTime(obj);
		return DateTime.Now.ToUniversalTime() < creationTime.AddDays(1.0);
	}

	protected bool IsMostRecentItem(object obj)
	{
		if (mostRecentItem != null)
		{
			return object.ReferenceEquals(obj, mostRecentItem);
		}
		return false;
	}

	protected string GetFeatureThumbnail(SPFeature f)
	{
		return SPAppUtils.GetFeatureThumbnail(f, ((UnsecuredLayoutsPageBase)this).Web);
	}

	private Dictionary<string, object> GetUninstalledAppInstanceJSON(Guid instanceId)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["id"] = instanceId.ToString("D");
		dictionary["type"] = 2;
		dictionary["uistate"] = null;
		dictionary["isTenantApp"] = false;
		return dictionary;
	}

	private Dictionary<string, object> GetAppInstanceJSON(SPAppInstance instance)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected I4, but got Unknown
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected I4, but got Unknown
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		SPAppUIStateWrapper uIStateWrapperFromInstance = GetUIStateWrapperFromInstance(instance, ((UnsecuredLayoutsPageBase)this).Web);
		dictionary["title"] = instance.Title;
		dictionary["id"] = instance.Id.ToString("D");
		dictionary["uistate"] = (int)uIStateWrapperFromInstance.State;
		dictionary["launchUrl"] = GetAppLaunchUrl(instance);
		dictionary["productId"] = instance.App.ProductId.ToString("D");
		dictionary["assetId"] = GetAssetIdFromAppInstance(instance);
		dictionary["type"] = 2;
		dictionary["description"] = "null";
		dictionary["imageUrl"] = "null";
		dictionary["thumbnailUrl"] = GetIconUrl(instance);
		dictionary["calloutEnabled"] = uIStateWrapperFromInstance.CalloutEnabled;
		dictionary["updatable"] = uIStateWrapperFromInstance.Updatable;
		dictionary["disabled"] = uIStateWrapperFromInstance.Disabled;
		dictionary["isTenantApp"] = false;
		dictionary["isUserWebAdmin"] = ((SPSecurableObject)((UnsecuredLayoutsPageBase)this).Web).DoesUserHavePermissions((SPBasePermissions)1073741824);
		dictionary["oauthId"] = GetOAuthIdFromAppInstance(instance);
		dictionary["problemUrl"] = GetAppProblemLink(instance);
		dictionary["contentMarket"] = GetContentMarketFromAppInstance(instance);
		dictionary["version"] = GetAppVersion(instance);
		dictionary["appSource"] = Convert.ToString((int)instance.App.Source, CultureInfo.InvariantCulture);
		dictionary["statusMessage"] = GetAppStatusMessage(instance);
		dictionary["needsAttention"] = AppNeedsAttention(instance);
		dictionary["recent"] = ShouldHaveRecentHighlight(instance);
		dictionary["actionFunction"] = uIStateWrapperFromInstance.ClientActionFunction;
		dictionary["hasErrorStyle"] = uIStateWrapperFromInstance.HasErrorStyle;
		dictionary["retryForRemove"] = uIStateWrapperFromInstance.RetryForRemove;
		dictionary["appSettingsUrl"] = GetAppSettingsUrl(instance);
		return dictionary;
	}

	protected bool AppNeedsAttention(SPAppInstance instance)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		if ((int)instance.App.SourceState == 1 && (int)instance.Status != 11)
		{
			return (int)instance.Status == 12;
		}
		return true;
	}

	protected SPAppDisplayData GetAppDisplayData(SPFeature f)
	{
		return SPAppUtils.GetAppDisplayData(f, ((UnsecuredLayoutsPageBase)this).Web);
	}

	protected string GetFeatureLaunchUrl(SPFeature f)
	{
		return SPAppUtils.GetTarget(f, ((UnsecuredLayoutsPageBase)this).Web);
	}

	protected void CheckAppInstanceForCallback(SPAppInstance app)
	{
		if (GetUIStateWrapperFromInstance(app, ((UnsecuredLayoutsPageBase)this).Web).Updatable)
		{
			UpdatableInstances.Add(app);
		}
	}

	protected string GetAppLaunchHref(SPAppInstance instance)
	{
		string result = string.Empty;
		if (instance.LaunchUrl != null)
		{
			result = SPAppUtils.GetTarget(instance, ((UnsecuredLayoutsPageBase)this).Web);
		}
		return result;
	}

	protected string GetAppLaunchOnClick(SPAppInstance instance)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("javascript:LaunchAppFromPage('");
		stringBuilder.Append(SPHttpUtility.HtmlEncode(SPHttpUtility.EcmaScriptStringLiteralEncode(instance.Id.ToString("D"))));
		stringBuilder.Append("', null, null, null);return false;");
		return stringBuilder.ToString();
	}

	protected string GetIconUrl(SPAppInstance instance)
	{
		string iconUrlForUI = SPAppUtils.GetIconUrlForUI(instance, (ISPCorporateCatalogAccessor)(object)GetAppCatalogAccessor(instance), ((UnsecuredLayoutsPageBase)this).Web);
		if (iconUrlForUI == null)
		{
			return "null";
		}
		return iconUrlForUI;
	}

	private SPCorporateCatalogAccessorBase GetAppCatalogAccessor(SPAppInstance instance)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		if (!SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog") && (int)instance.App.Source == 6)
		{
			return (SPCorporateCatalogAccessorBase)(object)SiteCollectionCorporateCatalogAccessor;
		}
		return (SPCorporateCatalogAccessorBase)(object)TenantCorporateCatalogAccessor;
	}

	protected bool HasNonAppSubwebs(SPWebCollection webs)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		foreach (SPWeb item in (SPBaseCollection)webs)
		{
			SPWeb val = item;
			if (!val.IsAppWeb)
			{
				return true;
			}
		}
		return false;
	}

	protected static SPAppUIStateWrapper GetUIStateWrapperFromInstance(SPAppInstance instance, SPWeb web)
	{
		return new SPAppUIStateWrapper(SPAppUtils.GetUIStateWrapperFromInstance(instance, web));
	}

	protected internal static SPAppUIState GetUIStateFromInstance(SPAppInstance instance, SPWeb web)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return SPAppUtils.GetUIStateFromInstance(instance, web);
	}
}
