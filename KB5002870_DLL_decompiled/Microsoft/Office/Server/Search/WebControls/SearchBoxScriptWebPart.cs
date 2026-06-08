using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[ScriptDescriptorComponentType("Srch.SearchBox")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:SearchBoxScriptWebPart")]
public class SearchBoxScriptWebPart : ScriptWebPart
{
	private const string CoreJSLoadScriptKey = "CoreJSLoadScriptKey";

	private const int Sts = 1;

	private const int SPSPERS = 21;

	private const int NEWSFEED = 54;

	private const int SOCIAL = 550;

	private const int SKYDRIVEPRO = 700;

	private const int GROUPS = 64;

	private string[] queryGroupNames = new string[1] { QueryGroup.DefaultName };

	private bool useSharedSettings;

	private string resultsPageAddress;

	private bool showAdvancedLink;

	private bool allowEmptySearch;

	private string advancedSearchPageAddress = "advanced.aspx";

	private bool showPreferencesLink;

	private bool showNavigation;

	private bool showQuerySuggestions = true;

	private bool showPeopleNameSuggestions;

	private int querySuggestionCount = 5;

	private int personalResultCount = 3;

	private int querySuggestionCompletionInterval = 100;

	private int querySuggestionMinimumPrefixLength = 2;

	private bool setFocusOnPageLoad;

	private bool updatePageTitle = true;

	private string pageTitlePrefix = string.Empty;

	private NavigationNode[] navigationNodes;

	private int msBeforeShowingProgress = 500;

	private string initialPrompt;

	private bool tryInplaceQuery = true;

	private bool maintainQueryState;

	private int defaultDropdownNodeId;

	private string querySuggestionsSourceID;

	private bool furtherSharedSearchBoxSettingsCheckNeeded;

	internal bool UseOieQueryBox
	{
		get
		{
			if (!UseOieQueryBoxOnEnterpriseSearch)
			{
				return UseOieQueryBoxOnSkyDrive;
			}
			return true;
		}
	}

	internal bool UseOieQueryBoxOnEnterpriseSearch
	{
		get
		{
			string text = ((!string.IsNullOrEmpty(((Control)(object)this).Page.AppRelativeVirtualPath)) ? ((Control)(object)this).Page.AppRelativeVirtualPath : string.Empty);
			int webTemplateId = SPContext.Current.Web.WebTemplateId;
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.QueryBoxOnEnterpriseSearch) && webTemplateId == 50)
			{
				return text.IndexOf("results.aspx", StringComparison.Ordinal) < 0;
			}
			return false;
		}
	}

	internal bool UseOieQueryBoxOnSkyDrive
	{
		get
		{
			string text = ((!string.IsNullOrEmpty(((Control)(object)this).Page.AppRelativeVirtualPath)) ? ((Control)(object)this).Page.AppRelativeVirtualPath.ToLowerInvariant() : string.Empty);
			int webTemplateId = SPContext.Current.Web.WebTemplateId;
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.QueryBoxOnSkyDrive) && webTemplateId == 21)
			{
				if (text.IndexOf("documents/forms/all.aspx", StringComparison.Ordinal) <= 0 && text.IndexOf("documents/forms/sharedwithme.aspx", StringComparison.Ordinal) <= 0 && text.IndexOf("social/followedcontent.aspx", StringComparison.Ordinal) <= 0)
				{
					return text.IndexOf("social/sitesdocuments.aspx", StringComparison.Ordinal) > 0;
				}
				return true;
			}
			return false;
		}
	}

	internal bool RenderSearchBoxInLeftNav
	{
		get
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Expected I4, but got Unknown
			bool flag = VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MoveSearchToLeftNav);
			int webTemplateId = SPContext.Current.Web.WebTemplateId;
			int num = 0;
			if (SPContext.Current.List != null)
			{
				num = (int)SPContext.Current.List.BaseTemplate;
			}
			if (flag && (webTemplateId == 21 || webTemplateId == 54 || webTemplateId == 64))
			{
				if (num == 550)
				{
					return !IsSitesPage(SPAlternateUrl.ContextUri);
				}
				return true;
			}
			return false;
		}
	}

	[ClientPropertyName("queryGroupNames")]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string[] QueryGroupNames
	{
		get
		{
			return queryGroupNames;
		}
		set
		{
			if (value != null && value.Length > 0)
			{
				IEnumerable<string> source = value.Select((string s) => QueryGroup.NormalizeQueryGroupName(s));
				IEnumerable<string> source2 = source.Distinct(StringComparer.Ordinal);
				queryGroupNames = source2.ToArray();
			}
		}
	}

	[DefaultValue(null)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string QueryGroupNamesJson
	{
		get
		{
			return base.ScriptSerializer.Serialize(QueryGroupNames);
		}
		set
		{
			QueryGroupNames = ScriptDeserialize<string[]>(value);
		}
	}

	[DefaultValue(false)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool UseSharedSettings
	{
		get
		{
			return useSharedSettings;
		}
		set
		{
			useSharedSettings = value;
		}
	}

	[ClientPropertyName("resultsPageAddress")]
	[DefaultValue(null)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string ResultsPageAddress
	{
		get
		{
			return resultsPageAddress;
		}
		set
		{
			resultsPageAddress = value;
		}
	}

	[ClientPropertyName("showAdvancedLink")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchBox_DisplayAdvSearchLink", "", "SearchBox_DisplayAdvSearchLink_ToolTip")]
	[WebBrowsable(true)]
	public bool ShowAdvancedLink
	{
		get
		{
			return showAdvancedLink;
		}
		set
		{
			showAdvancedLink = value;
		}
	}

	[ClientPropertyName("allowEmptySearch")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool AllowEmptySearch
	{
		get
		{
			return allowEmptySearch;
		}
		set
		{
			allowEmptySearch = value;
		}
	}

	[ClientPropertyName("advancedSearchPageAddress")]
	[DefaultValue("advanced.aspx")]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string AdvancedSearchPageAddress
	{
		get
		{
			return advancedSearchPageAddress;
		}
		set
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				if (!string.IsNullOrEmpty(value))
				{
					if (!SPUrlUtility.IsProtocolAllowed(value))
					{
						throw new WebPartPageUserException(Microsoft.SharePoint.Portal.WebControls.SearchCommon.GetLocResourceString(LocStringId.SearchBox_ErrorURL));
					}
					advancedSearchPageAddress = value;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1417986u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Setting webpart property failed: {0}", ex.GetType());
				base.Messages.Add(new ControlMessage(null, MessageLevel.Error, -1, ex.GetType().ToString(), ex.Message, "", ex.StackTrace, ULS.CorrelationGetVisibleID().ToString(), showInEditModeOnly: false, showForViewerUsers: true, encodeDetails: true));
				throw ex;
			}
		}
	}

	[ClientPropertyName("showPreferencesLink")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchBox_DisplayPreferenceLink", "", "SearchBox_DisplayPreferenceLink_ToolTip")]
	[WebBrowsable(true)]
	public bool ShowPreferencesLink
	{
		get
		{
			return showPreferencesLink;
		}
		set
		{
			showPreferencesLink = value;
		}
	}

	[ClientPropertyName("showNavigation")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool ShowNavigation
	{
		get
		{
			return showNavigation;
		}
		set
		{
			showNavigation = value;
		}
	}

	[ClientPropertyName("showQuerySuggestions")]
	[DefaultValue(true)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool ShowQuerySuggestions
	{
		get
		{
			return showQuerySuggestions;
		}
		set
		{
			showQuerySuggestions = value;
		}
	}

	[ClientPropertyName("showPeopleNameSuggestions")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool ShowPeopleNameSuggestions
	{
		get
		{
			return showPeopleNameSuggestions;
		}
		set
		{
			showPeopleNameSuggestions = value;
		}
	}

	[ClientPropertyName("querySuggestionCount")]
	[DefaultValue(5)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public int QuerySuggestionCount
	{
		get
		{
			return querySuggestionCount;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange(value, "QuerySuggestionCount", 0, 30, UseWebPartPageUserException: true);
			querySuggestionCount = value;
		}
	}

	[ClientPropertyName("personalResultCount")]
	[DefaultValue(3)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public int PersonalResultCount
	{
		get
		{
			return personalResultCount;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange(value, "PersonalResultCount", 0, 30, UseWebPartPageUserException: true);
			personalResultCount = value;
		}
	}

	[ClientPropertyName("querySuggestionCompletionInterval")]
	[DefaultValue(100)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public int QuerySuggestionCompletionInterval
	{
		get
		{
			return querySuggestionCompletionInterval;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange(value, "QuerySuggestionCompletionInterval", 0, 5000, UseWebPartPageUserException: true);
			querySuggestionCompletionInterval = value;
		}
	}

	[ClientPropertyName("querySuggestionMinimumPrefixLength")]
	[DefaultValue(2)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public int QuerySuggestionMinimumPrefixLength
	{
		get
		{
			return querySuggestionMinimumPrefixLength;
		}
		set
		{
			DataVerification.ThrowIfOutOfRange(value, "QuerySuggestionMinimumPrefixLength", 0, 10, UseWebPartPageUserException: true);
			querySuggestionMinimumPrefixLength = value;
		}
	}

	[ClientPropertyName("serverInitialRender")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool ServerInitialRender
	{
		get
		{
			return RenderOnServer;
		}
		set
		{
			RenderOnServer = value;
		}
	}

	[ClientPropertyName("setFocusOnPageLoad")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool SetFocusOnPageLoad
	{
		get
		{
			return setFocusOnPageLoad;
		}
		set
		{
			setFocusOnPageLoad = value;
		}
	}

	[ClientPropertyName("updatePageTitle")]
	[DefaultValue(true)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public bool UpdatePageTitle
	{
		get
		{
			return updatePageTitle;
		}
		set
		{
			updatePageTitle = value;
		}
	}

	[ClientPropertyName("pageTitlePrefix")]
	[DefaultValue("")]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(true)]
	public string PageTitlePrefix
	{
		get
		{
			return pageTitlePrefix;
		}
		set
		{
			pageTitlePrefix = value;
		}
	}

	[ClientPropertyName("navigationNodes")]
	[DefaultValue(null)]
	[ExtenderControlProperty]
	[WebBrowsable(false)]
	public NavigationNode[] NavigationNodes
	{
		get
		{
			if (!showNavigation)
			{
				return null;
			}
			if (navigationNodes == null)
			{
				navigationNodes = NavigationNode.CurrentNavigationCollection;
			}
			return navigationNodes;
		}
	}

	[ClientPropertyName("msBeforeShowingProgress")]
	[DefaultValue(500)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public int MsBeforeShowingProgress
	{
		get
		{
			return msBeforeShowingProgress;
		}
		set
		{
			msBeforeShowingProgress = value;
		}
	}

	[ClientPropertyName("initialPrompt")]
	[DefaultValue(null)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string InitialPrompt
	{
		get
		{
			return initialPrompt;
		}
		set
		{
			initialPrompt = value;
		}
	}

	[ClientPropertyName("tryInplaceQuery")]
	[DefaultValue(true)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool TryInplaceQuery
	{
		get
		{
			return tryInplaceQuery;
		}
		set
		{
			tryInplaceQuery = value;
		}
	}

	[ClientPropertyName("maintainQueryState")]
	[DefaultValue(false)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool MaintainQueryState
	{
		get
		{
			return maintainQueryState;
		}
		set
		{
			maintainQueryState = value;
		}
	}

	[DefaultValue(0)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public int DefaultDropdownNodeId
	{
		get
		{
			if (defaultDropdownNodeId == 0)
			{
				return 0;
			}
			if (NavigationNodes != null && NavigationNodes.Any((NavigationNode n) => n.id == defaultDropdownNodeId))
			{
				return defaultDropdownNodeId;
			}
			return 0;
		}
		set
		{
			defaultDropdownNodeId = value;
		}
	}

	[ClientPropertyName("querySuggestionsSourceID")]
	[DefaultValue(null)]
	[ExtenderControlProperty]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string QuerySuggestionsSourceID
	{
		get
		{
			return querySuggestionsSourceID;
		}
		set
		{
			if (value == null || Guid.TryParse(value, out var _))
			{
				querySuggestionsSourceID = value;
			}
		}
	}

	public override bool DelayLoadTemplateScripts
	{
		get
		{
			if (base.AppManager != null && QueryGroupNames != null)
			{
				string[] array = QueryGroupNames;
				foreach (string key in array)
				{
					if (base.AppManager.QueryGroups.TryGetValue(key, out var value) && value != null && value.DataProvider != null && !value.DataProvider.DelayLoadTemplateScripts)
					{
						return false;
					}
				}
			}
			return true;
		}
	}

	public bool FurtherSharedSearchBoxSettingsCheckNeeded
	{
		get
		{
			return furtherSharedSearchBoxSettingsCheckNeeded;
		}
		set
		{
			furtherSharedSearchBoxSettingsCheckNeeded = value;
		}
	}

	private bool IsSitesPage(Uri uri)
	{
		if (uri != null)
		{
			return uri.AbsolutePath.EndsWith("/SOCIAL/SITES.ASPX", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	protected override void OnInit(EventArgs e)
	{
		LogWebPartEventForAllResultsQuery("OnInit", "Start");
		SearchUXMonitoredScope searchUXMonitoredScope = new SearchUXMonitoredScope((WebPart)(object)this, "SearchBoxScriptWebPart::OnInit");
		try
		{
			ShowMissingFeatureMessageIfNeeded();
			if (!ServerInitialRender && base.AppManager != null && !base.SkipUserPreferenceFetching)
			{
				base.AppManager.FetchServiceAppSettings();
			}
			base.OnInit(e);
		}
		finally
		{
			((IDisposable)searchUXMonitoredScope)?.Dispose();
		}
		LogWebPartEventForAllResultsQuery("OnInit", "End");
	}

	protected override void OnLoad(EventArgs e)
	{
		LogWebPartEventForAllResultsQuery("OnLoad", "Start");
		if (string.IsNullOrEmpty(base.RenderTemplateId))
		{
			base.RenderTemplateId = "~sitecollection/_catalogs/masterpage/Display Templates/Search/Control_SearchBox.js";
		}
		if (ServerInitialRender)
		{
			RegisterFrameworkScriptHelper();
		}
		base.OnLoad(e);
		LogWebPartEventForAllResultsQuery("OnLoad", "End");
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		LogWebPartEventForAllResultsQuery("OnPreRender", "Start");
		SearchUXMonitoredScope searchUXMonitoredScope = new SearchUXMonitoredScope((WebPart)(object)this, "SearchBoxScriptWebPart::OnPreRender");
		try
		{
			int num = 1;
			SPMonitoredScope val = new SPMonitoredScope("SearchBoxScriptWebPart.OnPreRender", 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(num) });
			try
			{
				ResolveSettings();
				base.OnPreRender(e);
				ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "sp.core.js", false);
				string text = "g_spPreFetchKeys.push('sp.core.js');";
				if (!SPPageContentManager.IsStartupScriptRegistered(((Control)(object)this).Page, typeof(SearchBoxScriptWebPart), "CoreJSLoadScriptKey"))
				{
					SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(SearchBoxScriptWebPart), "CoreJSLoadScriptKey", text);
				}
				if (UseOieQueryBox)
				{
					ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "Search.ClientControls.js", false);
					ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "strings.js", true);
					ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "sp.datetimeutil.js", false);
					ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "ms.querybox.strings.js", true);
					ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "querybox.all.js", false);
					CssRegistration.Register("ms-querybox.css");
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)searchUXMonitoredScope)?.Dispose();
		}
		LogWebPartEventForAllResultsQuery("OnPreRender", "End");
	}

	protected void LogSearchBoxDisplaySLAPI()
	{
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("WebTemplate", SPContext.Current.Web.WebTemplate);
			dictionary.Add("PageTemplate", ((Control)(object)this).Page.TemplateControl.ToString());
			SPSimpleUsageEventLog.WriteLog("QueryBoxDisplay", dictionary);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4293708u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "SLAPI::QueryBoxDisplay--Exception: {0}", ex.GetType());
		}
	}

	protected override void RenderWebPart(HtmlTextWriter output)
	{
		LogSearchBoxDisplaySLAPI();
		SearchUXMonitoredScope searchUXMonitoredScope = new SearchUXMonitoredScope((WebPart)(object)this, "SearchBoxScriptWebPart::RenderWebPart");
		try
		{
			if (ServerInitialRender)
			{
				if (UseOieQueryBoxOnSkyDrive)
				{
					string text = HttpEncodingUtility.HtmlAttributeEncode(base.CsrContainerId);
					if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SearchBoxPluginsPayToPlay))
					{
						output.Write("<div componentid=\"{0}\" id=\"{0}\"></div>", text);
					}
					else
					{
						output.Write("<div componentid=\"{0}\" id=\"{0}\" >", text);
						string value = "<div class=\"ms-querybox-input-section\"><input class=\"ms-querybox-input ms-querybox-keyboard-navigation-target\" id=\"" + text + "_input\" role=\"search\" type=\"text\" autocomplete=\"off\" /><button class=\"ms-querybox-search-icon\" type=\"button\"/></div><div class=\"ms-querybox-plugin-section\"></div>";
						output.Write(value);
						output.Write("</div>");
					}
					if (!SPPageContentManager.IsStartupScriptRegistered(((Control)(object)this).Page, ((object)this).GetType(), "QueryBox" + base.CsrContainerId))
					{
						SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "QueryBox" + base.CsrContainerId, GetQueryBoxInitScript());
					}
				}
				else
				{
					RenderWebPartOnServer(output);
				}
			}
			base.RenderWebPart(output);
		}
		finally
		{
			((IDisposable)searchUXMonitoredScope)?.Dispose();
		}
	}

	private void RenderWebPartOnServer(HtmlTextWriter output)
	{
		SPWeb web = SPContext.Current.Web;
		bool flag = NavigationNodes != null && NavigationNodes.Length > 1;
		string text = string.Empty;
		KeywordQueryReader instance = KeywordQueryReader.GetInstance(((Control)(object)this).Page);
		if (instance != null)
		{
			text = instance.Keywords;
		}
		string locResourceString = InitialPrompt;
		if (string.IsNullOrEmpty(locResourceString))
		{
			locResourceString = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_KeywordTextBoxToolTip_Text);
		}
		string text2 = "";
		if (string.IsNullOrWhiteSpace(text))
		{
			text = locResourceString;
			text2 = "ms-srch-sb-prompt ms-helperText";
		}
		string text3 = base.CsrContainerId + "_sboxdiv";
		string text4 = base.CsrContainerId + "_sbox";
		string text5 = base.CsrContainerId + "_NavButton";
		string text6 = base.CsrContainerId + "_AutoCompList";
		string text7 = base.CsrContainerId + "_NavDropdownList";
		string text8 = base.CsrContainerId + "_SearchLink";
		string text9 = "ms-srch-sbprogress";
		output.Write("<div componentid=\"{0}\" id=\"{0}\"><div id=\"SearchBox\" name=\"Control\"><div class=\"ms-srch-sb ms-srch-sb-border\" id=\"{1}\">", HttpEncodingUtility.HtmlAttributeEncode(base.CsrContainerId), HttpEncodingUtility.HtmlAttributeEncode(text3));
		output.Write("<input type=\"search\" ");
		if (RenderSearchBoxInLeftNav)
		{
			output.Write("style=\"width:122px;padding-left:5px;padding-top:2px;\" ");
		}
		output.Write("value=\"{0}\" maxlength=\"2048\" title=\"{1}\" id=\"{2}\" autocomplete=\"off\" autocorrect=\"off\" onkeypress=\"{3}\" onkeydown=\"{4}\" onfocus=\"{5}\" onblur=\"{6}\" class=\"ms-textSmall {7}\" role=\"combobox\" aria-owns=\"{8}\" aria-haspopup=\"true\" aria-autocomplete=\"list\" aria-expanded=\"false\" />", HttpEncodingUtility.HtmlAttributeEncode((text != null) ? text : ""), HttpEncodingUtility.HtmlAttributeEncode(locResourceString), HttpEncodingUtility.HtmlAttributeEncode(text4), "EnsureScriptFunc('Search.ClientControls.js', 'Srch.U', function() {if (Srch.U.isEnterKey(String.fromCharCode(event.keyCode))) {$find('" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.CsrContainerId) + "').search($get('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text4) + "').value);return Srch.U.cancelEvent(event);}})", "EnsureScriptFunc('Search.ClientControls.js', 'Srch.U', function() {var ctl = $find('" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.CsrContainerId) + "');ctl.activateDefaultQuerySuggestionBehavior();})", "EnsureScriptFunc('Search.ClientControls.js', 'Srch.U', function() {var ctl = $find('" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.CsrContainerId) + "');ctl.hidePrompt();ctl.setBorder(true);})", "EnsureScriptFunc('Search.ClientControls.js', 'Srch.U', function() {var ctl = $find('" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.CsrContainerId) + "'); if (ctl){ ctl.showPrompt(); ctl.setBorder(false);}})", HttpEncodingUtility.HtmlAttributeEncode(text2), HttpEncodingUtility.HtmlAttributeEncode(text6));
		string text10 = null;
		if (web != null)
		{
			text10 = SPUtility.GetThemedImageUrl(SPUtility.ConcatUrls("/", SPUtility.ConcatUrls(SPUtility.ContextLayoutsFolder, "images/searchresultui.png")), "searchresultui");
		}
		if (flag)
		{
			output.Write("<a title=\"{0}\" role=\"button\" id=\"{1}\" onclick=\"{2}\" href=\"{3}\" class=\"ms-srch-sb-navLink\" aria-label=\"{0}\" aria-expanded=\"false\" aria-haspopup=\"listbox\">", HttpEncodingUtility.HtmlAttributeEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_NavigationButtonToolTip_Text)), HttpEncodingUtility.HtmlAttributeEncode(text5), "EnsureScriptFunc('Search.ClientControls.js', 'Srch.U', function() {$find('" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.CsrContainerId) + "').activateDefaultNavigationBehavior();return Srch.U.cancelEvent(event);})", "javascript: {}");
			if (!string.IsNullOrEmpty(text10))
			{
				output.Write("<img src=\"{0}\" class=\"ms-srch-sb-navImg\" id=\"navImg\" alt=\"{1}\" />", HttpEncodingUtility.HtmlAttributeEncode(text10), HttpEncodingUtility.HtmlAttributeEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_NavigationButtonToolTip_Text)));
			}
			output.Write("</a>");
		}
		output.Write("<a title=\"{0}\" role=\"button\" class=\"ms-srch-sb-searchLink\" id=\"{1}\" onclick=\"{2}\" href=\"{3}\" aria-label=\"{0}\">", HttpEncodingUtility.HtmlAttributeEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_SearchButtonToolTip_Text)), HttpEncodingUtility.HtmlAttributeEncode(text8), "EnsureScriptFunc('Search.ClientControls.js', 'Srch.U', function() {$find('" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.CsrContainerId) + "').search($get('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text4) + "').value);})", "javascript: {}");
		if (!string.IsNullOrEmpty(text10))
		{
			output.Write("<img src=\"{0}\" class=\"ms-srch-sb-searchImg\" id=\"searchImg\" alt=\"{1}\" />", HttpEncodingUtility.HtmlAttributeEncode(text10), HttpEncodingUtility.HtmlAttributeEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_SearchButtonToolTip_Text)));
		}
		output.Write("</a>");
		if (ShowQuerySuggestions)
		{
			output.Write("<div class=\"ms-qSuggest-container ms-shadow\" id=\"AutoCompContainer\">");
			output.Write("<div id=\"{0}\" role=\"listbox\" aria-label=\"{1}\"></div>", HttpEncodingUtility.HtmlAttributeEncode(text6), SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_QuerySuggestions_AriaLabel)));
			output.Write("</div>");
		}
		if (flag)
		{
			output.Write("<div class=\"ms-qSuggest-container ms-shadow\" id=\"NavDropdownListContainer\">");
			output.Write("<div id=\"{0}\"></div>", HttpEncodingUtility.HtmlAttributeEncode(text7));
			output.Write("</div>");
		}
		output.Write("</div>");
		if (ShowAdvancedLink && !string.IsNullOrEmpty(AdvancedSearchPageAddress))
		{
			output.Write("<div class='ms-srch-sb-link'><a id='AdvancedLink' href='{0}'>{1}</a></div>", SPHttpUtility.HtmlUrlAttributeEncode(AdvancedSearchPageAddress), SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_AdvancedSearchText)));
		}
		if (ShowPreferencesLink)
		{
			string text11 = string.Empty;
			if (web != null)
			{
				text11 = SPUtility.ConcatUrls(SPUtility.ContextLayoutsFolder, "EditUserPref.aspx?Source=" + SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.OriginalString));
				text11 = SPUtility.ConcatUrls(web.ServerRelativeUrl, text11);
			}
			if (!string.IsNullOrEmpty(text11))
			{
				output.Write("<div class='ms-srch-sb-link'><a id='PreferencesLink' href='{0}'>{1}</a></div>", SPHttpUtility.HtmlUrlAttributeEncode(text11), SPHttpUtility.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_PreferencesText)));
			}
		}
		output.Write("</div>");
		output.Write("</div>");
		ScriptWebPartScriptBehaviorDescriptor scriptWebPartScriptBehaviorDescriptor = new ScriptWebPartScriptBehaviorDescriptor(ClientControlType, base.CsrContainerId);
		ScriptObjectBuilder.DescribeSimpleComponent(this, scriptWebPartScriptBehaviorDescriptor);
		string behaviorScript = scriptWebPartScriptBehaviorDescriptor.GetBehaviorScript();
		OnAfterSerializeToClient(new AfterSerializeToClientEventArgs(this));
		string text12 = "\r\n                    ExecuteOrDelayUntilScriptLoaded(\r\n                        function() \r\n                        {\r\n                            if ($isNull($find('" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.CsrContainerId) + "')))\r\n                            {\r\n                                var sb = " + behaviorScript + "\r\n                                sb.activate('" + SPHttpUtility.EcmaScriptStringLiteralEncode(locResourceString) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text4) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text3) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text5) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text6) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text7) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text8) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text9) + "', '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text2) + "');\r\n                            }\r\n                        }, 'Search.ClientControls.js');";
		if (SetFocusOnPageLoad)
		{
			Guid guid = Guid.NewGuid();
			string text13 = text12;
			text12 = text13 + "\r\n                        function initSearchBox" + guid.ToString("N") + "() {\r\n                            $get('" + SPHttpUtility.EcmaScriptStringLiteralEncode(text4) + "').focus();\r\n                        }\r\n                        _spBodyOnLoadFunctionNames.push('initSearchBox" + guid.ToString("N") + "');";
		}
		if (!SPPageContentManager.IsStartupScriptRegistered(((Control)(object)this).Page, ((object)this).GetType(), "SearchBoxScriptWebPart" + text4))
		{
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "SearchBoxScriptWebPart" + text4, text12);
		}
	}

	protected override void RegisterFrameworkScript()
	{
		RegisterFrameworkScriptHelper();
		base.RegisterFrameworkScript();
	}

	protected override void Render(HtmlTextWriter writer)
	{
		LogWebPartEventForAllResultsQuery("Render", "Start");
		((WebPart)this).Render(writer);
		LogWebPartEventForAllResultsQuery("Render", "End");
	}

	public override ToolPart[] GetToolParts()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		return (ToolPart[])(object)new ToolPart[2]
		{
			new SearchBoxScriptToolPart(),
			(ToolPart)new WebPartToolPart()
		};
	}

	private void ResolveSettings()
	{
		if (UseSharedSettings)
		{
			SharedSearchBoxSettingsExtended sharedSearchBoxSettings = SearchCommon.GetSharedSearchBoxSettings();
			if (sharedSearchBoxSettings != null)
			{
				ResultsPageAddress = sharedSearchBoxSettings.ResultsPageAddress;
				ShowNavigation = sharedSearchBoxSettings.ShowNavigation;
				FurtherSharedSearchBoxSettingsCheckNeeded = sharedSearchBoxSettings.FurtherSharedSearchBoxSettingsCheckNeeded;
				ULS.SendTraceTag(2170882u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Using shared ResultsPageAddress '{0}'", "<PII this.ResultsPageAddress>");
			}
		}
		if (ShowNavigation)
		{
			NavigationNode[] array = NavigationNodes;
			int nodeId = DefaultDropdownNodeId;
			if (array != null && array.Length > 0)
			{
				NavigationNode navigationNode = array.FirstOrDefault((NavigationNode n) => n.id == nodeId);
				if (navigationNode != null && !string.IsNullOrEmpty(navigationNode.name) && !string.IsNullOrEmpty(navigationNode.url))
				{
					InitialPrompt = navigationNode.promptString;
					ResultsPageAddress = navigationNode.url;
					ULS.SendTraceTag(2170883u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Using navigtion node ResultsPageAddress '{0}'", "<PII this.ResultsPageAddress>");
				}
			}
		}
		if (string.IsNullOrEmpty(ResultsPageAddress))
		{
			ResultsPageAddress = SPUtility.ConcatUrls(SPUtility.WebRelativeUrlPrefix, SPUtility.ConcatUrls(SPUtility.ContextLayoutsFolder, "osssearchresults.aspx?u={contexturl}"));
			ULS.SendTraceTag(2170884u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Using fallback ResultsPageAddress '{0}'", "<PII this.ResultsPageAddress>");
		}
	}

	private void RegisterFrameworkScriptHelper()
	{
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "Search.ClientControls.js", false);
		if (ShowQuerySuggestions || ShowNavigation)
		{
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.Search.js", false);
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "ajaxtoolkit.js", false);
		}
	}

	private string GetQueryBoxInitScript()
	{
		ScriptWebPartScriptBehaviorDescriptor scriptWebPartScriptBehaviorDescriptor = new ScriptWebPartScriptBehaviorDescriptor(ClientControlType, base.CsrContainerId);
		ScriptObjectBuilder.DescribeSimpleComponent(this, scriptWebPartScriptBehaviorDescriptor);
		string behaviorScript = scriptWebPartScriptBehaviorDescriptor.GetBehaviorScript();
		OnAfterSerializeToClient(new AfterSerializeToClientEventArgs(this));
		string text = HttpEncodingUtility.HtmlAttributeEncode(base.CsrContainerId);
		string text2 = "if (Boolean(_spBodyOnLoadFunctions))\r\n                        {\r\n                            _spBodyOnLoadFunctions.push(function ()\r\n                            {\r\n                                var qbThat = this;\r\n                                SP.SOD.registerSodDep('querybox.all.js', 'Search.ClientControls.js');\r\n                                SP.SOD.registerSodDep('querybox.all.js', 'sharing.js');\r\n                                SP.SOD.registerSodDep('querybox.all.js', 'strings.js');\r\n                                SP.SOD.registerSodDep('querybox.all.js', 'sp.core.js');\r\n                                SP.SOD.registerSodDep('querybox.all.js', 'sp.datetimeutil.js');\r\n                                SP.SOD.registerSodDep('querybox.all.js', 'ms.querybox.strings.js');\r\n\r\n                                var qbSetGlobalNamespaces = function()\r\n                                {\r\n                                    if((typeof MS !== 'undefined') && (typeof Rx !== 'undefined')){\r\n                                        SP.MS = MS;\r\n                                        SP.Rx = Rx;\r\n                                    }\r\n\r\n                                    if (typeof msf !== 'undefined') {\r\n                                        SP.msf = msf;\r\n                                    }\r\n\r\n                                    if((typeof SP.MS !== 'undefined') && (typeof SP.Rx !== 'undefined')){\r\n                                        MS = SP.MS;\r\n                                        Rx = SP.Rx;\r\n                                    }\r\n\r\n                                    if (typeof SP.msf !== 'undefined') {\r\n                                        msf = SP.msf;\r\n                                    }\r\n                                };";
		if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SearchBoxPluginsPayToPlay) || !SPUtility.IsCompatibilityLevel15Up)
		{
			text2 = text2 + "SP.SOD.executeFunc('querybox.all.js', 'MS.QueryBox.QueryBoxControl', function()\r\n                            {\r\n                                qbSetGlobalNamespaces();\r\n\r\n                                var sb = " + behaviorScript + ";\r\n                                qbThat.sb = sb;\r\n                                queryBoxControl = MS.QueryBox.QueryBoxConfigs.ConfigForOneDrive(sb);\r\n                            });";
		}
		else
		{
			string text3 = text2;
			text2 = text3 + "\r\n                        var queryBoxControl;\r\n\r\n                        var qbinputele = document.getElementById('" + text + "_input');\r\n                        SP.SOD.executeFunc(\r\n                            'ms.querybox.strings.js',\r\n                            'MS.QueryBox.Strings',\r\n                            function()\r\n                            {\r\n                                qbinputele.setAttribute('placeholder', MS.QueryBox.Strings.searchOneDrivePlaceholder);\r\n                        });\r\n\r\n                        var qbInit = function()\r\n                        {\r\n                            if (queryBoxControl)\r\n                                return;\r\n\r\n                            SP.QoS.WriteStart('queryboxPayToPlayStart');\r\n\r\n                            SP.SOD.executeFunc(\r\n                                'querybox.all.js',\r\n                                'MS.QueryBox.QueryBoxControl',\r\n                                function SODSetupOneDriveQueryBox() {\r\n                                    qbSetGlobalNamespaces();\r\n                                    var sb = " + behaviorScript + ";\r\n                                    queryBoxControl = MS.QueryBox.QueryBoxConfigs.ConfigForOneDrive(sb);\r\n                                    queryBoxControl.focus();\r\n                                    SP.QoS.WriteSuccess('queryboxPayToPlaySuccess');\r\n                            });\r\n                        };\r\n\r\n                        var qbele = document.getElementById('" + text + "');\r\n                        if (Boolean(qbele.addEventListener))\r\n                        {\r\n                            qbele.addEventListener('focus', qbInit, true);\r\n                        }\r\n                        else if(Boolean(qbele.attachEvent))\r\n                        {\r\n                            qbele.attachEvent('onkeyup', qbInit);\r\n                        }";
		}
		return text2 + "});};";
	}
}
