using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Search.Query.Gateway;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:SearchBoxEx")]
public class SearchBoxEx : WebPartLoc, IDesignTimeHtmlProvider, INamingContainer
{
	private enum DefaultScopeMode
	{
		DisplayGroupDefault,
		URLDefault,
		ContextualScopeDefault
	}

	public enum SearchBoxVisualMode
	{
		SearchCenterDefault,
		PortalPageDefault
	}

	private class PropertiesOverrideableBySite
	{
		private bool m_ShowScopesDropDown = true;

		private bool m_ShowScopesDropDownFromSite = true;

		private bool m_EnableContextualScoping;

		private bool m_EnableContextualScopingFromSite;

		private DefaultScopeMode m_DefaultScopeMode;

		private DefaultScopeMode m_DefaultScopeModeFromSite = DefaultScopeMode.ContextualScopeDefault;

		private string m_SearchResultPageUrl;

		private string m_SearchResultPageUrlFromSite = "/_layouts/OssSearchResults.aspx";

		private bool m_useSiteDropDownMode;

		internal bool ShowScopesDropDown
		{
			get
			{
				if (!UseSiteDropDownMode)
				{
					return m_ShowScopesDropDown;
				}
				return m_ShowScopesDropDownFromSite;
			}
		}

		internal bool EnableContextualScoping
		{
			get
			{
				if (!UseSiteDropDownMode)
				{
					return m_EnableContextualScoping;
				}
				return m_EnableContextualScopingFromSite;
			}
		}

		internal DefaultScopeMode DefaultScopeMode
		{
			get
			{
				if (!UseSiteDropDownMode)
				{
					return m_DefaultScopeMode;
				}
				return m_DefaultScopeModeFromSite;
			}
		}

		internal string SearchResultPageUrl
		{
			get
			{
				return m_SearchResultPageUrl;
			}
			set
			{
				SetSearchResultPageUrl(out m_SearchResultPageUrl, value);
			}
		}

		internal string EffectiveSearchResultPageUrl
		{
			get
			{
				if (!string.IsNullOrEmpty(SearchCenterUrl))
				{
					return StringUtils.ConcatUrls(SearchCenterUrl, DefaultResultsPage);
				}
				if (UseSiteDropDownMode && !string.IsNullOrEmpty(m_SearchResultPageUrlFromSite))
				{
					return m_SearchResultPageUrlFromSite;
				}
				if (!string.IsNullOrEmpty(m_SearchResultPageUrl))
				{
					return m_SearchResultPageUrl;
				}
				return StringUtils.ConcatUrls(SPContext.Current.Web.ServerRelativeUrl, "/_layouts/OSSSearchResults.aspx");
			}
		}

		internal bool UseSiteDropDownMode
		{
			get
			{
				return m_useSiteDropDownMode;
			}
			set
			{
				m_useSiteDropDownMode = value;
			}
		}

		internal DropDownModesEx DropDownModeFromSite
		{
			set
			{
				InterpretDropDownMode(value, out m_ShowScopesDropDownFromSite, out m_EnableContextualScopingFromSite, ref m_DefaultScopeModeFromSite);
			}
		}

		internal DropDownModesEx EffectiveDropDownMode
		{
			get
			{
				if (UseSiteDropDownMode)
				{
					return CalculateDropDownMode(m_ShowScopesDropDownFromSite, m_EnableContextualScopingFromSite, m_DefaultScopeModeFromSite);
				}
				return CalculateDropDownMode(m_ShowScopesDropDown, m_EnableContextualScoping, m_DefaultScopeMode);
			}
		}

		internal string SearchResultPageUrlFromSite
		{
			set
			{
				m_SearchResultPageUrlFromSite = value;
			}
		}

		public DropDownModesEx DropDownModeEx
		{
			get
			{
				return CalculateDropDownMode(m_ShowScopesDropDown, m_EnableContextualScoping, m_DefaultScopeMode);
			}
			set
			{
				InterpretDropDownMode(value, out m_ShowScopesDropDown, out m_EnableContextualScoping, ref m_DefaultScopeMode);
			}
		}

		internal string SearchCenterUrl { get; set; }

		internal string DefaultResultsPage { private get; set; }

		internal string ContextualSearchResultsUrl
		{
			get
			{
				string text = string.Empty;
				if (UseSiteDropDownMode && !string.IsNullOrEmpty(m_SearchResultPageUrlFromSite))
				{
					text = m_SearchResultPageUrlFromSite;
				}
				else if (!string.IsNullOrEmpty(m_SearchResultPageUrl))
				{
					text = m_SearchResultPageUrl;
				}
				if (string.IsNullOrEmpty(text) || string.Compare(text, "/_layouts/OSSSearchResults.aspx", StringComparison.OrdinalIgnoreCase) == 0)
				{
					text = StringUtils.ConcatUrls(SPContext.Current.Web.ServerRelativeUrl, "/_layouts/OSSSearchResults.aspx");
				}
				return text;
			}
		}

		internal bool UseSiteDefaults { get; set; }

		private static void SetSearchResultPageUrl(out string property, string value)
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			if ("SEARCH_HOME" == value)
			{
				property = "";
			}
			else
			{
				if (value != null && value.Length > 1000)
				{
					throw new WebPartPageUserException(string.Format(CultureInfo.CurrentCulture, SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ErrorChars), new object[2]
					{
						value.Length,
						(ushort)1000
					}));
				}
				if (!string.IsNullOrEmpty(value))
				{
					property = value;
				}
				else
				{
					property = null;
				}
			}
			if (!SPUrlUtility.IsProtocolAllowed(property))
			{
				property = "";
				if (SPContext.Current != null && !SPContext.Current.IsDesignTime)
				{
					throw new WebPartPageUserException(SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ErrorURL));
				}
			}
		}

		private static DropDownModesEx CalculateDropDownMode(bool showScopesDropDow, bool enableContextualScoping, DefaultScopeMode defaultScopeMode)
		{
			if (!showScopesDropDow)
			{
				if (enableContextualScoping)
				{
					return DropDownModesEx.HideScopeDD_DefaultContextual;
				}
				return DropDownModesEx.HideScopeDD;
			}
			switch (defaultScopeMode)
			{
			case DefaultScopeMode.DisplayGroupDefault:
				if (enableContextualScoping)
				{
					return DropDownModesEx.ShowDD;
				}
				return DropDownModesEx.ShowDD_NoContextual;
			case DefaultScopeMode.URLDefault:
				if (enableContextualScoping)
				{
					return DropDownModesEx.ShowDD_DefaultURL;
				}
				return DropDownModesEx.ShowDD_NoContextual_DefaultURL;
			case DefaultScopeMode.ContextualScopeDefault:
				return DropDownModesEx.ShowDD_DefaultContextual;
			default:
				return DropDownModesEx.ShowDD;
			}
		}

		private static void InterpretDropDownMode(DropDownModesEx mode, out bool showScopesDropDown, out bool enableContextualScoping, ref DefaultScopeMode defaultScopeMode)
		{
			switch (mode)
			{
			case DropDownModesEx.HideScopeDD:
				showScopesDropDown = false;
				enableContextualScoping = false;
				break;
			case DropDownModesEx.ShowDD:
				showScopesDropDown = true;
				enableContextualScoping = true;
				defaultScopeMode = DefaultScopeMode.DisplayGroupDefault;
				break;
			case DropDownModesEx.ShowDD_DefaultURL:
				showScopesDropDown = true;
				enableContextualScoping = true;
				defaultScopeMode = DefaultScopeMode.URLDefault;
				break;
			case DropDownModesEx.ShowDD_DefaultContextual:
				showScopesDropDown = true;
				enableContextualScoping = true;
				defaultScopeMode = DefaultScopeMode.ContextualScopeDefault;
				break;
			case DropDownModesEx.ShowDD_NoContextual:
				showScopesDropDown = true;
				enableContextualScoping = false;
				defaultScopeMode = DefaultScopeMode.DisplayGroupDefault;
				break;
			case DropDownModesEx.ShowDD_NoContextual_DefaultURL:
				showScopesDropDown = true;
				enableContextualScoping = false;
				defaultScopeMode = DefaultScopeMode.URLDefault;
				break;
			case DropDownModesEx.HideScopeDD_DefaultContextual:
				showScopesDropDown = false;
				enableContextualScoping = true;
				defaultScopeMode = DefaultScopeMode.ContextualScopeDefault;
				break;
			default:
				showScopesDropDown = false;
				enableContextualScoping = false;
				break;
			}
		}
	}

	protected const string PreferencesLink = "/_layouts/EditUserPref.aspx?Source=";

	private const string v3gosearchimg = "/_layouts/images/gosearch.gif";

	private const string v3gosearchimgrtl = "/_layouts/images/goRTL.gif";

	private const string v4gosearchimgbig = "/_layouts/images/gosearch30.png";

	private const string v4gosearchimghoverbig = "/_layouts/images/gosearchhover30.png";

	private const string v4gosearchimgrtlbig = "/_layouts/images/gosearchrtl30.png";

	private const string v4gosearchimghoverrtlbig = "/_layouts/images/gosearchrtlhover30.png";

	private const string v4gosearchimgsmall = "/_layouts/images/gosearch15.png";

	private const string v4gosearchimghoversmall = "/_layouts/images/gosearchhover15.png";

	private const string v4gosearchimgrtlsmall = "/_layouts/images/gosearchrtl15.png";

	private const string v4gosearchimghoverrtlsmall = "/_layouts/images/gosearchrtlhover15.png";

	private const string QueryWebServiceUrl = "/_vti_bin/search.asmx";

	private string m_strSelectedScope;

	private bool IsIE5Plus;

	protected TextBox m_searchKeyWordTextBox;

	protected DropDownList m_ddlScopes;

	protected HyperLinkLoc m_hlink;

	private SearchList<ScopeInformation> m_scopeCollection = new SearchList<ScopeInformation>();

	private bool m_scopeCollectionHasElements;

	private string m_strUniqueNamePrefix;

	internal QueryUIError m_error;

	protected string m_strKSFromPostOrGetOverride;

	private string m_strScopeFromGetOverride;

	private string m_strCtxScopeFromGetOverride;

	private string m_strSearchWithInUrlGetOverride;

	private HtmlInputHidden m_hdnAppendedQuery;

	private HtmlInputHidden m_hdnSearchWithinSiteUrl;

	private HtmlInputHidden m_hdnSearchWithinListUrl;

	private HtmlInputHidden m_hdnSearchWithinFolderUrl;

	private HtmlInputHidden m_hdnSearchPromptText;

	private SPContext m_context;

	private SPWeb m_contextWeb;

	private int m_uiVersion = 4;

	private bool m_bForceOnInit = true;

	private string m_strDefaultScope;

	private PropertiesOverrideableBySite _PropertiesOverrideableBySite;

	private string _BeforeDropDown;

	private int _DropDownWidth;

	private string _BeforeTextBox;

	private int _TextBoxWidth = 170;

	private string _AppQueryTerms;

	private string _AppQueryTermsLabel;

	private string _QueryPromptString;

	private bool _AppendToQuery = true;

	private bool _ShowAdvancedSearch;

	private bool _ShowPerferenceLink;

	private bool _ShowQuerySuggestions;

	private int _QuerySuggestionsMinimumPrefixLength = 2;

	private int _QuerySuggestionsCompletionInterval = 250;

	private int _QuerySuggestionsCompletionSetCount = 8;

	private string _GoImage = "/_layouts/images/gosearch.gif";

	private string _GoImageActive = "/_layouts/images/gosearch.gif";

	private string _GoImageRTL = "/_layouts/images/gosearch.gif";

	private string _GoImageActiveRTL = "/_layouts/images/gosearch.gif";

	private SearchBoxVisualMode _SearchBoxVisual = SearchBoxVisualMode.PortalPageDefault;

	private string _AdvancedSearchPageURL = "";

	private bool _DisplaySubmittedSearch = true;

	private string _SearchBoxTableClass = "ms-sbtable";

	private string _ScopeDisplayGroupName;

	private bool _inhibitCustomScopes;

	private bool _RegisterStyles = true;

	private bool _ShouldTakeFocusIfEmpty;

	protected bool NothingShouldBeRendered => !((WebPartLoc)this).UnderPortalSite;

	[Browsable(false)]
	public bool IsMysiteSearchBox { get; set; }

	protected virtual string DefaultResultsPage => "Results.aspx";

	[Browsable(false)]
	[Resources("SearchBox_DDMode", "SearchBox_ScopeDD", "SearchBox_DDMode_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public DropDownModes DropDownMode
	{
		get
		{
			DropDownModesEx dropDownModeEx = DropDownModeEx;
			DropDownModes dropDownModes = DropDownModes.ShowDD;
			return dropDownModeEx switch
			{
				DropDownModesEx.HideScopeDD => DropDownModes.HideScopeDD, 
				DropDownModesEx.ShowDD => DropDownModes.ShowDD, 
				DropDownModesEx.ShowDD_DefaultURL => DropDownModes.ShowDD_DefaultURL, 
				DropDownModesEx.ShowDD_DefaultContextual => DropDownModes.ShowDD_DefaultContextual, 
				DropDownModesEx.ShowDD_NoContextual => DropDownModes.ShowDD_NoContextual, 
				DropDownModesEx.ShowDD_NoContextual_DefaultURL => DropDownModes.ShowDD_NoContextual_DefaultURL, 
				DropDownModesEx.HideScopeDD_DefaultContextual => DropDownModes.HideScopeDD_DefaultContextual, 
				_ => DropDownModes.ShowDD, 
			};
		}
		set
		{
			DropDownModesEx dropDownModesEx = DropDownModesEx.ShowDD;
			DropDownModeEx = value switch
			{
				DropDownModes.DisplayScopeDD => DropDownModesEx.ShowDD, 
				DropDownModes.DisplayContextualScopeDD => DropDownModesEx.ShowDD_DefaultContextual, 
				DropDownModes.HideDD_useDefaultScope => DropDownModesEx.HideScopeDD, 
				DropDownModes.HideDD_NoScope => DropDownModesEx.HideScopeDD, 
				DropDownModes.HideScopeDD => DropDownModesEx.HideScopeDD, 
				DropDownModes.HideScopeDD_DefaultContextual => DropDownModesEx.HideScopeDD_DefaultContextual, 
				DropDownModes.ShowDD => DropDownModesEx.ShowDD, 
				DropDownModes.ShowDD_DefaultURL => DropDownModesEx.ShowDD_DefaultURL, 
				DropDownModes.ShowDD_DefaultContextual => DropDownModesEx.ShowDD_DefaultContextual, 
				DropDownModes.ShowDD_NoContextual => DropDownModesEx.ShowDD_NoContextual, 
				DropDownModes.ShowDD_NoContextual_DefaultURL => DropDownModesEx.ShowDD_NoContextual_DefaultURL, 
				_ => DropDownModesEx.ShowDD, 
			};
		}
	}

	[Browsable(true)]
	[Resources("SearchBox_DDMode", "SearchBox_ScopeDD", "SearchBox_DDMode_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public DropDownModesEx DropDownModeEx
	{
		get
		{
			return _PropertiesOverrideableBySite.DropDownModeEx;
		}
		set
		{
			_PropertiesOverrideableBySite.DropDownModeEx = value;
			m_bForceOnInit = true;
		}
	}

	internal static DropDownModesEx DefaultDropDownModeFromSite
	{
		get
		{
			SPContext current = SPContext.Current;
			if (current != null && current.Web.UIVersion <= 3)
			{
				return DropDownModesEx.ShowDD;
			}
			return DropDownModesEx.HideScopeDD_DefaultContextual;
		}
	}

	[DefaultValue(false)]
	[Resources("SearchBox_UseSiteDropDownMode", "", "SearchBox_UseSiteDropDownMode_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool UseSiteDropDownMode
	{
		get
		{
			return _PropertiesOverrideableBySite.UseSiteDropDownMode;
		}
		set
		{
			_PropertiesOverrideableBySite.UseSiteDropDownMode = value;
		}
	}

	[Browsable(true)]
	[DefaultValue("")]
	[Resources("SearchBox_DDLabel", "SearchBox_ScopeDD", "SearchBox_DDLabel_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string TextBeforeDropDown
	{
		get
		{
			return _BeforeDropDown;
		}
		set
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (value != null && value.Length > 300)
			{
				throw new WebPartPageUserException(string.Format(CultureInfo.CurrentCulture, SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ErrorChars), new object[2]
				{
					value.Length,
					(ushort)300
				}));
			}
			if (value != null && value.Length > 0)
			{
				_BeforeDropDown = value;
			}
			else
			{
				_BeforeDropDown = null;
			}
			m_bForceOnInit = true;
		}
	}

	[DefaultValue(0)]
	[Resources("SearchBox_DDWidth", "SearchBox_ScopeDD", "SearchBox_DDWidth_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int DropDownWidth
	{
		get
		{
			return _DropDownWidth;
		}
		set
		{
			int num = ((value <= 1000) ? value : 1000);
			num = ((num >= 0) ? num : 0);
			_DropDownWidth = num;
			m_bForceOnInit = true;
		}
	}

	[DefaultValue("")]
	[Resources("SearchBox_QueryTextBoxLabel", "SearchBox_QueryTextBox", "SearchBox_QueryTextBoxLabel_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string TextBeforeTextBox
	{
		get
		{
			return _BeforeTextBox;
		}
		set
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (value != null && value.Length > 300)
			{
				throw new WebPartPageUserException(string.Format(CultureInfo.CurrentCulture, SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ErrorChars), new object[2]
				{
					value.Length,
					(ushort)300
				}));
			}
			if (value != null && value.Length > 0)
			{
				_BeforeTextBox = value;
			}
			else
			{
				_BeforeTextBox = null;
			}
			m_bForceOnInit = true;
		}
	}

	[DefaultValue(170)]
	[Resources("SearchBox_QueryTextWidth", "SearchBox_QueryTextBox", "SearchBox_QueryTextWidth_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int TextBoxWidth
	{
		get
		{
			return _TextBoxWidth;
		}
		set
		{
			int num = ((value < 0 || value <= 1000) ? value : 1000);
			num = ((num >= 0) ? num : 0);
			_TextBoxWidth = num;
			m_bForceOnInit = true;
		}
	}

	[DefaultValue("")]
	[Resources("SearchBox_AppQueryTerms", "SearchBox_QueryTextBox", "SearchBox_AppQueryTerms_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string AppQueryTerms
	{
		get
		{
			return _AppQueryTerms;
		}
		set
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (value != null && value.Length > 500)
			{
				throw new WebPartPageUserException(string.Format(CultureInfo.CurrentCulture, SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ErrorChars), new object[2]
				{
					value.Length,
					(ushort)500
				}));
			}
			if (value != null && value.Length > 0)
			{
				_AppQueryTerms = value;
			}
			else
			{
				_AppQueryTerms = null;
			}
			m_bForceOnInit = true;
		}
	}

	[DefaultValue("")]
	[Resources("SearchBox_LowerTextBoxLabel", "SearchBox_QueryTextBox", "SearchBox_LowerTextBoxLabel_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string AppQueryTermsLabel
	{
		get
		{
			return _AppQueryTermsLabel;
		}
		set
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (value != null && value.Length > 300)
			{
				throw new WebPartPageUserException(string.Format(CultureInfo.CurrentCulture, SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ErrorChars), new object[2]
				{
					value.Length,
					(ushort)300
				}));
			}
			if (value != null && value.Length > 0)
			{
				_AppQueryTermsLabel = value;
			}
			else
			{
				_AppQueryTermsLabel = null;
			}
			m_bForceOnInit = true;
		}
	}

	private string InternalQueryPromptString
	{
		get
		{
			if (_QueryPromptString == null && !_PropertiesOverrideableBySite.ShowScopesDropDown && _PropertiesOverrideableBySite.DefaultScopeMode == DefaultScopeMode.ContextualScopeDefault)
			{
				return SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_QueryPrompString_SearchThisSite);
			}
			return _QueryPromptString;
		}
	}

	[DefaultValue("")]
	[Resources("SearchBox_QueryPromptString", "SearchBox_QueryTextBox", "SearchBox_QueryPromptString_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string QueryPromptString
	{
		get
		{
			return _QueryPromptString;
		}
		set
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (value != null && value.Length > 300)
			{
				throw new WebPartPageUserException(string.Format(CultureInfo.CurrentCulture, SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ErrorChars), new object[2]
				{
					value.Length,
					(ushort)300
				}));
			}
			if (value != null && value.Length > 0)
			{
				_QueryPromptString = value;
			}
			else
			{
				_QueryPromptString = null;
			}
			m_bForceOnInit = true;
		}
	}

	[DefaultValue(true)]
	[Resources("SearchBox_AppAdditionalTermsToQuery", "SearchBox_QueryTextBox", "SearchBox_AppAdditionalTermsToQuery_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool AppendToQuery
	{
		get
		{
			return _AppendToQuery;
		}
		set
		{
			_AppendToQuery = value;
			m_bForceOnInit = true;
		}
	}

	[DefaultValue(false)]
	[Resources("SearchBox_UseSiteDefaults", "", "SearchBox_UseSiteDefaults_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool UseSiteDefaults
	{
		get
		{
			return _PropertiesOverrideableBySite.UseSiteDefaults;
		}
		set
		{
			_PropertiesOverrideableBySite.UseSiteDefaults = value;
			m_bForceOnInit = true;
		}
	}

	[DefaultValue(false)]
	[Resources("SearchBox_DisplayAdvSearchLink", "", "SearchBox_DisplayAdvSearchLink_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowAdvancedSearch
	{
		get
		{
			return _ShowAdvancedSearch;
		}
		set
		{
			_ShowAdvancedSearch = value;
			m_bForceOnInit = true;
		}
	}

	[DefaultValue(false)]
	[Resources("SearchBox_DisplayPreferenceLink", "", "SearchBox_DisplayPreferenceLink_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowPerferenceLink
	{
		get
		{
			return _ShowPerferenceLink;
		}
		set
		{
			_ShowPerferenceLink = value;
			m_bForceOnInit = true;
		}
	}

	[DefaultValue(false)]
	[Resources("SearchBox_ShowQuerySuggestions", "SearchBox_QuerySuggestions", "SearchBox_ShowQuerySuggestions_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShowQuerySuggestions
	{
		get
		{
			return _ShowQuerySuggestions;
		}
		set
		{
			_ShowQuerySuggestions = value;
			m_bForceOnInit = true;
		}
	}

	[DefaultValue(2)]
	[Resources("SearchBox_QuerySuggestionsMinimumPrefixLength", "SearchBox_QuerySuggestions", "SearchBox_QuerySuggestionsMinimumPrefixLength_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int QuerySuggestionsMinimumPrefixLength
	{
		get
		{
			return _QuerySuggestionsMinimumPrefixLength;
		}
		set
		{
			if (value < 1)
			{
				_QuerySuggestionsMinimumPrefixLength = 1;
			}
			else if (value > 255)
			{
				_QuerySuggestionsMinimumPrefixLength = 255;
			}
			else
			{
				_QuerySuggestionsMinimumPrefixLength = value;
			}
			m_bForceOnInit = true;
		}
	}

	[DefaultValue(250)]
	[Resources("SearchBox_QuerySuggestionsCompletionInterval", "SearchBox_QuerySuggestions", "SearchBox_QuerySuggestionsCompletionInterval_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int QuerySuggestionsCompletionInterval
	{
		get
		{
			return _QuerySuggestionsCompletionInterval;
		}
		set
		{
			if (value < 50)
			{
				_QuerySuggestionsCompletionInterval = 50;
			}
			else if (value > 5000)
			{
				_QuerySuggestionsCompletionInterval = 5000;
			}
			else
			{
				_QuerySuggestionsCompletionInterval = value;
			}
			m_bForceOnInit = true;
		}
	}

	[DefaultValue(8)]
	[Resources("SearchBox_QuerySuggestionsCompletionSetCount", "SearchBox_QuerySuggestions", "SearchBox_QuerySuggestionsCompletionSetCount_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int QuerySuggestionsCompletionSetCount
	{
		get
		{
			return _QuerySuggestionsCompletionSetCount;
		}
		set
		{
			if (value < 0)
			{
				_QuerySuggestionsCompletionSetCount = 0;
			}
			else if (value > 20)
			{
				_QuerySuggestionsCompletionSetCount = 20;
			}
			else
			{
				_QuerySuggestionsCompletionSetCount = value;
			}
			m_bForceOnInit = true;
		}
	}

	[Resources("SearchBox_SearchButtonURL", "", "SearchBox_SearchButtonURL_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string GoImageUrl
	{
		get
		{
			return _GoImage;
		}
		set
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (value != null && value.Length > 1000)
			{
				throw new WebPartPageUserException(string.Format(CultureInfo.CurrentCulture, SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ErrorChars), new object[2]
				{
					value.Length,
					(ushort)1000
				}));
			}
			if (!string.IsNullOrEmpty(value))
			{
				_GoImage = value;
			}
			else
			{
				_GoImage = null;
			}
			m_bForceOnInit = true;
		}
	}

	[Resources("SearchBox_SearchButtonActiveURL", "", "SearchBox_SearchButtonActiveURL_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string GoImageActiveUrl
	{
		get
		{
			return _GoImageActive;
		}
		set
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (value != null && value.Length > 1000)
			{
				throw new WebPartPageUserException(string.Format(CultureInfo.CurrentCulture, SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ErrorChars), new object[2]
				{
					value.Length,
					(ushort)1000
				}));
			}
			if (!string.IsNullOrEmpty(value))
			{
				_GoImageActive = value;
			}
			else
			{
				_GoImageActive = null;
			}
			m_bForceOnInit = true;
		}
	}

	[Resources("SearchBox_SearchButtonURL_RTL", "", "SearchBox_SearchButtonURL_RTL_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string GoImageUrlRTL
	{
		get
		{
			return _GoImageRTL;
		}
		set
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (value != null && value.Length > 1000)
			{
				throw new WebPartPageUserException(string.Format(CultureInfo.CurrentCulture, SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ErrorChars), new object[2]
				{
					value.Length,
					(ushort)1000
				}));
			}
			if (!string.IsNullOrEmpty(value))
			{
				_GoImageRTL = value;
			}
			else
			{
				_GoImageRTL = null;
			}
			m_bForceOnInit = true;
		}
	}

	[Resources("SearchBox_SearchButtonActiveURL_RTL", "", "SearchBox_SearchButtonActiveURL_RTL_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string GoImageActiveUrlRTL
	{
		get
		{
			return _GoImageActiveRTL;
		}
		set
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (value != null && value.Length > 1000)
			{
				throw new WebPartPageUserException(string.Format(CultureInfo.CurrentCulture, SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ErrorChars), new object[2]
				{
					value.Length,
					(ushort)1000
				}));
			}
			if (!string.IsNullOrEmpty(value))
			{
				_GoImageActiveRTL = value;
			}
			else
			{
				_GoImageActiveRTL = null;
			}
			m_bForceOnInit = true;
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public SearchBoxVisualMode SearchBoxVisual
	{
		get
		{
			return _SearchBoxVisual;
		}
		set
		{
			_SearchBoxVisual = value;
		}
	}

	[Resources("SearchBox_AdvancedSearchURL", "", "SearchBox_AdvancedSearchURL_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string AdvancedSearchPageURL
	{
		get
		{
			return _AdvancedSearchPageURL;
		}
		set
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			if (value != null && value.Length > 1000)
			{
				throw new WebPartPageUserException(string.Format(CultureInfo.CurrentCulture, SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ErrorChars), new object[2]
				{
					value.Length,
					(ushort)1000
				}));
			}
			if (!string.IsNullOrEmpty(value))
			{
				_AdvancedSearchPageURL = value;
			}
			else
			{
				_AdvancedSearchPageURL = null;
			}
			m_bForceOnInit = true;
			if (!SPUrlUtility.IsProtocolAllowed(_AdvancedSearchPageURL))
			{
				_AdvancedSearchPageURL = "";
				throw new WebPartPageUserException(SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ErrorURL));
			}
		}
	}

	[DefaultValue("SEARCH_HOME")]
	[Resources("SearchBox_TargetSearchURL", "", "SearchBox_TargetSearchURL_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string SearchResultPageURL
	{
		get
		{
			return _PropertiesOverrideableBySite.SearchResultPageUrl;
		}
		set
		{
			_PropertiesOverrideableBySite.SearchResultPageUrl = value;
			m_bForceOnInit = true;
		}
	}

	[DefaultValue(true)]
	[Resources("SearchBox_DisplaySubmittedSearch", "", "SearchBox_DisplaySubmittedSearch_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool DisplaySubmittedSearch
	{
		get
		{
			return _DisplaySubmittedSearch;
		}
		set
		{
			_DisplaySubmittedSearch = value;
			m_bForceOnInit = true;
		}
	}

	[Browsable(false)]
	[DefaultValue("ms-sbtable")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string SearchBoxTableClass
	{
		get
		{
			return _SearchBoxTableClass;
		}
		set
		{
			_SearchBoxTableClass = value;
			m_bForceOnInit = true;
		}
	}

	[Resources("SearchBox_ScopeDisplayGroup", "", "SearchBox_ScopeDisplayGroup_ToolTip")]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public string ScopeDisplayGroupName
	{
		get
		{
			return _ScopeDisplayGroupName;
		}
		set
		{
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			if (value != null)
			{
				if (value != null && value.Length > ScopesManager.MaxCharactersInName)
				{
					throw new WebPartPageUserException(string.Format(CultureInfo.CurrentCulture, SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ErrorChars), new object[2]
					{
						value.Length,
						ScopesManager.MaxCharactersInName
					}));
				}
				_ScopeDisplayGroupName = value;
				m_bForceOnInit = true;
			}
		}
	}

	private string InternalScopeDisplayGroupName
	{
		get
		{
			if (_inhibitCustomScopes)
			{
				return string.Empty;
			}
			return _ScopeDisplayGroupName;
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool RegisterStyles
	{
		get
		{
			return _RegisterStyles;
		}
		set
		{
			_RegisterStyles = value;
			m_bForceOnInit = true;
		}
	}

	[Browsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public bool ShouldTakeFocusIfEmpty
	{
		get
		{
			return _ShouldTakeFocusIfEmpty;
		}
		set
		{
			_ShouldTakeFocusIfEmpty = value;
			m_bForceOnInit = true;
		}
	}

	private ScopeDisplayGroupInformation ScopeDisplayGroup
	{
		get
		{
			ScopeCache current = ScopeCache.Current;
			if (current == null)
			{
				return null;
			}
			if (ScopeCache.Current.TryGetScopeDisplayGroup(SPContext.Current.Site.ID, InternalScopeDisplayGroupName, out var group))
			{
				return group;
			}
			return null;
		}
	}

	private static string QueryPromptStringApplyStyleScript(string varName)
	{
		return string.Format(CultureInfo.CurrentCulture, "if ({0}.className.indexOf('{1}') == -1) {0}.className += {0}.className?' {1}':'{1}';", new object[2] { varName, "s4-searchbox-QueryPrompt" });
	}

	private static string QueryPromptStringRemoveStyleScript(string varName)
	{
		return string.Format(CultureInfo.CurrentCulture, "if ({0}.className == '{1}') {0}.className = ''; else {0}.className = {0}.className.replace(' {1}','');", new object[2] { varName, "s4-searchbox-QueryPrompt" });
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string LoadResource(string strId)
	{
		return Microsoft.Office.Server.Search.StringResourceManager.GetStringByStringId(strId);
	}

	protected string PrefixPartSpecificID(string str)
	{
		return m_strUniqueNamePrefix + str;
	}

	private static string ResolveAlternateResultsUrl(string searchCenterBaseUrl, string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return null;
		}
		string text = url;
		if (!Uri.IsWellFormedUriString(text, UriKind.Absolute))
		{
			text = ((searchCenterBaseUrl == null) ? null : StringUtils.ConcatUrls(searchCenterBaseUrl, text));
		}
		return text;
	}

	internal static string GetDropDownModeDescription(DropDownModesEx mode)
	{
		string text = null;
		MemberInfo[] member = typeof(DropDownModesEx).GetMember(mode.ToString());
		object[] customAttributes = member[0].GetCustomAttributes(typeof(ResourcesAttribute), inherit: false);
		object obj = customAttributes[0];
		ResourcesAttribute val = (ResourcesAttribute)((obj is ResourcesAttribute) ? obj : null);
		string strId = ((val != null) ? val.Description : null);
		return Microsoft.Office.Server.Search.StringResourceManager.GetStringByStringId(strId);
	}

	internal static string GetScopeAlternateResultsPage(int scope)
	{
		try
		{
			ScopeInformation scope2 = null;
			ScopeCache current = ScopeCache.Current;
			if (current != null && current.TryGetSharedScope(scope, out scope2))
			{
				if (string.IsNullOrEmpty(scope2.AlternateResultsPage))
				{
					return "results.aspx";
				}
				return scope2.AlternateResultsPage;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1719022190u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception in SearchBoxEx::GetScopeAlternateResultsPage returning null. Stack trace:" + ex.ToString());
		}
		return null;
	}

	private void GetSiteDefaultsInner(PortalWebSiteMapNode rootWeb, SPSite site)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		SPWeb val = null;
		if (rootWeb == null && site != null)
		{
			val = site.RootWeb;
		}
		_PropertiesOverrideableBySite.DefaultResultsPage = DefaultResultsPage;
		string text = null;
		if (((Control)(object)this).Page is IPersonalPage || IsMysiteSearchBox)
		{
			SPWeb web = SPContext.Current.Web;
			if (web.WebTemplate.Equals("SPSPERS", StringComparison.OrdinalIgnoreCase) || web.WebTemplate.Equals("SPSMSITEHOST", StringComparison.OrdinalIgnoreCase))
			{
				SPServiceContext context = SPServiceContext.GetContext(web.Site);
				if (context != (SPServiceContext)null)
				{
					UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(context);
					if ((SPPersistedObject)(object)proxy != (SPPersistedObject)null)
					{
						text = proxy.GetSearchCenterUrl(ServerApplication.CurrentUrlZone, context);
					}
				}
			}
		}
		string text2 = null;
		string value = null;
		string text3 = null;
		if (rootWeb != null)
		{
			text2 = rootWeb.GetProperty((object)"SRCH_ENH_FTR_URL") as string;
			value = rootWeb.GetProperty((object)"SRCH_SITE_DROPDOWN_MODE") as string;
			text3 = rootWeb.GetProperty((object)"SRCH_TRAGET_RESULTS_PAGE") as string;
		}
		else if (val != null)
		{
			text2 = val.AllProperties["SRCH_ENH_FTR_URL"] as string;
			value = val.AllProperties["SRCH_SITE_DROPDOWN_MODE"] as string;
			text3 = val.AllProperties["SRCH_TRAGET_RESULTS_PAGE"] as string;
		}
		if (!string.IsNullOrEmpty(value))
		{
			_PropertiesOverrideableBySite.DropDownModeFromSite = (DropDownModesEx)Enum.Parse(typeof(DropDownModesEx), value);
		}
		else
		{
			_PropertiesOverrideableBySite.DropDownModeFromSite = DefaultDropDownModeFromSite;
		}
		if (!string.IsNullOrEmpty(text3))
		{
			_PropertiesOverrideableBySite.SearchResultPageUrlFromSite = text3;
		}
		if (_PropertiesOverrideableBySite.UseSiteDefaults)
		{
			text = text2;
			if (string.IsNullOrEmpty(text))
			{
				_inhibitCustomScopes = true;
			}
		}
		if (_ShowAdvancedSearch && string.IsNullOrEmpty(AdvancedSearchPageURL) && text != null)
		{
			_AdvancedSearchPageURL = StringUtils.ConcatUrls(text, "Advanced.aspx");
		}
		_PropertiesOverrideableBySite.SearchCenterUrl = text;
	}

	private void GetSiteDefaults()
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		if (!_PropertiesOverrideableBySite.UseSiteDefaults && !string.IsNullOrEmpty(_PropertiesOverrideableBySite.SearchResultPageUrl) && !_PropertiesOverrideableBySite.UseSiteDropDownMode && (!_ShowAdvancedSearch || !string.IsNullOrEmpty(_AdvancedSearchPageURL)))
		{
			return;
		}
		CodeToRunElevated val = null;
		if (((Control)(object)this).Page is IPersonalPage)
		{
			SPWeb web = SPContext.Current.Web;
			if (web.WebTemplate.Equals("SPSPERS", StringComparison.OrdinalIgnoreCase) || web.WebTemplate.Equals("SPSMSITEHOST", StringComparison.OrdinalIgnoreCase))
			{
				GetSiteDefaultsInner(null, null);
				return;
			}
		}
		string siteUrl = SPContext.Current.Site.Url;
		PortalSiteMapProvider val2 = null;
		PortalWebSiteMapNode val3 = null;
		try
		{
			val2 = PortalSiteMapProvider.WebSiteMapProvider;
			PortalSiteMapNode tryGetRootNode = val2.TryGetRootNode;
			val3 = (PortalWebSiteMapNode)(object)((tryGetRootNode is PortalWebSiteMapNode) ? tryGetRootNode : null);
		}
		catch
		{
		}
		if (val3 != null)
		{
			GetSiteDefaultsInner(val3, SPContext.Current.Site);
			return;
		}
		if (val == null)
		{
			val = (CodeToRunElevated)delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				SPSite val4 = new SPSite(siteUrl);
				try
				{
					GetSiteDefaultsInner(null, val4);
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
			};
		}
		SPSecurity.RunWithElevatedPrivileges(val);
	}

	public SearchBoxEx()
	{
		((WebPart)this).UseDefaultStyles = false;
		m_error = new QueryUIError();
		_PropertiesOverrideableBySite = new PropertiesOverrideableBySite();
		DropDownMode = DropDownModes.ShowDD;
		m_context = SPContext.Current;
		if (m_context != null)
		{
			m_contextWeb = m_context.Web;
		}
		if (m_contextWeb != null)
		{
			m_uiVersion = m_contextWeb.UIVersion;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override ToolPart[] GetToolParts()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected O, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		return (ToolPart[])(object)new ToolPart[2]
		{
			(ToolPart)new CustomPropertyToolPart(),
			(ToolPart)new WebPartToolPart()
		};
	}

	protected override void OnLoad(object sender, EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SearchBoxEx.OnLoad");
		try
		{
			((WebPartLoc)this).OnLoad(sender, e);
			((Control)(object)this).EnsureChildControls();
		}
		catch (Exception ex)
		{
			m_error.AddMessage(QueryUIError.ErrorLevel.Fatal, "");
			m_error.AddMessage(QueryUIError.ErrorLevel.Info, ex.ToString());
			ULS.SendTraceTag(1684943470u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception in SearchBoxEx::OnLoad:" + ex.GetType());
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void OnInit(object sender, EventArgs e)
	{
		((WebPartLoc)this).StopProcessingRequestIfNotNeeded();
		if (NothingShouldBeRendered)
		{
			return;
		}
		try
		{
			if (!((Control)this).DesignMode)
			{
				IsIE5Plus = SearchCommon.IsIE5Plus(((Control)(object)this).Page.Request.Browser);
				m_strUniqueNamePrefix = "S" + SearchCommon.HashString(((Control)(object)this).UniqueID) + "_";
				m_strKSFromPostOrGetOverride = ((Control)(object)this).Page.Request.QueryString["k"];
				m_strScopeFromGetOverride = ((Control)(object)this).Page.Request.QueryString["s"];
				m_strCtxScopeFromGetOverride = ((Control)(object)this).Page.Request.QueryString["cs"];
				m_strSearchWithInUrlGetOverride = ((Control)(object)this).Page.Request.QueryString["u"];
			}
			m_bForceOnInit = false;
		}
		catch (Exception ex)
		{
			m_error.AddMessage(QueryUIError.ErrorLevel.Fatal, "");
			m_error.AddMessage(QueryUIError.ErrorLevel.Info, ex.ToString());
			ULS.SendTraceTag(1684943471u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception in SearchBoxEx::OnInit:" + ex.GetType());
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		//IL_0dc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcc: Expected O, but got Unknown
		//IL_0ced: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf4: Expected O, but got Unknown
		//IL_0b79: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b80: Expected O, but got Unknown
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Expected O, but got Unknown
		//IL_060b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0612: Expected O, but got Unknown
		//IL_0eeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef2: Expected O, but got Unknown
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Expected O, but got Unknown
		((WebPartLoc)this).StopProcessingRequestIfNotNeeded();
		if (NothingShouldBeRendered)
		{
			return;
		}
		try
		{
			GetSiteDefaults();
			if (SPContext.Current != null && SPContext.Current.Site != null && ScopeDisplayGroupName == null && _PropertiesOverrideableBySite.ShowScopesDropDown)
			{
				_ScopeDisplayGroupName = Microsoft.Office.Server.Search.WebControls.SearchCommon.GetSearchDropDownDisplayGroupName(SPContext.Current.Site);
			}
			if (_AppQueryTerms != null)
			{
				m_hdnAppendedQuery = new HtmlInputHidden();
				m_hdnAppendedQuery.EnableViewState = false;
				m_hdnAppendedQuery.Value = _AppQueryTerms;
				((Control)(object)this).Controls.Add(m_hdnAppendedQuery);
			}
			ListItem liSite = null;
			ListItem liList = null;
			ListItem liFolder = null;
			ListItem listItem = null;
			HandleContextualScoping(ref liSite, ref liList, ref liFolder);
			if (_PropertiesOverrideableBySite.ShowScopesDropDown)
			{
				if (!string.IsNullOrEmpty(InternalScopeDisplayGroupName))
				{
					ScopeDisplayGroupInformation scopeDisplayGroup = ScopeDisplayGroup;
					if (scopeDisplayGroup != null)
					{
						foreach (ScopeInformation scope in scopeDisplayGroup.Scopes)
						{
							if (scope.IsReady)
							{
								m_scopeCollection.Add(scope);
							}
						}
					}
					m_scopeCollectionHasElements = m_scopeCollection.Count != 0;
					ScopeInformation scopeInformation = null;
					if (scopeDisplayGroup != null)
					{
						scopeInformation = scopeDisplayGroup.DefaultScope;
					}
					if (scopeInformation != null && scopeInformation.IsReady)
					{
						m_strDefaultScope = scopeInformation.Name;
					}
				}
				try
				{
					ScopeCache current2 = ScopeCache.Current;
					if (current2 != null && current2.TryGetRelatedSitesScope(SPContext.Current.Web.Site.ID, out var relatedSitesScope))
					{
						listItem = new ListItem(SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_RelatedSites_Label), HttpEncodingUtility.HtmlAttributeEncode(relatedSitesScope.Name));
					}
				}
				catch (Exception ex)
				{
					m_error.AddMessage(QueryUIError.ErrorLevel.Info, ex.ToString());
				}
			}
			int num = 0;
			int num2 = 0;
			int colsRest = 0;
			bool flag = SiteInfo.IsUICultureRTL;
			if (((Panel)(object)this).Direction == ContentDirection.RightToLeft)
			{
				flag = true;
			}
			if (m_uiVersion == 4 && SearchBoxVisual != SearchBoxVisualMode.SearchCenterDefault && (m_contextWeb.WebTemplate.Equals("SRCHCEN", StringComparison.OrdinalIgnoreCase) || m_contextWeb.WebTemplate.Equals("SRCHCENTERLITE", StringComparison.OrdinalIgnoreCase) || m_contextWeb.WebTemplate.Equals("SRCHCENTERFAST", StringComparison.OrdinalIgnoreCase)))
			{
				SearchBoxVisual = SearchBoxVisualMode.SearchCenterDefault;
			}
			Table table = new Table();
			((Control)(object)this).Controls.Add(table);
			if (m_uiVersion == 4 && SearchBoxVisual == SearchBoxVisualMode.PortalPageDefault)
			{
				table.Attributes.Add("class", _SearchBoxTableClass + " ms-sbtable-ex s4-search");
			}
			else
			{
				table.Attributes.Add("class", _SearchBoxTableClass + " ms-sbtable-ex");
			}
			table.Attributes.Add("cellpadding", "0");
			table.Attributes.Add("cellspacing", "0");
			TableRow tableRow = new TableRow();
			tableRow.Attributes.Add("class", "ms-sbrow");
			table.Rows.Add(tableRow);
			TableCell tableCell;
			if (_PropertiesOverrideableBySite.ShowScopesDropDown)
			{
				if (_BeforeDropDown != null)
				{
					tableCell = new TableCell();
					tableCell.Attributes.Add("class", "ms-sbcell ms-sbtext");
					LabelLoc val = new LabelLoc();
					((Label)(object)val).Text = _BeforeDropDown;
					if (_BeforeDropDown.Trim().Length != 0)
					{
						((WebControl)(object)val).ToolTip = _BeforeDropDown;
					}
					tableRow.Cells.Add(tableCell);
					tableCell.Controls.Add((Control)(object)val);
					((Control)(object)val).EnableViewState = false;
					((WebControl)(object)val).Style.Add("display", "block");
					num++;
				}
				tableCell = new TableCell();
				tableCell.Attributes.Add("class", "ms-sbscopes ms-sbcell");
				tableRow.Cells.Add(tableCell);
				m_ddlScopes = new DropDownList();
				m_ddlScopes.AutoPostBack = false;
				m_ddlScopes.ID = "SBScopesDDL";
				m_ddlScopes.Attributes.Add("class", "ms-sbscopes");
				m_ddlScopes.ToolTip = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_SearchScopeDropDownToolTip_Text);
				m_ddlScopes.EnableViewState = false;
				if (_DropDownWidth != 0)
				{
					m_ddlScopes.Style.Add("width", _DropDownWidth + "px");
				}
				if (liFolder != null)
				{
					m_ddlScopes.Items.Add(liFolder);
				}
				if (liList != null)
				{
					m_ddlScopes.Items.Add(liList);
				}
				if (liSite != null)
				{
					m_ddlScopes.Items.Add(liSite);
				}
				if (listItem != null)
				{
					m_ddlScopes.Items.Add(listItem);
				}
				string empty = string.Empty;
				if (m_scopeCollectionHasElements)
				{
					foreach (ScopeInformation item in m_scopeCollection)
					{
						string text = ResolveAlternateResultsUrl(_PropertiesOverrideableBySite.SearchCenterUrl, item.AlternateResultsPage);
						text = ((!string.IsNullOrEmpty(text)) ? GetAccessMappedUrl(text) : string.Empty);
						empty = SearchCommon.GetScopeDisplayName(item);
						ListItem listItem2 = new ListItem(empty, text);
						listItem2.Attributes.Add("scope", item.Name);
						m_ddlScopes.Items.Add(listItem2);
						if (_PropertiesOverrideableBySite.EnableContextualScoping && string.IsNullOrEmpty(m_strScopeFromGetOverride))
						{
							m_strScopeFromGetOverride = item.Name;
						}
					}
				}
				if (m_ddlScopes.Items.Count != 0)
				{
					tableCell.Controls.Add(m_ddlScopes);
				}
				else
				{
					LabelLoc val2 = new LabelLoc();
					((Label)(object)val2).Text = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_AllContentText);
					tableCell.Controls.Add((Control)(object)val2);
				}
				num++;
			}
			if (_BeforeTextBox != null && _BeforeTextBox.Length != 0)
			{
				tableCell = new TableCell();
				LabelLoc val3 = new LabelLoc();
				tableCell.Attributes.Add("class", "ms-sbcell ms-sbtext");
				((Label)(object)val3).Text = _BeforeTextBox;
				if (_BeforeTextBox.Trim().Length != 0)
				{
					((WebControl)(object)val3).ToolTip = _BeforeTextBox;
				}
				tableRow.Cells.Add(tableCell);
				tableCell.Controls.Add((Control)(object)val3);
				((Control)(object)val3).EnableViewState = false;
				((WebControl)(object)val3).Style.Add("display", "block");
				num2++;
			}
			string text2 = SearchCommon.TrimAndChopStringBySize(m_strKSFromPostOrGetOverride, 200 - ((_AppQueryTerms != null) ? _AppQueryTerms.Length : 0));
			tableCell = new TableCell();
			tableCell.Attributes.Add("class", "ms-sbcell");
			tableRow.Cells.Add(tableCell);
			m_searchKeyWordTextBox = new TextBox();
			m_searchKeyWordTextBox.Style.Add("width", _TextBoxWidth + "px");
			m_searchKeyWordTextBox.MaxLength = 200 - ((_AppQueryTerms != null) ? _AppQueryTerms.Length : 0);
			m_searchKeyWordTextBox.Attributes.Add("class", "ms-sbplain");
			tableCell.Controls.Add(m_searchKeyWordTextBox);
			m_searchKeyWordTextBox.ID = PrefixPartSpecificID("InputKeywords");
			string locResourceString = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_KeywordTextBoxToolTip_Text);
			m_searchKeyWordTextBox.Attributes.Add("alt", locResourceString);
			m_searchKeyWordTextBox.ToolTip = locResourceString;
			m_searchKeyWordTextBox.EnableViewState = false;
			m_searchKeyWordTextBox.Attributes.Add("onkeypress", string.Format(CultureInfo.CurrentCulture, "javascript: return {0}(event);", new object[1] { PrefixPartSpecificID("OSBEK") }));
			m_searchKeyWordTextBox.AccessKey = SearchCommon.GetLocResourceString(LocStringId.ResultMgmt_ToggleAdvControls_AccessKey);
			if (ShouldTakeFocusIfEmpty && string.IsNullOrEmpty(text2) && SPContext.Current != null && !SPContext.Current.IsDesignTime)
			{
				m_searchKeyWordTextBox.Focus();
			}
			if (ShowQuerySuggestions && ((Control)(object)this).Visible && ((WebControl)(object)this).Enabled)
			{
				UserPreference userPreference = null;
				try
				{
					userPreference = UserPreference.GetUserPreference();
				}
				catch (Exception ex2)
				{
					userPreference = null;
					ULS.SendTraceTag(1717645623u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Retrieving user preference failed in SearchBoxEx::CreateChildControls: {0}", ex2.GetType());
				}
				if (userPreference != null && userPreference.IsSettingEnabled(UserPreference.Settings.ShowPrequerySuggestion))
				{
					HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
					tableCell.Controls.Add(htmlGenericControl);
					htmlGenericControl.ID = "AutoCompContainer";
					htmlGenericControl.Attributes.Add("class", "srch-AutoCompContainer");
					HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("div");
					htmlGenericControl.Controls.Add(htmlGenericControl2);
					htmlGenericControl2.Attributes.Add("class", "srch-AutoCompDropImg");
					HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl("div");
					htmlGenericControl.Controls.Add(htmlGenericControl3);
					htmlGenericControl3.ID = "AutoCompList";
					m_searchKeyWordTextBox.Attributes.Add("autocomplete", "off");
					AutoCompleteExtender autoCompleteExtender = new AutoCompleteExtender();
					autoCompleteExtender.BehaviorID = "AutoCompBehavior" + m_searchKeyWordTextBox.ClientID;
					autoCompleteExtender.ID = "SearchBoxAutoComplete";
					autoCompleteExtender.TargetControlID = m_searchKeyWordTextBox.ID;
					autoCompleteExtender.MinimumPrefixLength = QuerySuggestionsMinimumPrefixLength;
					autoCompleteExtender.CompletionInterval = QuerySuggestionsCompletionInterval;
					autoCompleteExtender.EnableCaching = true;
					autoCompleteExtender.EnterKeyDownScript = PrefixPartSpecificID("Submit()");
					autoCompleteExtender.CompletionListElementID = htmlGenericControl3.ID;
					autoCompleteExtender.CompletionListCssClass = "srch-AutoCompList";
					autoCompleteExtender.CompletionListItemCssClass = "srch-AutoCompListItem";
					autoCompleteExtender.CompletionListHighlightedItemCssClass = "srch-AutoCompHListItem";
					if (SPUtility.ContextCompatibilityLevel >= 15)
					{
						autoCompleteExtender.PersonalResultCount = 0;
					}
					else
					{
						autoCompleteExtender.ServiceMethod = "GetQuerySuggestions";
						autoCompleteExtender.CompletionSetCount = QuerySuggestionsCompletionSetCount;
						autoCompleteExtender.ServiceIsSearchQuery = true;
						string servicePath = "/_vti_bin/search.asmx";
						if (SPContext.Current != null)
						{
							SPWeb web = SPContext.Current.Web;
							if (web != null && string.CompareOrdinal("/", web.ServerRelativeUrl) != 0)
							{
								servicePath = web.ServerRelativeUrl + "/_vti_bin/search.asmx";
							}
						}
						autoCompleteExtender.ServicePath = servicePath;
					}
					tableCell.Controls.Add(autoCompleteExtender);
				}
			}
			ImageLoc val4 = null;
			if (flag)
			{
				if (m_uiVersion == 4)
				{
					if (SearchBoxVisual == SearchBoxVisualMode.PortalPageDefault)
					{
						if (string.Compare(_GoImageRTL, "/_layouts/images/goRTL.gif", StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(_GoImageActiveRTL, "/_layouts/images/goRTL.gif", StringComparison.OrdinalIgnoreCase) == 0)
						{
							_GoImageRTL = "/_layouts/images/gosearchrtl15.png";
							_GoImageActiveRTL = "/_layouts/images/gosearchrtlhover15.png";
						}
					}
					else if ((string.Compare(_GoImageRTL, "/_layouts/images/goRTL.gif", StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(_GoImageActiveRTL, "/_layouts/images/goRTL.gif", StringComparison.OrdinalIgnoreCase) == 0) || (string.Compare(_GoImageRTL, "/_layouts/images/gosearchrtl15.png", StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(_GoImageActiveRTL, "/_layouts/images/gosearchrtlhover15.png", StringComparison.OrdinalIgnoreCase) == 0))
					{
						_GoImageRTL = "/_layouts/images/gosearchrtl30.png";
						_GoImageActiveRTL = "/_layouts/images/gosearchrtlhover30.png";
					}
				}
				if (_GoImageRTL != null && _GoImageRTL.Length > 0)
				{
					val4 = new ImageLoc();
					((Image)(object)val4).ImageUrl = _GoImageRTL;
					if (_GoImageActiveRTL != null && _GoImageActiveRTL.Length != 0)
					{
						((WebControl)(object)val4).Attributes.Add("onmouseover", "this.src='" + SPHttpUtility.EcmaScriptStringLiteralEncode(_GoImageActiveRTL) + "'");
						((WebControl)(object)val4).Attributes.Add("onmouseout", "this.src='" + SPHttpUtility.EcmaScriptStringLiteralEncode(_GoImageRTL) + "'");
						((WebControl)(object)val4).Attributes.Add("class", "srch-gosearchimg");
					}
				}
			}
			else
			{
				if (m_uiVersion == 4)
				{
					if (SearchBoxVisual == SearchBoxVisualMode.PortalPageDefault)
					{
						if (string.Compare(_GoImage, "/_layouts/images/gosearch.gif", StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(_GoImageActive, "/_layouts/images/gosearch.gif", StringComparison.OrdinalIgnoreCase) == 0)
						{
							_GoImage = "/_layouts/images/gosearch15.png";
							_GoImageActive = "/_layouts/images/gosearchhover15.png";
						}
					}
					else if ((string.Compare(_GoImage, "/_layouts/images/gosearch.gif", StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(_GoImageActive, "/_layouts/images/gosearch.gif", StringComparison.OrdinalIgnoreCase) == 0) || (string.Compare(_GoImage, "/_layouts/images/gosearch15.png", StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(_GoImageActive, "/_layouts/images/gosearchhover15.png", StringComparison.OrdinalIgnoreCase) == 0))
					{
						_GoImage = "/_layouts/images/gosearch30.png";
						_GoImageActive = "/_layouts/images/gosearchhover30.png";
					}
				}
				if (_GoImage != null && _GoImage.Length > 0)
				{
					val4 = new ImageLoc();
					((Image)(object)val4).ImageUrl = _GoImage;
					if (_GoImageActive != null && _GoImageActive.Length != 0)
					{
						((WebControl)(object)val4).Attributes.Add("onmouseover", "this.src='" + SPHttpUtility.EcmaScriptStringLiteralEncode(_GoImageActive) + "'");
						((WebControl)(object)val4).Attributes.Add("onmouseout", "this.src='" + SPHttpUtility.EcmaScriptStringLiteralEncode(_GoImage) + "'");
						((WebControl)(object)val4).Attributes.Add("class", "srch-gosearchimg");
					}
				}
			}
			if (val4 != null)
			{
				tableCell = new TableCell();
				tableCell.Attributes.Add("class", "ms-sbgo ms-sbcell");
				tableRow.Cells.Add(tableCell);
				string locResourceString2 = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_SearchButtonToolTip_Text);
				m_hlink = new HyperLinkLoc();
				m_hlink.AllowScriptInUrl = true;
				((WebControl)(object)m_hlink).ToolTip = locResourceString2;
				((Control)(object)m_hlink).ID = PrefixPartSpecificID("go");
				((Control)(object)m_hlink).EnableViewState = false;
				((WebControl)(object)val4).Attributes.Add("alt", locResourceString2);
				((WebControl)(object)val4).ToolTip = locResourceString2;
				((Control)(object)m_hlink).Controls.Add((Control)(object)val4);
				tableCell.Controls.Add((Control)(object)m_hlink);
			}
			CreateAdvanceSearchLink(tableRow, text2, ref colsRest);
			tableCell = new TableCell();
			tableCell.Attributes.Add("class", "ms-sbLastcell");
			tableRow.Cells.Add(tableCell);
			if (_AppQueryTermsLabel != null)
			{
				tableRow = new TableRow();
				table.Rows.Add(tableRow);
				if (num + num2 > 0)
				{
					tableCell = new TableCell();
					tableCell.ColumnSpan = num + num2;
					tableRow.Cells.Add(tableCell);
				}
				tableCell = new TableCell();
				tableCell.ColumnSpan = 3 + colsRest;
				tableRow.Cells.Add(tableCell);
				LabelLoc val5 = new LabelLoc();
				tableCell.Attributes.Add("class", "ms-sbtext ms-sbcell");
				((Label)(object)val5).Text = _AppQueryTermsLabel;
				tableCell.Controls.Add((Control)(object)val5);
				((Control)(object)val5).EnableViewState = false;
			}
		}
		catch (Exception ex3)
		{
			m_error.AddMessage(QueryUIError.ErrorLevel.Fatal, "");
			m_error.AddMessage(QueryUIError.ErrorLevel.Info, ex3.ToString());
			ULS.SendTraceTag(1684943472u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception in SearchBoxEx::CreateChildControls:" + ex3.GetType());
		}
	}

	private static bool IsInList()
	{
		bool result = false;
		SPList list = SPContext.Current.List;
		if (list != null && !list.NoCrawl && SPContext.Current.ItemId == 0)
		{
			result = true;
		}
		return result;
	}

	private bool IsInFolder()
	{
		if (SPContext.Current != null && !SPContext.Current.IsDesignTime && SPContext.Current.List != null && SPContext.Current.List.RootFolder != null)
		{
			string value = ((Control)(object)this).Page.Request.QueryString["RootFolder"];
			string serverRelativeUrl = SPContext.Current.List.RootFolder.ServerRelativeUrl;
			return serverRelativeUrl.Equals(value, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static HtmlInputHidden buildScopeHiddenInput(string valueText)
	{
		HtmlInputHidden htmlInputHidden = new HtmlInputHidden();
		htmlInputHidden.EnableViewState = false;
		htmlInputHidden.Value = valueText;
		return htmlInputHidden;
	}

	private void HandleContextualScoping(ref ListItem liSite, ref ListItem liList, ref ListItem liFolder)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		SPWeb val = null;
		try
		{
			SPMonitoredScope val2 = new SPMonitoredScope("SearchBoxEx.HandleContextualScoping");
			try
			{
				if (_PropertiesOverrideableBySite.EnableContextualScoping)
				{
					val = GetSpWeb();
					string text = string.Format(val.Locale, SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ThisSite_dropdown_text), new object[1] { val.Title });
					liSite = new ListItem(text, SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ThisSite_Label));
					m_hdnSearchWithinSiteUrl = buildScopeHiddenInput(val.Url);
					((Control)(object)this).Controls.Add(m_hdnSearchWithinSiteUrl);
					SPList val3 = null;
					string valueText = string.Empty;
					SPFolder val4 = null;
					string text2 = string.Empty;
					if (IsInList())
					{
						val3 = SPContext.Current.List;
					}
					else if (m_strCtxScopeFromGetOverride == SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ThisList_Label) && !string.IsNullOrEmpty(m_strSearchWithInUrlGetOverride))
					{
						val3 = val.GetList(m_strSearchWithInUrlGetOverride);
					}
					if (val3 != null)
					{
						valueText = StringUtils.ConcatUrls(val.Url, val3.RootFolder.Url);
						string text3 = string.Format(val.Locale, SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ThisList_dropdown_text), new object[1] { val3.Title });
						liList = new ListItem(text3, SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ThisList_Label));
					}
					m_hdnSearchWithinListUrl = buildScopeHiddenInput(valueText);
					((Control)(object)this).Controls.Add(m_hdnSearchWithinListUrl);
					string locResourceString = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ThisFolder_Label);
					if (IsInFolder())
					{
						text2 = new Uri(StringUtils.ConcatUrls(new Uri(val.Url).GetComponents(UriComponents.SchemeAndServer, UriFormat.SafeUnescaped), ((Control)(object)this).Page.Request.QueryString["RootFolder"])).ToString();
						val4 = val.GetFolder(text2);
					}
					else if (!string.IsNullOrEmpty(m_strCtxScopeFromGetOverride) && m_strCtxScopeFromGetOverride.StartsWith(locResourceString, StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(m_strSearchWithInUrlGetOverride))
					{
						val4 = val.GetFolder(m_strSearchWithInUrlGetOverride);
						text2 = m_strSearchWithInUrlGetOverride;
					}
					if (val4 != null)
					{
						string text4 = text2.Substring(text2.LastIndexOf("/", StringComparison.OrdinalIgnoreCase) + 1);
						string text5 = string.Format(val.Locale, SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ThisFolder_dropdown_text), new object[1] { text4 });
						liFolder = new ListItem(text5, locResourceString);
					}
					m_hdnSearchWithinFolderUrl = buildScopeHiddenInput(text2);
					((Control)(object)this).Controls.Add(m_hdnSearchWithinFolderUrl);
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			m_error.AddMessage(QueryUIError.ErrorLevel.Info, ex.ToString());
		}
	}

	private SPWeb GetSpWeb()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("SearchBoxEx.GetSpWeb");
		try
		{
			SPWeb val2 = null;
			if (!string.IsNullOrEmpty(m_strCtxScopeFromGetOverride) && !string.IsNullOrEmpty(m_strSearchWithInUrlGetOverride))
			{
				if (_PropertiesOverrideableBySite.EffectiveSearchResultPageUrl.EndsWith("/_layouts/OssSearchResults.aspx", StringComparison.OrdinalIgnoreCase))
				{
					val2 = SPContext.GetContext(HttpContext.Current).Web;
				}
				if (val2 == null)
				{
					SPSite val3;
					try
					{
						val3 = new SPSite(m_strSearchWithInUrlGetOverride);
					}
					catch (FileNotFoundException ex)
					{
						val3 = null;
						ULS.SendTraceTag(1718040948u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, string.Concat("The SearchBox was passed an invalid site url in the query parameter: url={", m_strSearchWithInUrlGetOverride, "} Exception Detail: message={", ex.GetType(), "} name={<PII ex.FileName>}"));
					}
					if (val3 != null)
					{
						val2 = val3.OpenWeb();
					}
				}
			}
			if (val2 == null)
			{
				if (((Control)(object)this).Page is MySitePublicWebPartPage)
				{
					Page page = ((Control)(object)this).Page;
					IPersonalPage val4 = (IPersonalPage)(object)((page is IPersonalPage) ? page : null);
					val2 = val4.PersonalWeb;
				}
				if (val2 == null)
				{
					val2 = SPContext.GetContext(HttpContext.Current).Web;
				}
				if (val2 == null)
				{
					throw new ArgumentNullException("SPSite is null. No contextual scopes will be added");
				}
			}
			return val2;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static string GetAccessMappedUrl(string url)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		string result = url;
		if (SPUrlUtility.IsUrlFull(url))
		{
			result = SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(new Uri(url), (SPUrlZone?)ServerApplication.CurrentUrlZone).ToString();
		}
		return result;
	}

	private string GetMetadataNavFilters()
	{
		SPList list = SPContext.Current.List;
		if (list == null)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		List<KeyValuePair<string, FilterOperation>> list2 = (List<KeyValuePair<string, FilterOperation>>)HttpContext.Current.Items["MOSS_CachedListViewFieldFilterOps"];
		SPFieldCollection fields = list.Fields;
		if (list2 != null && fields != null)
		{
			bool flag = false;
			bool flag2 = false;
			foreach (KeyValuePair<string, FilterOperation> item in list2)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(' ');
				}
				SPField fieldByInternalName = fields.GetFieldByInternalName(item.Key);
				if (fieldByInternalName.TypeAsString.Equals("TaxonomyFieldType", StringComparison.OrdinalIgnoreCase) || fieldByInternalName.TypeAsString.Equals("TaxonomyFieldTypeMulti", StringComparison.OrdinalIgnoreCase))
				{
					if (!flag2)
					{
						SearchServiceApplicationInfo searchServiceApplicationInfo = SearchResultsBaseWebPart.GetSearchServiceApplicationInfo();
						if (searchServiceApplicationInfo != null)
						{
							flag = searchServiceApplicationInfo.DefaultSearchProvider == SearchProvider.FASTSearch;
						}
						flag2 = true;
					}
					if (flag)
					{
						string text = item.Key.Replace("_", "");
						stringBuilder.Append("owstaxId");
						stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text));
						stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode("="));
						try
						{
							string refinementToken = RefinementUtil.GetRefinementToken("Current folder", "owstaxId", string.Concat("^\"owstaxId", text, "#", new Guid(item.Value.FilterValue), "\"$"));
							stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(refinementToken));
						}
						catch (ArgumentNullException)
						{
							ULS.SendTraceTag(1684943473u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Metadata navigation filter value on the list is null.");
						}
						catch (FormatException)
						{
							ULS.SendTraceTag(1684943474u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Metadata navigation filter contains invalid guid value.");
						}
					}
					else
					{
						stringBuilder.Append("owstaxId");
						stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(item.Key.Replace("_", "")));
						stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode("=#"));
						try
						{
							stringBuilder.Append(new Guid(item.Value.FilterValue).ToString());
						}
						catch (ArgumentNullException)
						{
							ULS.SendTraceTag(1714908785u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Metadata navigation filter value on the list is null.");
						}
						catch (FormatException)
						{
							ULS.SendTraceTag(1714908786u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "Metadata navigation filter contains invalid guid value.");
						}
					}
				}
				else if (item.Key.Equals("Modified", StringComparison.InvariantCultureIgnoreCase))
				{
					stringBuilder.Append("Write");
					if (item.Value.OperationType == "Geq")
					{
						stringBuilder.Append(">=");
					}
					else if (item.Value.OperationType == "Leq")
					{
						stringBuilder.Append("<=");
					}
					else
					{
						stringBuilder.Append("=");
					}
					stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode('"' + item.Value.FilterValue + '"'));
				}
			}
		}
		return stringBuilder.ToString();
	}

	internal virtual void CreateAdvanceSearchLink(TableRow row, string keyword, ref int colsRest)
	{
		bool flag = _ShowAdvancedSearch && !string.IsNullOrEmpty(_AdvancedSearchPageURL);
		if (!ShowPerferenceLink && !flag)
		{
			return;
		}
		TableCell tableCell = new TableCell();
		tableCell.Attributes.Add("class", "ms-sbcell ms-sblink");
		row.Cells.Add(tableCell);
		if (ShowPerferenceLink)
		{
			string text = "/_layouts/EditUserPref.aspx?Source=";
			if (SPContext.Current != null)
			{
				SPWeb web = SPContext.Current.Web;
				if (web != null && string.CompareOrdinal("/", web.ServerRelativeUrl) != 0)
				{
					text = web.ServerRelativeUrl + "/_layouts/EditUserPref.aspx?Source=";
				}
			}
			HyperLink hyperLink = new HyperLink();
			string locResourceString = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_PreferencesText);
			hyperLink.NavigateUrl = text + SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.OriginalString);
			hyperLink.ToolTip = locResourceString;
			hyperLink.Text = SPHttpUtility.HtmlEncode(locResourceString);
			hyperLink.ID = PrefixPartSpecificID("PreferencesLink");
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			htmlGenericControl.Controls.Add(hyperLink);
			tableCell.Controls.Add(htmlGenericControl);
		}
		if (flag)
		{
			bool flag2 = false;
			string empty = string.Empty;
			string accessMappedUrl = GetAccessMappedUrl(AdvancedSearchPageURL);
			Uri urlReferrer = HttpContext.Current.Request.UrlReferrer;
			Uri uri;
			try
			{
				uri = ((!((Control)this).DesignMode) ? new Uri(SPAlternateUrl.ContextUri, accessMappedUrl) : null);
			}
			catch (UriFormatException)
			{
				uri = null;
			}
			if (Uri.Compare(urlReferrer, uri, UriComponents.SchemeAndServer | UriComponents.Path, UriFormat.SafeUnescaped, StringComparison.OrdinalIgnoreCase) != 0)
			{
				empty = ((!string.IsNullOrEmpty(keyword)) ? (accessMappedUrl + "?k=" + SPHttpUtility.UrlKeyValueEncode(keyword)) : accessMappedUrl);
			}
			else
			{
				flag2 = true;
				empty = "javascript:history.back();";
			}
			string locResourceString2 = SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_AdvancedSearchText);
			LiteralControl literalControl = new LiteralControl();
			literalControl.Text = string.Format("<a id=\"{0}\" href=\"{1}\" title=\"{2}\">{3}</a>", HttpEncodingUtility.HtmlAttributeEncode(PrefixPartSpecificID("AdvSearchLink")), flag2 ? HttpEncodingUtility.HtmlAttributeEncode(empty) : SPHttpUtility.HtmlUrlAttributeEncode(empty), HttpEncodingUtility.HtmlAttributeEncode(locResourceString2), SPHttpUtility.HtmlEncode(locResourceString2));
			HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("div");
			htmlGenericControl2.Controls.Add(literalControl);
			tableCell.Controls.Add(htmlGenericControl2);
		}
		colsRest++;
	}

	private void SelectScopeInDropDownList()
	{
		m_strSelectedScope = GetDefaultScope();
		if (m_ddlScopes != null)
		{
			m_ddlScopes.SelectedIndex = 0;
			if (string.IsNullOrEmpty(m_strSelectedScope))
			{
				return;
			}
			for (int i = 0; i < m_ddlScopes.Items.Count; i++)
			{
				if (m_strSelectedScope == m_ddlScopes.Items[i].Text || m_strSelectedScope == m_ddlScopes.Items[i].Value)
				{
					m_ddlScopes.SelectedIndex = i;
					break;
				}
			}
		}
		else if (m_strSelectedScope != null)
		{
			m_ddlScopes = new DropDownList();
			m_ddlScopes.EnableViewState = false;
			string text = string.Empty;
			ScopeInformation scope = null;
			ScopeCache current = ScopeCache.Current;
			if (current != null && current.TryGetScope(SPContext.Current.Site.ID, m_strSelectedScope, out scope))
			{
				text = ((scope.AlternateResultsPage != null) ? ResolveAlternateResultsUrl(_PropertiesOverrideableBySite.SearchCenterUrl, scope.AlternateResultsPage) : "");
			}
			if (text == null)
			{
				text = string.Empty;
			}
			ListItem item = new ListItem(m_strSelectedScope, text);
			m_ddlScopes.Items.Add(item);
			m_ddlScopes.SelectedIndex = 0;
			((Control)(object)this).Controls.Add(m_ddlScopes);
			m_ddlScopes.Attributes.Add("style", "display:none");
		}
	}

	private string GetDefaultScope()
	{
		string result = null;
		switch (_PropertiesOverrideableBySite.DefaultScopeMode)
		{
		case DefaultScopeMode.DisplayGroupDefault:
			if (!string.IsNullOrEmpty(m_strDefaultScope))
			{
				result = (string.IsNullOrEmpty(m_strCtxScopeFromGetOverride) ? m_strDefaultScope : m_strCtxScopeFromGetOverride);
			}
			break;
		case DefaultScopeMode.URLDefault:
			if (!string.IsNullOrEmpty(m_strScopeFromGetOverride))
			{
				result = m_strScopeFromGetOverride;
			}
			else if (!string.IsNullOrEmpty(m_strCtxScopeFromGetOverride))
			{
				result = m_strCtxScopeFromGetOverride;
			}
			else if (!string.IsNullOrEmpty(m_strDefaultScope))
			{
				result = m_strDefaultScope;
			}
			break;
		case DefaultScopeMode.ContextualScopeDefault:
		{
			if (string.IsNullOrEmpty(m_strCtxScopeFromGetOverride) || string.IsNullOrEmpty(m_strSearchWithInUrlGetOverride))
			{
				break;
			}
			bool flag = m_strCtxScopeFromGetOverride == SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ThisSite_Label);
			bool flag2 = m_strCtxScopeFromGetOverride == SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ThisList_Label);
			bool flag3 = m_strCtxScopeFromGetOverride == SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ThisFolder_Label);
			result = m_strCtxScopeFromGetOverride;
			if (flag)
			{
				if (m_hdnSearchWithinSiteUrl == null)
				{
					m_hdnSearchWithinSiteUrl = new HtmlInputHidden();
					m_hdnSearchWithinSiteUrl.EnableViewState = false;
					((Control)(object)this).Controls.Add(m_hdnSearchWithinSiteUrl);
				}
				m_hdnSearchWithinSiteUrl.Value = m_strSearchWithInUrlGetOverride;
			}
			else if (flag2)
			{
				if (m_hdnSearchWithinListUrl == null)
				{
					m_hdnSearchWithinListUrl = new HtmlInputHidden();
					m_hdnSearchWithinListUrl.EnableViewState = false;
					((Control)(object)this).Controls.Add(m_hdnSearchWithinListUrl);
				}
				m_hdnSearchWithinListUrl.Value = m_strSearchWithInUrlGetOverride;
			}
			else if (flag3)
			{
				if (m_hdnSearchWithinFolderUrl == null)
				{
					m_hdnSearchWithinFolderUrl = new HtmlInputHidden();
					m_hdnSearchWithinFolderUrl.EnableViewState = false;
					((Control)(object)this).Controls.Add(m_hdnSearchWithinFolderUrl);
				}
				m_hdnSearchWithinFolderUrl.Value = m_strSearchWithInUrlGetOverride;
			}
			break;
		}
		default:
			if (!string.IsNullOrEmpty(m_strDefaultScope))
			{
				result = m_strDefaultScope;
			}
			break;
		}
		return result;
	}

	private void UpdateFavoriteIcon()
	{
		SPContext current = SPContext.Current;
		SPWeb val = null;
		if (current != null)
		{
			val = current.Web;
		}
		if (val == null || !val.WebTemplate.Equals("SRCHCENTERLITE", StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		SPShortcutIcon current2 = SPShortcutIcon.GetCurrent(((Control)(object)this).Page);
		if (current2 != null)
		{
			try
			{
				string url = val.Url;
				string empty = string.Empty;
				empty = (string.IsNullOrEmpty(url) ? "/_layouts/images/searchserver.ico" : ((!url.EndsWith("/", StringComparison.OrdinalIgnoreCase)) ? (url + "/_layouts/images/searchserver.ico") : (url + "_layouts/images/searchserver.ico")));
				Uri iconUrl = new Uri(empty);
				current2.IconUrl = iconUrl;
			}
			catch (UriFormatException ex)
			{
				ULS.SendTraceTag(1718051891u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Verbose, "setting the new favorite icon for MSS fails {0}", ex.GetType());
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1731229748u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Verbose, ex2.GetType().ToString());
			}
		}
	}

	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	protected override void OnPreRender(object sender, EventArgs e)
	{
		((WebPartLoc)this).StopProcessingRequestIfNotNeeded();
		if (NothingShouldBeRendered || m_error.IsFatal)
		{
			return;
		}
		if (m_bForceOnInit)
		{
			((Control)(object)this).Controls.Clear();
			m_hdnAppendedQuery = null;
			m_hdnSearchWithinFolderUrl = null;
			m_hdnSearchWithinListUrl = null;
			m_hdnSearchWithinSiteUrl = null;
			((Control)(object)this).OnInit(e);
			((Control)(object)this).CreateChildControls();
		}
		if (SearchHelper.IsSearchSKU)
		{
			UpdateFavoriteIcon();
		}
		try
		{
			ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "search.js", false);
			string text = null;
			if (_PropertiesOverrideableBySite.ShowScopesDropDown)
			{
				SelectScopeInDropDownList();
			}
			else if (_PropertiesOverrideableBySite.EffectiveDropDownMode == DropDownModesEx.HideScopeDD_DefaultContextual)
			{
				text = (IsInFolder() ? SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ThisFolder_Label) : ((!IsInList()) ? SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ThisSite_Label) : SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ThisList_Label)));
				if (!string.IsNullOrEmpty(text))
				{
					text = SPHttpUtility.EcmaScriptStringLiteralEncode(text);
				}
			}
			int num = 0;
			if (_DisplaySubmittedSearch && m_strKSFromPostOrGetOverride != null && m_strKSFromPostOrGetOverride.Length != 0)
			{
				m_searchKeyWordTextBox.Text = SearchCommon.TrimAndChopStringBySize(m_strKSFromPostOrGetOverride, 200 - ((_AppQueryTerms != null) ? _AppQueryTerms.Length : 0));
				num = 1;
			}
			if (InternalQueryPromptString != null)
			{
				if (num == 0)
				{
					m_searchKeyWordTextBox.Text = InternalQueryPromptString;
				}
				m_hdnSearchPromptText = new HtmlInputHidden();
				m_hdnSearchPromptText.EnableViewState = false;
				((Control)(object)this).Controls.Add(m_hdnSearchPromptText);
				m_hdnSearchPromptText.Value = num.ToString(NumberFormatInfo.CurrentInfo);
				string text2 = "document.getElementById('" + m_hdnSearchPromptText.ClientID + "').value";
				string format = "if ({0} =='0') {{this.value=''; " + QueryPromptStringRemoveStyleScript("this") + " {0}=1;}}";
				string format2 = "if (this.value =='') {{this.value='{1}'; " + QueryPromptStringApplyStyleScript("this") + " {0} = '0'}} else {{{0}='1';}}";
				m_searchKeyWordTextBox.Attributes.Add("onfocus", string.Format(CultureInfo.CurrentCulture, format, new object[1] { text2 }));
				m_searchKeyWordTextBox.Attributes.Add("onblur", string.Format(CultureInfo.CurrentCulture, format2, new object[2]
				{
					text2,
					SPHttpUtility.EcmaScriptStringLiteralEncode(InternalQueryPromptString)
				}));
			}
			string format3 = "'{0}',";
			string text3 = PrefixPartSpecificID("Submit");
			if (!SPPageContentManager.IsStartupScriptRegistered(((Control)(object)this).Page, text3))
			{
				StringBuilder stringBuilder = new StringBuilder(256);
				stringBuilder.Append("function SearchEnsureSOD() { EnsureScript('search.js',typeof(GoSearch)); } ");
				stringBuilder.Append("_spBodyOnLoadFunctionNames.push('SearchEnsureSOD');");
				stringBuilder.Append("function " + text3 + "() {");
				if (InternalQueryPromptString != null)
				{
					string text4 = "document.getElementById('" + m_hdnSearchPromptText.ClientID + "').value";
					string text5 = "document.getElementById('" + m_searchKeyWordTextBox.ClientID + "')";
					stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, "if ({0} == '0') {{ {1}.value=''; }}", new object[2] { text4, text5 }));
				}
				stringBuilder.Append("SearchEnsureSOD();");
				stringBuilder.Append("GoSearch(");
				stringBuilder.Append((m_hdnSearchPromptText == null) ? "null," : string.Format(CultureInfo.CurrentCulture, format3, new object[1] { m_hdnSearchPromptText.ClientID }));
				stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, format3, new object[1] { m_searchKeyWordTextBox.ClientID }));
				stringBuilder.Append((m_hdnAppendedQuery == null) ? "null," : string.Format(CultureInfo.CurrentCulture, format3, new object[1] { m_hdnAppendedQuery.ClientID }));
				stringBuilder.Append(_AppendToQuery ? "true," : "false,");
				stringBuilder.Append(_PropertiesOverrideableBySite.ShowScopesDropDown ? "true," : "false,");
				stringBuilder.Append((m_ddlScopes == null) ? "null," : string.Format(CultureInfo.CurrentCulture, format3, new object[1] { m_ddlScopes.ClientID }));
				stringBuilder.Append((m_hdnSearchWithinSiteUrl == null) ? "null," : string.Format(CultureInfo.CurrentCulture, format3, new object[1] { m_hdnSearchWithinSiteUrl.ClientID }));
				stringBuilder.Append((m_hdnSearchWithinListUrl == null) ? "null," : string.Format(CultureInfo.CurrentCulture, format3, new object[1] { m_hdnSearchWithinListUrl.ClientID }));
				stringBuilder.Append((m_hdnSearchWithinFolderUrl == null) ? "null," : string.Format(CultureInfo.CurrentCulture, format3, new object[1] { m_hdnSearchWithinFolderUrl.ClientID }));
				stringBuilder.Append(string.IsNullOrEmpty(text) ? "null," : string.Format(CultureInfo.CurrentCulture, format3, new object[1] { text }));
				stringBuilder.Append("'");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(_PropertiesOverrideableBySite.EffectiveSearchResultPageUrl));
				stringBuilder.Append("', '");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ThisSite_Label)));
				stringBuilder.Append("','");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ThisList_Label)));
				stringBuilder.Append("', '");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_ThisFolder_Label)));
				stringBuilder.Append("', '");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.SearchBox_RelatedSites_Label)));
				stringBuilder.Append("', '");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(_PropertiesOverrideableBySite.ContextualSearchResultsUrl));
				stringBuilder.Append("', '");
				stringBuilder.Append("', '");
				stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(SearchCommon.GetLocResourceString(Microsoft.Office.Server.Search.LocStringId.Search_Missing_Keywords)));
				stringBuilder.Append("');");
				if (InternalQueryPromptString != null)
				{
					string text6 = "document.getElementById('" + m_hdnSearchPromptText.ClientID + "').value";
					string text7 = "document.getElementById('" + m_searchKeyWordTextBox.ClientID + "')";
					stringBuilder.Append(string.Format(CultureInfo.CurrentCulture, "if ({0} == '0') {{ {1}.value='{2}'; }}", new object[3]
					{
						text6,
						text7,
						SPHttpUtility.EcmaScriptStringLiteralEncode(_QueryPromptString)
					}));
				}
				stringBuilder.Append("}");
				SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), text3, stringBuilder.ToString());
			}
			if (m_hlink != null)
			{
				m_hlink.NavigateUrl = "javascript:" + text3 + "()";
			}
			string key = PrefixPartSpecificID("sbScripts");
			if (!((Control)(object)this).Page.ClientScript.IsStartupScriptRegistered(key))
			{
				StringBuilder stringBuilder2 = new StringBuilder(1024);
				stringBuilder2.Append("<script type=\"text/javascript\" language=\"JavaScript\" >");
				stringBuilder2.Append("\r\n// append an onload event handler\r\nvar ");
				stringBuilder2.Append(PrefixPartSpecificID("_onload"));
				stringBuilder2.Append("= document.body.onload;\r\nif(typeof document.body.onload == 'function')\r\n{\r\n document.body.onload = function()\r\n {\r\n");
				stringBuilder2.Append(PrefixPartSpecificID("_onload"));
				stringBuilder2.Append("();        \r\n  document.getElementById('");
				stringBuilder2.Append(m_searchKeyWordTextBox.ClientID);
				stringBuilder2.Append("').name = 'InputKeywords';\r\n }\r\n}\r\nelse\r\n{\r\n document.body.onload = function()\r\n {\r\n  eval(");
				stringBuilder2.Append(PrefixPartSpecificID("_onload"));
				stringBuilder2.Append(");        \r\n  document.getElementById('");
				stringBuilder2.Append(m_searchKeyWordTextBox.ClientID);
				stringBuilder2.Append("').name = 'InputKeywords';\r\n }\r\n}\r\n");
				stringBuilder2.Append("\r\nfunction ");
				stringBuilder2.Append(PrefixPartSpecificID("OSBEK"));
				stringBuilder2.Append("(event1) { \r\n");
				stringBuilder2.Append(IsIE5Plus ? "var kCode = String.fromCharCode(event1.keyCode);\r\nif(kCode == \"\\n\" || kCode == \"\\r\")" : "if((event1.which == 10) || (event1.which == 13))");
				stringBuilder2.Append("\r\n{   \r\n");
				stringBuilder2.Append(text3 + "();");
				stringBuilder2.Append("return false;\r\n}\r\n}\r\n");
				if (InternalQueryPromptString != null)
				{
					stringBuilder2.Append("{ var searchTextBox = document.getElementById('");
					stringBuilder2.Append(m_searchKeyWordTextBox.ClientID);
					stringBuilder2.Append("');");
					stringBuilder2.Append(QueryPromptStringApplyStyleScript("searchTextBox"));
					stringBuilder2.Append(" }");
				}
				stringBuilder2.Append("// -->\r\n</script>");
				((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), key, stringBuilder2.ToString());
			}
			CssRegistration.Register("Themable/search.css");
			((WebPartLoc)this).OnPreRender(sender, e);
			string text8 = "\r\nvar myInputs = ctrl.getElementsByTagName('input');\r\nvar inpLength = myInputs.length;\r\nfor (var i = 0; i < inpLength; i++)\r\n{\r\n    var elem = myInputs[i];\r\n    switch(elem.id)\r\n    {\r\n" + ((m_hdnSearchWithinSiteUrl != null) ? ("\r\n        case '" + m_hdnSearchWithinSiteUrl.ClientID + "':\r\n            elem.value = data.SiteUrl;\r\n            break;\r\n") : string.Empty) + "\r\n" + ((m_hdnSearchWithinListUrl != null) ? ("\r\n        case '" + m_hdnSearchWithinListUrl.ClientID + "':\r\n            elem.value = data.ListUrl;\r\n            break;\r\n") : string.Empty) + "\r\n" + ((m_hdnSearchWithinFolderUrl != null) ? ("\r\n        case '" + m_hdnSearchWithinFolderUrl.ClientID + "':\r\n            elem.value = data.FolderUrl;\r\n            break;\r\n") : string.Empty) + "\r\n        case '" + m_searchKeyWordTextBox.ClientID + "':\r\n            elem.value = data.SearchBoxText;\r\n            break;\r\n" + ((m_hdnSearchPromptText != null) ? ("\r\n        case '" + m_hdnSearchPromptText.ClientID + "':\r\n            elem.value = data.PromptText;\r\n            break;\r\n") : string.Empty) + "\r\n    }\r\n}\r\n";
			string text9 = "{" + ((m_hdnSearchWithinSiteUrl != null && m_hdnSearchWithinListUrl != null && m_hdnSearchWithinFolderUrl != null) ? ("\"SiteUrl\" : \"" + m_hdnSearchWithinSiteUrl.Value + "\",\r\n\"ListUrl\" : \"" + m_hdnSearchWithinListUrl.Value + "\",\r\n\"FolderUrl\" : \"" + m_hdnSearchWithinFolderUrl.Value + "\",") : string.Empty) + "\"SearchBoxText\" : \"" + m_searchKeyWordTextBox.Text + "\"" + ((m_hdnSearchPromptText != null) ? (",\r\n\"PromptText\" : \"" + m_hdnSearchPromptText.Value + "\"\r\n") : string.Empty) + "\r\n}";
			MdsChromeControl.RegisterPageUpdateFunction(text8, (Control)(object)this);
			MdsChromeControl.RegisterPageUpdateJson(text9, (Control)(object)this);
		}
		catch (Exception ex)
		{
			m_error.AddMessage(QueryUIError.ErrorLevel.Fatal, "");
			m_error.AddMessage(QueryUIError.ErrorLevel.Info, ex.ToString());
			ULS.SendTraceTag(1684943475u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception in SearchBoxEx::OnPreRender:" + ex.GetType());
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		((WebPartLoc)this).StopProcessingRequestIfNotNeeded();
		if (NothingShouldBeRendered)
		{
			return;
		}
		if (m_error.IsFatal)
		{
			writer.Write(m_error.ToHtmlString());
			return;
		}
		try
		{
			writer.Write("<div id=\"SRSB\"> ");
			((WebPartLoc)this).RenderWebPart(writer);
			writer.Write("</div>");
		}
		catch (Exception ex)
		{
			m_error.AddMessage(QueryUIError.ErrorLevel.Fatal, "");
			m_error.AddMessage(QueryUIError.ErrorLevel.Info, ex.ToString());
			ULS.SendTraceTag(1684943476u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Exception in SearchBoxEx::RenderWebPart:" + ex.GetType());
			writer.Write(m_error.ToHtmlString());
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	string IDesignTimeHtmlProvider.GetDesignTimeHtml()
	{
		((Control)(object)this).EnsureChildControls();
		StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
		((WebPart)this).RenderWebPart(htmlTextWriter);
		return stringWriter.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void AfterDeserialize()
	{
		try
		{
			ULS.SendTraceTag(1684943477u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "SearchBoxEx AfterDeserialize begin");
			UnknownXmlElementCollection unknownXmlElements = ((WebPart)this).UnknownXmlElements;
			for (int num = ((CollectionBase)(object)unknownXmlElements).Count - 1; num >= 0; num--)
			{
				XmlElement xmlElement = unknownXmlElements[num];
				string text = (string.IsNullOrEmpty(xmlElement.Name) ? "null" : xmlElement.Name);
				string text2 = (string.IsNullOrEmpty(xmlElement.InnerXml) ? "null" : xmlElement.InnerXml);
				ULS.SendTraceTag(1684943478u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "SearchBoxEx AfterDeserialize property name {0} value {1}", xmlElement.Name, xmlElement.InnerXml);
				if (text == "DropDownMode")
				{
					switch (text2)
					{
					case "DisplayScopeDD":
						DropDownMode = DropDownModes.DisplayScopeDD;
						break;
					case "DisplayContextualScopeDD":
						DropDownMode = DropDownModes.DisplayContextualScopeDD;
						break;
					case "HideDD_useDefaultScope":
						DropDownMode = DropDownModes.HideDD_useDefaultScope;
						break;
					case "HideDD_NoScope":
						DropDownMode = DropDownModes.HideDD_NoScope;
						break;
					case "HideScopeDD":
						DropDownMode = DropDownModes.HideScopeDD;
						break;
					case "ShowDD":
						DropDownMode = DropDownModes.ShowDD;
						break;
					case "ShowDD_DefaultURL":
						DropDownMode = DropDownModes.ShowDD_DefaultURL;
						break;
					case "ShowDD_DefaultContextual":
						DropDownMode = DropDownModes.ShowDD_DefaultContextual;
						break;
					case "ShowDD_NoContextual":
						DropDownMode = DropDownModes.ShowDD_NoContextual;
						break;
					case "ShowDD_NoContextual_DefaultURL":
						DropDownMode = DropDownModes.ShowDD_NoContextual_DefaultURL;
						break;
					default:
						DropDownMode = DropDownModes.ShowDD;
						break;
					}
				}
				unknownXmlElements.Remove(xmlElement);
			}
			((WebPart)this).AfterDeserialize();
			ULS.SendTraceTag(1684943479u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Medium, "SearchBoxEx AfterDeserialize end");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684943480u, ULSCat.msoulscat_SPS_WebParts, ULSTraceLevel.Unexpected, "SearchBoxEx AfterDeserialize failed with the following error: " + ex.GetType());
			throw;
		}
	}

	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}
}
