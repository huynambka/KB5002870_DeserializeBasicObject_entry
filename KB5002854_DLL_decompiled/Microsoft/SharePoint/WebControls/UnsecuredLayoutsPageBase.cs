using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class UnsecuredLayoutsPageBase : DeltaPage, IRequestResources
{
	private class OrderFieldComparer : IComparer
	{
		private IComparer FieldComparer;

		public OrderFieldComparer(IComparer comparer)
		{
			FieldComparer = comparer;
		}

		int IComparer.Compare(object x, object y)
		{
			return FieldComparer.Compare(((SPField)x).Title + ((SPField)x).AuthoringInfo, ((SPField)y).Title + ((SPField)y).AuthoringInfo);
		}
	}

	private const string MasterPageRegexString = "^\\/_layouts\\/(\\d{2}\\/)?(application|simple).master$";

	private const string masterSuffix = ".master";

	private const string masterUrlToken = "~MASTERURL";

	private const string defaultMasterPageType = "/DEFAULT.MASTER";

	private const string customMasterPageType = "/CUSTOM.MASTER";

	private static readonly Guid LayoutsPageClientRenderMobileSwitchId = new Guid("e99ac7bd-17f3-4218-8242-b5149046b199");

	private SPSite m_Site;

	private bool m_selfHeal;

	private string m_master;

	private bool m_requiresMasterInfo = true;

	private SPWeb m_Web;

	private bool m_showStandardControls = true;

	private SPIisSettings m_IisSettings;

	private static Regex s_MasterPageRegex;

	private SPRibbon m_ribbon;

	private bool? m_bRibbonChecked;

	private string m_currentRequestUrlAndQuery;

	protected virtual bool AllowAnonymousAccess => false;

	protected virtual bool AllowDeferRenderModuleLink { get; set; }

	protected virtual bool AllowNullWeb => false;

	protected string CurrentRequestUrlAndQuery
	{
		get
		{
			if (m_currentRequestUrlAndQuery == null)
			{
				m_currentRequestUrlAndQuery = Web.Site.MakeFullUrl(SPUtility.OriginalServerRelativeRequestUrl);
			}
			return m_currentRequestUrlAndQuery;
		}
	}

	public string DynamicMasterPageFile
	{
		get
		{
			return m_master;
		}
		set
		{
			m_master = value;
		}
	}

	protected override bool IsClientRenderBasedContent => false;

	protected internal bool IsDialogMode => SPRequestParameterUtility.HasParameter(Context.Request, "IsDlg");

	public virtual SPIisSettings IisSettings
	{
		get
		{
			if (m_IisSettings == null)
			{
				if (Site != null)
				{
					m_IisSettings = Site.IisSettings;
				}
				else if (Context != null)
				{
					m_IisSettings = SPClaimProviderManager.GetSettingsForContext(SPAlternateUrl.ContextUri);
				}
				if (m_IisSettings == null)
				{
					ULS.SendTraceTag(4510946u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not get SPIisSettings for context.");
					throw new InvalidOperationException();
				}
			}
			return m_IisSettings;
		}
	}

	private static Regex MasterPageRegex
	{
		get
		{
			if (s_MasterPageRegex == null)
			{
				using (SPInitializeOnceLock.AcquireWriterLock())
				{
					if (s_MasterPageRegex == null)
					{
						s_MasterPageRegex = new Regex("^\\/_layouts\\/(\\d{2}\\/)?(application|simple).master$", RegexOptions.Compiled);
					}
				}
			}
			return s_MasterPageRegex;
		}
	}

	protected virtual string MobilePageUrl => string.Empty;

	public virtual string PageToRedirectOnCancel => "";

	public virtual RequestResources RequestResources => RequestResources.Features | RequestResources.NavigationStructure | RequestResources.List;

	public virtual Guid RequestViewGuid => Guid.Empty;

	public bool RequiresHighReliability
	{
		get
		{
			return m_selfHeal;
		}
		set
		{
			m_selfHeal = value;
		}
	}

	protected bool RequiresMasterInfo
	{
		get
		{
			return m_requiresMasterInfo;
		}
		set
		{
			m_requiresMasterInfo = value;
		}
	}

	internal SPRibbon Ribbon
	{
		get
		{
			if (!m_bRibbonChecked.HasValue)
			{
				m_bRibbonChecked = true;
				if (RequiresMasterInfo && Web.UIVersion > 3)
				{
					m_ribbon = SPRibbon.GetCurrent(this);
				}
				else
				{
					m_ribbon = null;
				}
			}
			return m_ribbon;
		}
	}

	protected override bool ShouldDeferRenderModuleLink => ClassicToModernOnePageNavigationEnabled && AllowDeferRenderModuleLink && SPUtility.GetThreadContextValue("ShouldDeferLoadModuleLinkControl", defaultValue: false) && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListNext) && Page != null && !Page.IsPostBack && !Page.IsCallback && !SPUtility.IsSearchCrawlerRequest(base.Request);

	protected bool ShowStandardControls
	{
		get
		{
			return m_showStandardControls;
		}
		set
		{
			m_showStandardControls = value;
		}
	}

	public new SPSite Site
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (m_Site == null)
			{
				m_Site = SPControl.GetContextSite(Context);
			}
			return m_Site;
		}
	}

	public SPWeb Web
	{
		get
		{
			if (m_Web == null)
			{
				m_Web = SPControl.GetContextWeb(Context);
			}
			return m_Web;
		}
	}

	protected new bool ClassicToModernOnePageNavigationEnabled => DeltaPage.ClassicToModernOnePageNavigationEnabled;

	protected void RegisterV4Flag()
	{
		string script = "var _fV4UI = true;";
		if (RequiresMasterInfo && Web != null && Web.UIVersion > 3 && Page != null)
		{
			SPPageContentManager.RegisterStartupScript(Page, typeof(UnsecuredLayoutsPageBase), "v4flag", script);
		}
	}

	protected void RedirectToOneDrivePageIfDonMTSettingIsOn()
	{
		if (SPUtility.IsCompatibilityLevel15Up && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DonMTSettingsLinkBlock) && Web.WebTemplateId == 21 && !Web.Site.WebApplication.IsUserLicensedForEntity("MySites"))
		{
			SPUtility.Redirect(SPUrlUtility.CombineUrl(Web.Url, "Documents"), SPRedirectFlags.Static, HttpContext.Current);
		}
	}

	protected internal string DetermineMasterPage(int ver)
	{
		switch (ver)
		{
		case 1:
		case 2:
		case 3:
			return "/" + SPUtility.ContextLayoutsFolder + "/layoutsv3.master";
		case 4:
			return "/_layouts/v4.master";
		default:
			return "/" + SPUtility.ContextLayoutsFolder + "/seattle.master";
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreInit(EventArgs e)
	{
		base.OnPreInit(e);
		TryToRedirectMobileAccess();
		if (!AllowNullWeb && SPControl.GetContextWeb(Context) == null)
		{
			ULS.SendTraceTag(8250371u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not get SPWeb from context and AllowNullWeb if set to false for this page.");
			SPUtilityInternal.Send404(Context);
			return;
		}
		SPUtility.RedirectToIsolatedDomainForAppWeb();
		if (!RequiresMasterInfo)
		{
			return;
		}
		int num = 15;
		bool flag = false;
		if (SPControl.GetContextWeb(Context) != null)
		{
			try
			{
				num = SPControl.GetContextWeb(Context).UIVersion;
				flag = SPControl.GetContextWeb(Context).MasterPageReferenceEnabled;
			}
			catch
			{
			}
		}
		if (SPThreadContext.Items["RecoverFromMasterPageErrors"] is string text)
		{
			if (text == "true" && m_selfHeal)
			{
				MasterPageFile = DetermineMasterPage(num);
				SPThreadContext.Items["RecoverFromMasterPageErrors"] = "false";
				return;
			}
			SPThreadContext.Items["RecoverFromMasterPageErrors"] = null;
		}
		if (MasterPageFile != null)
		{
			if (num >= 4)
			{
				if (MasterPageFile[0] == '~')
				{
					MasterPageFile = MasterPageFile.Substring(1);
				}
				string text2 = MasterPageFile.ToLowerInvariant();
				if (MasterPageRegex.Match(text2).Success)
				{
					MasterPageFile = text2.Substring(0, text2.Length - ".master".Length) + "v4.master";
				}
			}
		}
		else
		{
			if (DynamicMasterPageFile == null)
			{
				return;
			}
			string masterPageFile = null;
			if (num <= 3 || !flag || SPControl.GetContextWeb(Context) == null)
			{
				masterPageFile = DetermineMasterPage(num);
			}
			else if (DynamicMasterPageFile.Length > 1 && DynamicMasterPageFile[0] == '~')
			{
				string text3 = null;
				int num2 = DynamicMasterPageFile.IndexOf('/');
				if (num2 >= 0)
				{
					text3 = DynamicMasterPageFile.Substring(0, num2);
				}
				text3 = text3.ToUpperInvariant();
				string text4;
				if ((text4 = text3) != null && text4 == "~MASTERURL")
				{
					switch (DynamicMasterPageFile.Substring("~MASTERURL".Length).ToUpperInvariant())
					{
					case "/DEFAULT.MASTER":
						masterPageFile = SPControl.GetContextWeb(Context).MasterUrl;
						break;
					case "/CUSTOM.MASTER":
						masterPageFile = SPControl.GetContextWeb(Context).CustomMasterUrl;
						break;
					}
				}
				else
				{
					masterPageFile = null;
				}
			}
			MasterPageFile = masterPageFile;
		}
		if (m_selfHeal && num >= 4 && flag)
		{
			SPThreadContext.Items["PageNeedsHighReliability"] = "true";
		}
		else
		{
			SPThreadContext.Items["PageNeedsHighReliability"] = null;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		StopRequestIfClientIsNotValid();
		base.OnInit(e);
		if (SPKillSwitch.IsActivated(WebPartPage.s_RegisterDeferredControlWhenRender, "3/22/2017", "call RegisterDeferredControl in render function"))
		{
			RegisterDeferredControl();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		try
		{
			StopRequestIfClientIsNotValid();
			if (!IsClientRenderBasedContent)
			{
				if (!AllowAnonymousAccess)
				{
					SPUtility.EnsureAuthentication();
				}
				if (!ShowStandardControls)
				{
					HideCommonControls();
				}
			}
			base.OnLoad(e);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17376478u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.High, "OnLoad failed for UnsecuredLayoutsPageBase. Exception: '{0}'.", ex);
			throw;
		}
	}

	protected virtual void TryToRedirectMobileAccess()
	{
		if ((SPKillSwitch.IsActivated(LayoutsPageClientRenderMobileSwitchId, "6/8/2016", "LayoutsPageClientRenderMobileHandling") || !base.IsClientRender) && SPMobileUtility.IsMobilePageRequest(Context, base.Request.Browser) && !SPMobileUtility.SPMobileShouldBeBypassedForCurrentRequest())
		{
			if (!string.IsNullOrEmpty(MobilePageUrl))
			{
				MobileRedirect();
			}
			else if (!AllowAnonymousAccess || !SPMobileUtility.IsMobileMDSNavigationBugFixEnabled())
			{
				SPWeb contextWeb = SPRequestModule.GetContextWeb(Context);
				string filePath = base.Request.FilePath;
				string mobileHomePageUrl = GetMobileHomePageUrl(filePath, contextWeb);
				base.Response.Redirect(mobileHomePageUrl);
			}
		}
	}

	protected virtual void MobileRedirect()
	{
		base.Response.Redirect(MobilePageUrl);
	}

	private string GetMobileErrorPageUrl(string filePath, SPWeb web)
	{
		string text = web.Url + filePath;
		if (string.IsNullOrEmpty(text))
		{
			text = web.Url + '/' + web.GetWebRelativeUrlFromUrl(filePath, includeQueryString: false, canonicalizeUrl: false);
		}
		string pageUrl = SPMobileUtility.GetPageUrl(SPMobileUtility.GetErrorPageFileNameForVersion(SPUtility.ContextCompatibilityLevel), web);
		return SPMobileUtility.AppendSourceQueryString(pageUrl, web.GetServerRelativeUrlFromUrl(text));
	}

	private string GetMobileHomePageUrl(string filePath, SPWeb web)
	{
		string text = web.Url + filePath;
		if (string.IsNullOrEmpty(text))
		{
			text = web.Url + '/' + web.GetWebRelativeUrlFromUrl(filePath, includeQueryString: false, canonicalizeUrl: false);
		}
		string mobileDefaultUrl = SPMobileUtility.GetMobileDefaultUrl(web);
		return SPMobileUtility.AppendSourceQueryString(mobileDefaultUrl, web.GetServerRelativeUrlFromUrl(text));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		StopRequestIfClientIsNotValid();
		base.CreateChildControls();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		StopRequestIfClientIsNotValid();
		if (Page.Form != null)
		{
			string value = SPRequestParameterUtility.GetValue<string>(base.Request, "GetFormName");
			if (string.IsNullOrEmpty(value) || string.Equals(value, "1"))
			{
				SPPageContentManager.RegisterClientScriptBlock(this, typeof(LayoutsPageBase), "FormNameVariable", "var MSOWebPartPageFormName = '" + base.Form.Name + "';");
			}
		}
		if (RequiresMasterInfo && !DeltaPage.IsStartPage && Web != null && Web.UIVersion == 4)
		{
			CssRegistration.Register(this, "layouts.css");
		}
		RegisterV4Flag();
		base.OnPreRender(e);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderChildren(HtmlTextWriter writer)
	{
		StopRequestIfClientIsNotValid();
		base.RenderChildren(writer);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		StopRequestIfClientIsNotValid();
		base.Render(writer);
		if (!SPKillSwitch.IsActivated(WebPartPage.s_RegisterDeferredControlWhenRender, "3/22/2017", "call RegisterDeferredControl in render function"))
		{
			RegisterDeferredControl();
		}
		RenderDeferredContent(writer);
	}

	protected override void RegisterDeferredControl()
	{
		if (ShouldDeferRenderModuleLink)
		{
			ModuleLink moduleLink = new ModuleLink();
			moduleLink.ManifestName = "SPList";
			moduleLink.ScenarioName = "SPList";
			moduleLink.Page = Page;
			RegisterDeferredRenderControl(moduleLink);
		}
		if (SPContext.Current != null && !SPUtility.IsSearchCrawlerRequest(base.Request) && base.IsClientRender && ShouldLoadSPFramework)
		{
			Guid listViewHostApplicationId = SPWellKnownComponentIds.ListViewHostApplicationId;
			Guid[] array = base.PageCustomActionClientSideComponentIds;
			if (array == null)
			{
				array = new Guid[0];
			}
			RegisterDeferredRenderControl(new SPClientSideScriptRender(listViewHostApplicationId, array, array.Length > 0, skipFlush: true, DeferredRenderPriority.High));
			string text = string.Format(CultureInfo.InvariantCulture, "Loaded SPFramework on LayoutsPageBase, PageCustomActionsCount:{0}. ", new object[1] { array.Length });
			ULS.SendTraceTag(22616080u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
			SPReliabilityMonitorBase.WriteUsageTag(TaggingUtilities.ReserveTag(37042312u), text);
		}
	}

	public string GetResourceString(string strId, params object[] values)
	{
		string format = HttpContext.GetGlobalResourceObject("wss", strId, CultureInfo.CurrentUICulture) as string;
		return SPUtility.SubstituteArgumentValues(format, values);
	}

	public string GetVersionedResourceString15(string strId, params object[] values)
	{
		if (Web.Site.CompatibilityLevel >= 15)
		{
			strId += "_15";
		}
		return GetResourceString(strId, values);
	}

	public virtual void StopRequestIfClientIsNotValid()
	{
		SPUtility.StopRequestIfClientIsNotValid(this);
	}

	private void HideCommonControls()
	{
		if (base.Master != null)
		{
			Control control = base.Master.FindControl("PlaceHolderGoBackLink");
			if (control != null)
			{
				control.Visible = false;
			}
			Control control2 = base.Master.FindControl("PlaceHolderSimpleCloseX");
			if (control2 != null)
			{
				control2.Visible = false;
			}
			Control control3 = base.Master.FindControl("PlaceHolderHelpButton");
			if (control3 != null)
			{
				control3.Visible = false;
			}
		}
	}

	public static ArrayList SortFields(SPFieldCollection spFields, CultureInfo culture)
	{
		ArrayList arrayList = new ArrayList(spFields);
		SortFieldsArrayList(arrayList, culture);
		return arrayList;
	}

	public static ArrayList SortFields2(SPFieldCollection spFields, ArrayList spFields2, CultureInfo culture)
	{
		ArrayList arrayList = new ArrayList(spFields);
		arrayList.AddRange(spFields2);
		SortFieldsArrayList(arrayList, culture);
		return arrayList;
	}

	private static void SortFieldsArrayList(ArrayList spOrderedFields, CultureInfo culture)
	{
		IComparer comparer = new OrderFieldComparer(new CaseInsensitiveComparer(culture));
		spOrderedFields.Sort(comparer);
	}
}
