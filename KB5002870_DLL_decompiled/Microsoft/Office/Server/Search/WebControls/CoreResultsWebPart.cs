using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:CoreResultsWebPart")]
public class CoreResultsWebPart : SearchResultsBaseWebPart
{
	private const string _PreviewWindowDefaultSize = "160";

	private const string ActionLinksWebpart = "ActionLinks";

	private const string LanguageNodeName = "language";

	private const short _CharactersPerSentence = 90;

	private string WebpartTypeName = string.Empty;

	internal QueryManager qdra;

	internal KeywordQueryReader queryReader;

	protected XmlDocument xmlResponseDoc;

	internal int errorId;

	protected bool bIsSrhdcError;

	protected bool bIsNoKeywordException;

	protected bool bForceOnInit = true;

	internal static char[] split = new char[1] { '?' };

	private string strCreateAlertMeFunc;

	private ResultSorting resultSorting;

	private string strUniqueNamePrefix;

	private StringCollection selectColumnsCollection;

	private Exception internalException;

	private int _ScopeID = -1;

	private string _Scope;

	private string _Location;

	private short _HighestResultPage = 1000;

	private string _sortXml = FS14SortProvider.DefaultFASTSearchSortXML;

	private ResultsView _DefaultSort;

	private SpellcheckMode _SpellcheckingMode = SpellcheckMode.Suggest;

	private string _QuerySideLanguage = "";

	private bool _EnableSimilarFind;

	private bool _EnableDocuementPreviewPowerPoint = true;

	private bool _EnableDocuementPreviewWord = true;

	private string _PreviewWindowSize = "160";

	private string _TotalNumberDocumentPreview = "10";

	private string _ConcurrentNumberDocumentPreview = "10";

	private ResubmitFlag _ResubmitFlag = ResubmitFlag.NoResubmit;

	private bool _displayDiscoveredDefinition = true;

	private bool _ShowLangPicker = true;

	private bool _ShowSearchResults = true;

	private bool _showActionLinks = true;

	private bool _ShowWindowsSearch = true;

	private bool _RelevanceView;

	private bool _DateView;

	private bool _DisplayAlertMeLink = true;

	private bool _DisplayRSSLink = true;

	private QueryId _qryID;

	private int _sharedPropertiesVersion = 3;

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public int ScopeID
	{
		get
		{
			return _ScopeID;
		}
		set
		{
			_ScopeID = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string Scope
	{
		get
		{
			return _Scope;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_Scope = value;
			bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string Location
	{
		get
		{
			return _Location;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				_Location = string.Empty;
			}
			else
			{
				_Location = value;
			}
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public short SentencesInSummary
	{
		get
		{
			return (short)(base.CharactersInSummary / 90 + ((base.CharactersInSummary % 90 != 0) ? 1 : 0));
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			if (value < 1 || value > 112)
			{
				ULS.SendTraceTag(1731291704u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRSentInSummary_Error));
				return;
			}
			if (SentencesInSummary != value)
			{
				base.CharactersInSummary = value * 90;
			}
			bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_CRHighestPage", "", "SearchResults_CRHighestPage_ToolTip")]
	[WebBrowsable(true)]
	public short HighestResultPage
	{
		get
		{
			return _HighestResultPage;
		}
		set
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			if (value < 1 || value > 10000)
			{
				throw new WebPartPageUserException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRHighestPage_Error));
			}
			_HighestResultPage = value;
			bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public ResultsView View
	{
		get
		{
			return DefaultSort;
		}
		set
		{
			DefaultSort = value;
		}
	}

	public string SortXml
	{
		get
		{
			return _sortXml;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_sortXml = value;
			bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public ResultsView DefaultSort
	{
		get
		{
			return _DefaultSort;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_DefaultSort = value;
			bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public SpellcheckMode SpellcheckingMode
	{
		get
		{
			return _SpellcheckingMode;
		}
		set
		{
			_SpellcheckingMode = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string QuerySideLanguage
	{
		get
		{
			return _QuerySideLanguage;
		}
		set
		{
			_QuerySideLanguage = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool EnableSimilarFind
	{
		get
		{
			return _EnableSimilarFind;
		}
		set
		{
			_EnableSimilarFind = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool EnableDocumentPreviewPowerPoint
	{
		get
		{
			return _EnableDocuementPreviewPowerPoint;
		}
		set
		{
			_EnableDocuementPreviewPowerPoint = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool EnableDocumentPreviewWord
	{
		get
		{
			return _EnableDocuementPreviewWord;
		}
		set
		{
			_EnableDocuementPreviewWord = value;
		}
	}

	public string PreviewWindowDefaultSize => "160";

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string PreviewWindowSize
	{
		get
		{
			return _PreviewWindowSize;
		}
		set
		{
			_PreviewWindowSize = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string TotalNumberDocumentPreview
	{
		get
		{
			return _TotalNumberDocumentPreview;
		}
		set
		{
			_TotalNumberDocumentPreview = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string ConcurrentNumberDocumentPreview
	{
		get
		{
			return _ConcurrentNumberDocumentPreview;
		}
		set
		{
			_ConcurrentNumberDocumentPreview = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public ResubmitFlag ResubmitFlag
	{
		get
		{
			return _ResubmitFlag;
		}
		set
		{
			_ResubmitFlag = value;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_CRDiscDef", "", "SearchResults_CRDiscDef_ToolTip")]
	[WebBrowsable(true)]
	public bool DisplayDiscoveredDefinition
	{
		get
		{
			return _displayDiscoveredDefinition;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_displayDiscoveredDefinition = value;
			bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool ShowLangPicker
	{
		get
		{
			return _ShowLangPicker;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_ShowLangPicker = value;
			bForceOnInit = true;
		}
	}

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string SelectColumns
	{
		get
		{
			return base.PropertiesToRetrieve;
		}
		set
		{
			if (!string.IsNullOrEmpty(value) && string.IsNullOrEmpty(base.PropertiesToRetrieve) && !base.UseLocationVisualization)
			{
				base.PropertiesToRetrieve = value;
			}
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_CRSearchResults", "", "SearchResults_CRSearchResults_ToolTip")]
	[WebBrowsable(true)]
	public bool ShowSearchResults
	{
		get
		{
			return _ShowSearchResults;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_ShowSearchResults = value;
			bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_CRActionLinks", "", "SearchResults_CRActionLinks_ToolTip")]
	[WebBrowsable(true)]
	public bool ShowActionLinks
	{
		get
		{
			return _showActionLinks;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_showActionLinks = value;
			bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool ShowWindowsSearch
	{
		get
		{
			return _ShowWindowsSearch;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_ShowWindowsSearch = value;
			bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool RelevanceView
	{
		get
		{
			return _RelevanceView;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_RelevanceView = value;
			bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool DateView
	{
		get
		{
			return _DateView;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_DateView = value;
			bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool DisplayAlertMeLink
	{
		get
		{
			return _DisplayAlertMeLink;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_DisplayAlertMeLink = value;
			bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool DisplayRSSLink
	{
		get
		{
			return _DisplayRSSLink;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_DisplayRSSLink = value;
			bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public QueryId QueryNumber
	{
		get
		{
			return _qryID;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_qryID = value;
			bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string MoreResultsText
	{
		get
		{
			return base.MoreLinkLabel;
		}
		set
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			WebPartPlatform.Current.DemandPermission();
			if (value != null && value.Length >= 300)
			{
				throw new WebPartPageUserException(string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_ErrorChars), value.Length, (ushort)300));
			}
			base.MoreLinkLabel = value;
			bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public string MoreResultsLink
	{
		get
		{
			return base.MoreLinkUrl;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			base.MoreLinkUrl = value;
			bForceOnInit = true;
		}
	}

	[DefaultValue(3)]
	[WebBrowsable(false)]
	[WebPartStorage(/*Could not decode attribute arguments.*/)]
	public int SharedPropertiesVersion
	{
		get
		{
			return _sharedPropertiesVersion;
		}
		set
		{
			_sharedPropertiesVersion = value;
		}
	}

	internal virtual string V3_S2_CRWP_XSL => "\r\n<xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" >\r\n<xsl:param name=\"ResultsBy\" />\r\n<xsl:param name=\"ViewByUrl\" />\r\n<xsl:param name=\"ViewByValue\" />\r\n<xsl:param name=\"IsNoKeyword\" />\r\n<xsl:param name=\"IsFixedQuery\" />\r\n<xsl:param name=\"ShowActionLinks\" />\r\n<xsl:param name=\"MoreResultsText\" />\r\n<xsl:param name=\"MoreResultsLink\" />\r\n<xsl:param name=\"CollapsingStatusLink\" />\r\n<xsl:param name=\"CollapseDuplicatesText\" />\r\n<xsl:param name=\"AlertMeLink\" />\r\n<xsl:param name=\"AlertMeText\" />\r\n<xsl:param name=\"SrchRSSText\" />\r\n<xsl:param name=\"SrchRSSLink\" />\r\n<xsl:param name=\"ShowMessage\" />\r\n<xsl:param name=\"IsThisListScope\" />\r\n<xsl:param name=\"DisplayDiscoveredDefinition\" select=\"True\" />\r\n<xsl:param name=\"NoFixedQuery\" />\r\n<xsl:param name=\"NoKeyword\" />\r\n<xsl:param name=\"NoResults\" />\r\n<xsl:param name=\"NoResults1\" />\r\n<xsl:param name=\"NoResults2\" />\r\n<xsl:param name=\"NoResults3\" />\r\n<xsl:param name=\"NoResults4\" />\r\n<xsl:param name=\"DefinitionIntro\" />\r\n\r\n<!-- When there is keywory to issue the search -->\r\n<xsl:template name=\"dvt_1.noKeyword\">\r\n  <span class=\"srch-description\">\r\n  <xsl:choose>\r\n  <xsl:when test=\"$IsFixedQuery\">\r\n      <xsl:value-of select=\"$NoFixedQuery\" />\r\n  </xsl:when>\r\n   <xsl:otherwise>\r\n      <xsl:value-of select=\"$NoKeyword\" />\r\n   </xsl:otherwise>\r\n  </xsl:choose>\r\n  </span>       \r\n</xsl:template>\r\n\r\n\r\n<!-- When empty result set is returned from search -->\r\n<xsl:template name=\"dvt_1.empty\">\r\n <div class=\"srch-sort\">\r\n  <xsl:if test=\"$AlertMeLink and $ShowActionLinks\">  \r\n    <span class=\"srch-alertme\" > <a href =\"{$AlertMeLink}\" id=\"CSR_AM1\" title=\"{$AlertMeText}\"><img style=\"vertical-align: middle;\" src=\"/_layouts/images/bell.gif\" alt=\"\" border=\"0\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$AlertMeText\" /></a>\r\n    </span>\r\n  </xsl:if>\r\n\r\n  <xsl:if test=\"string-length($SrchRSSLink) &gt; 0 and $ShowActionLinks\">     \r\n   <xsl:if test=\"$AlertMeLink\">  \r\n    |\r\n   </xsl:if>\r\n   <a type=\"application/rss+xml\" href =\"{$SrchRSSLink}\" title=\"{$SrchRSSText}\" id=\"SRCHRSSL\"><img style=\"vertical-align: middle;\" border=\"0\" src=\"/_layouts/images/rss.gif\" alt=\"\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$SrchRSSText\"/></a>\r\n  </xsl:if>\r\n </div>\r\n <br/> <br/>\r\n\r\n  <span class=\"srch-description\" id=\"CSR_NO_RESULTS\">\r\n   <xsl:value-of select=\"$NoResults\" />\r\n\r\n    <ol>\r\n    <li><xsl:value-of select=\"$NoResults1\" /></li>\r\n    <li><xsl:value-of select=\"$NoResults2\" /></li>\r\n    <li><xsl:value-of select=\"$NoResults3\" /></li>\r\n    <li><xsl:value-of select=\"$NoResults4\" /></li>\r\n    </ol>\r\n  </span>\r\n</xsl:template>\r\n\r\n\r\n<!-- Main body template. Sets the Results view (Relevance or date) options -->\r\n<xsl:template name=\"dvt_1.body\">\r\n  <div class=\"srch-results\">\r\n  <xsl:if test=\"$ShowActionLinks\">\r\n  <div class=\"srch-sort\"> <xsl:value-of select=\"$ResultsBy\" /> \r\n   <xsl:if test=\"$ViewByUrl\">  \r\n     | \r\n    <a href =\"{$ViewByUrl}\" id=\"CSR_RV\" title=\"{$ViewByValue}\">              \r\n     <xsl:value-of select=\"$ViewByValue\" />\r\n    </a>  \r\n   </xsl:if>\r\n   <xsl:if test=\"$AlertMeLink\">  \r\n     | \r\n    <span class=\"srch-alertme\" > <a href =\"{$AlertMeLink}\" id=\"CSR_AM2\" title=\"{$AlertMeText}\"><img style=\"vertical-align: middle;\" src=\"/_layouts/images/bell.gif\" alt=\"\" border=\"0\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$AlertMeText\" /></a>\r\n    </span>\r\n   </xsl:if>\r\n   <xsl:if test=\"string-length($SrchRSSLink) &gt; 0\">  \r\n     | \r\n     <a type=\"application/rss+xml\" href =\"{$SrchRSSLink}\" title=\"{$SrchRSSText}\" id=\"SRCHRSSL\"><img style=\"vertical-align: middle;\" border=\"0\" src=\"/_layouts/images/rss.gif\" alt=\"\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$SrchRSSText\"/></a>\r\n   </xsl:if>\r\n  </div>\r\n  <br /><br />\r\n  </xsl:if>\r\n  <xsl:apply-templates />\r\n\r\n  </div>  \r\n  <xsl:call-template name=\"DisplayMoreResultsAnchor\" />\r\n</xsl:template><!-- This template is called for each result -->\r\n<xsl:template match=\"Result\"> \r\n  <xsl:variable name=\"id\" select=\"id\"/>\r\n  <xsl:variable name=\"url\" select=\"url\"/>\r\n  <span class=\"srch-Icon\"> \r\n   <a href=\"{$url}\" id=\"{concat('CSR_IMG_',$id)}\" title=\"{$url}\">\r\n   <img align=\"absmiddle\" src=\"{imageurl}\" border=\"0\" alt=\"{imageurl/@imageurldescription}\" />\r\n   </a>\r\n  </span>\r\n  <span class=\"srch-Title\">\r\n   <a href=\"{$url}\" id=\"{concat('CSR_',$id)}\" title=\"{$url}\">\r\n    <xsl:choose>\r\n     <xsl:when test=\"hithighlightedproperties/HHTitle[. != '']\">\r\n         <xsl:call-template name=\"HitHighlighting\">\r\n          <xsl:with-param name=\"hh\" select=\"hithighlightedproperties/HHTitle\" /> \r\n         </xsl:call-template>   \r\n     </xsl:when>\r\n     <xsl:otherwise><xsl:value-of select=\"title\"/></xsl:otherwise> \r\n    </xsl:choose>\r\n   </a>\r\n    <br/> \r\n   </span>\r\n\r\n   <xsl:choose>\r\n     <xsl:when test=\"$IsThisListScope = 'True' and contentclass[. = 'STS_ListItem_PictureLibrary'] and picturethumbnailurl[. != '']\">\r\n       <div style=\"padding-top: 2px; padding-bottom: 2px;\">\r\n        <a href=\"{$url}\" id=\"{concat('CSR_P',$id)}\" title=\"{title}\">\r\n          <img src=\"{picturethumbnailurl}\" alt=\"\" />\r\n        </a>\r\n       </div>\r\n     </xsl:when>\r\n   </xsl:choose>\r\n   <div class=\"srch-Description\">\r\n    <xsl:choose>\r\n    <xsl:when test=\"hithighlightedsummary[. != '']\">\r\n       <xsl:call-template name=\"HitHighlighting\">\r\n          <xsl:with-param name=\"hh\" select=\"hithighlightedsummary\" /> \r\n       </xsl:call-template> \r\n    </xsl:when>   \r\n     <xsl:when test=\"description[. != '']\">\r\n        <xsl:value-of select=\"description\"/>     \r\n     </xsl:when>     \r\n    </xsl:choose>\r\n    </div >\r\n    <p class=\"srch-Metadata\">\r\n    <span class=\"srch-URL\">\r\n     <a href=\"{$url}\" id=\"{concat('CSR_U_',$id)}\" title=\"{$url}\" dir=\"ltr\">      \r\n      <xsl:choose>\r\n        <xsl:when test=\"hithighlightedproperties/HHUrl[. != '']\">\r\n           <xsl:call-template name=\"HitHighlighting\">\r\n              <xsl:with-param name=\"hh\" select=\"hithighlightedproperties/HHUrl\" /> \r\n           </xsl:call-template> \r\n        </xsl:when>\r\n       <xsl:otherwise><xsl:value-of select=\"url\"/></xsl:otherwise> \r\n      </xsl:choose>\r\n     </a>\r\n    </span>           \r\n     <xsl:call-template name=\"DisplaySize\">\r\n      <xsl:with-param name=\"size\" select=\"size\" />\r\n     </xsl:call-template>     \r\n     <xsl:call-template name=\"DisplayString\">\r\n      <xsl:with-param name=\"str\" select=\"author\" /> \r\n     </xsl:call-template>  \r\n     <xsl:call-template name=\"DisplayString\">\r\n      <xsl:with-param name=\"str\" select=\"write\" />\r\n     </xsl:call-template>     \r\n     <xsl:call-template name=\"DisplayCollapsingStatusLink\">\r\n        <xsl:with-param name=\"status\" select=\"collapsingstatus\"/>\r\n        <xsl:with-param name=\"urlEncoded\" select=\"urlEncoded\"/>\r\n        <xsl:with-param name=\"id\" select=\"concat('CSR_CS_',$id)\"/>\r\n     </xsl:call-template>        \r\n    </p>\r\n</xsl:template>\r\n\r\n<xsl:template name=\"HitHighlighting\"> \r\n <xsl:param name=\"hh\" /> \r\n <xsl:apply-templates select=\"$hh\"/> \r\n</xsl:template>\r\n\r\n<xsl:template match=\"ddd\"> \r\n  &#8230;  \r\n</xsl:template> \r\n<xsl:template match=\"c0\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c1\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c2\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c3\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c4\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c5\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c6\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c7\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c8\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c9\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n\r\n\r\n<!-- The size attribute for each result is prepared here -->\r\n<xsl:template name=\"DisplaySize\">\r\n  <xsl:param name=\"size\" /> \r\n  <xsl:if test='string-length($size) &gt; 0'>       \r\n   <xsl:if test=\"number($size) &gt; 0\">\r\n   -\r\n    <xsl:choose>\r\n     <xsl:when test=\"round($size div 1024) &lt; 1\"><xsl:value-of select=\"$size\" /> Bytes</xsl:when>\r\n     <xsl:when test=\"round($size div (1024 *1024)) &lt; 1\"><xsl:value-of select=\"round($size div 1024)\" />KB</xsl:when>\r\n     <xsl:otherwise><xsl:value-of select=\"round($size div (1024 * 1024))\"/>MB</xsl:otherwise>\r\n    </xsl:choose>    \r\n   </xsl:if>\r\n  </xsl:if>\r\n</xsl:template>\r\n\r\n\r\n\r\n<!-- A generic template to display string with non 0 string length (used for author and lastmodified time -->\r\n<xsl:template name=\"DisplayString\">\r\n  <xsl:param name=\"str\" />\r\n  <xsl:if test='string-length($str) &gt; 0'>   \r\n   - \r\n   <xsl:value-of select=\"$str\" /> \r\n  </xsl:if>\r\n</xsl:template>\r\n\r\n<!-- document collapsing link setup -->\r\n<xsl:template name=\"DisplayCollapsingStatusLink\">\r\n    <xsl:param name=\"status\"/>\r\n    <xsl:param name=\"urlEncoded\"/>\r\n    <xsl:param name=\"id\"/>\r\n    <xsl:if test=\"$CollapsingStatusLink\">\r\n      <xsl:choose>\r\n          <xsl:when test=\"$status=1\">\r\n              <br/>\r\n              <xsl:variable name=\"CollapsingStatusHref\" select=\"concat(substring-before($CollapsingStatusLink, '$$COLLAPSE_PARAM$$'), 'duplicates:&quot;', $urlEncoded, '&quot;', substring-after($CollapsingStatusLink, '$$COLLAPSE_PARAM$$'))\"/>\r\n              <span class=\"srch-dup\">\r\n              [<a href=\"{$CollapsingStatusHref}\" id=\"$id\" title=\"{$CollapseDuplicatesText}\">\r\n              <xsl:value-of select=\"$CollapseDuplicatesText\"/>\r\n              </a>]\r\n              </span>\r\n          </xsl:when>\r\n      </xsl:choose>\r\n    </xsl:if>\r\n</xsl:template><!-- The \"view more results\" for fixed query -->\r\n<xsl:template name=\"DisplayMoreResultsAnchor\">\r\n  <xsl:if test=\"$MoreResultsLink\">\r\n   <a href=\"{$MoreResultsLink}\" id=\"CSR_MRL\">\r\n    <xsl:value-of select=\"$MoreResultsText\"/> \r\n    </a>\r\n   </xsl:if>\r\n</xsl:template>\r\n\r\n<xsl:template match=\"All_Results/DiscoveredDefinitions\">\r\n  <xsl:variable name=\"FoundIn\" select=\"DDFoundIn\" />\r\n  <xsl:variable name=\"DDSearchTerm\" select=\"DDSearchTerm\" />\r\n  <xsl:if test=\"$DisplayDiscoveredDefinition = 'True' and string-length($DDSearchTerm) &gt; 0\">\r\n    <script language=\"javascript\">\r\n      function ToggleDefinitionSelection()\r\n      {\r\n        var selection = document.getElementById(\"definitionSelection\");\r\n        if (selection.style.display == \"none\")\r\n        {\r\n          selection.style.display = \"inline\";\r\n        }\r\n        else\r\n        {\r\n          selection.style.display = \"none\";\r\n        }\r\n      }\r\n    </script> \r\n    <div>\r\n      <a href=\"#\" onclick=\"ToggleDefinitionSelection(); return false;\">\r\n        <xsl:value-of select=\"$DefinitionIntro\" /><b><xsl:value-of select=\"$DDSearchTerm\"/></b></a>\r\n      <div id=\"definitionSelection\" class=\"srch-Description\" style=\"display:none;\">\r\n        <xsl:for-each select=\"DDefinitions/DDefinition\">\r\n          <br/>\r\n          <xsl:variable name=\"DDUrl\" select=\"DDUrl\" />\r\n          <xsl:value-of select=\"DDStart\"/>\r\n          <b>\r\n            <xsl:value-of select=\"DDBold\"/>\r\n          </b>\r\n          <xsl:value-of select=\"DDEnd\"/>\r\n          <br/>\r\n          <xsl:value-of select=\"$FoundIn\"/>\r\n          <a href=\"{$DDUrl}\">\r\n          <xsl:value-of select=\"DDTitle\"/> \r\n          </a>\r\n        </xsl:for-each>\r\n      </div>\r\n    </div>\r\n  </xsl:if>   \r\n</xsl:template>\r\n\r\n<!-- XSL transformation starts here -->\r\n<xsl:template match=\"/\">\r\n  <xsl:if test=\"$AlertMeLink\">  \r\n   <input type=\"hidden\" name=\"P_Query\" />\r\n   <input type=\"hidden\" name=\"P_LastNotificationTime\" />\r\n  </xsl:if>\r\n  <xsl:choose>\r\n   <xsl:when test=\"$IsNoKeyword = 'True'\" >\r\n    <xsl:call-template name=\"dvt_1.noKeyword\" />\r\n   </xsl:when>\r\n   <xsl:when test=\"$ShowMessage = 'True'\">\r\n     <xsl:call-template name=\"dvt_1.empty\" />\r\n   </xsl:when>\r\n   <xsl:otherwise>\r\n    <xsl:call-template name=\"dvt_1.body\"/>      \r\n   </xsl:otherwise>\r\n  </xsl:choose>\r\n</xsl:template> \r\n\r\n<!-- End of Stylesheet -->\r\n</xsl:stylesheet>\r\n        ";

	internal virtual string V3_S2_SAWP_XSL => "\r\n<xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" >\r\n<xsl:param name=\"ResultsBy\" />\r\n<xsl:param name=\"ViewByUrl\" />\r\n<xsl:param name=\"ViewByValue\" />\r\n<xsl:param name=\"IsNoKeyword\" />\r\n<xsl:param name=\"ShowActionLinks\" />\r\n<xsl:param name=\"AlertMeLink\" />\r\n<xsl:param name=\"AlertMeText\" />\r\n<xsl:param name=\"SrchRSSText\" />\r\n<xsl:param name=\"SrchRSSLink\" />\r\n<!-- When empty result set is returned from search -->\r\n<xsl:template name=\"dvt_1.empty\">\r\n<div class=\"srch-sort-right\">\r\n<xsl:if test=\"$AlertMeLink and $ShowActionLinks\">\r\n<span class=\"srch-alertme\" > <a href =\"{$AlertMeLink}\" id=\"CSR_AM1\" title=\"{$AlertMeText}\"><img style=\"vertical-align: middle;\" src=\"/_layouts/images/bell.gif\" border=\"0\" alt=\"\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$AlertMeText\" /></a>\r\n</span>\r\n</xsl:if>\r\n<xsl:if test=\"$SrchRSSLink and $ShowActionLinks\">\r\n<xsl:if test=\"$AlertMeLink\"> | </xsl:if>\r\n<a type=\"application/rss+xml\" href =\"{$SrchRSSLink}\" title=\"{$SrchRSSText}\" id=\"SRCHRSSI\"><img style=\"vertical-align: middle;\" border=\"0\" src=\"/_layouts/images/rss.gif\" alt=\"\"/></a><span class=\"srch-alertme\" ><a type=\"application/rss+xml\" href =\"{$SrchRSSLink}\" title=\"{$SrchRSSText}\" id=\"SRCHRSSL\"><xsl:value-of select=\"$SrchRSSText\"/></a></span>\r\n</xsl:if>\r\n</div>\r\n</xsl:template>\r\n<!-- Main body template. Sets the Results view (Relevance or date) options -->\r\n<xsl:template name=\"dvt_1.body\">\r\n<div>\r\n<xsl:if test=\"$ShowActionLinks\">\r\n<div class=\"srch-sort-right\">\r\n<xsl:value-of select=\"$ResultsBy\" />\r\n<xsl:if test=\"$ViewByUrl\"> | <a href =\"{$ViewByUrl}\" id=\"CSR_RV\" title=\"{$ViewByValue}\"><xsl:value-of select=\"$ViewByValue\" /></a>\r\n</xsl:if>\r\n<xsl:if test=\"$AlertMeLink\"> | \r\n<span class=\"srch-alertme\" > <a href =\"{$AlertMeLink}\" id=\"CSR_AM2\" title=\"{$AlertMeText}\"><img style=\"vertical-align: middle;\" src=\"/_layouts/images/bell.gif\" border=\"0\" alt=\"\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$AlertMeText\" /></a>\r\n</span>\r\n</xsl:if>\r\n<xsl:if test=\"$SrchRSSLink\">| <a type=\"application/rss+xml\" href =\"{$SrchRSSLink}\" title=\"{$SrchRSSText}\" id=\"SRCHRSSI\"><img style=\"vertical-align: middle;\" border=\"0\" src=\"/_layouts/images/rss.gif\" alt=\"\"/></a><span class=\"srch-alertme\" ><a type=\"application/rss+xml\" href =\"{$SrchRSSLink}\" title=\"{$SrchRSSText}\" id=\"SRCHRSSL\"><xsl:value-of select=\"$SrchRSSText\"/></a></span>\r\n</xsl:if>\r\n</div>\r\n</xsl:if>\r\n</div>\r\n</xsl:template>\r\n<xsl:template match=\"/\">\r\n<xsl:variable name=\"Rows\" select=\"/All_Results/Result\" />\r\n<xsl:variable name=\"RowCount\" select=\"count($Rows)\" />\r\n<xsl:variable name=\"IsEmpty\" select=\"$RowCount = 0\" />\r\n<xsl:if test=\"$AlertMeLink\"><input type=\"hidden\" name=\"P_Query\" /><input type=\"hidden\" name=\"P_LastNotificationTime\" />\r\n</xsl:if>\r\n<xsl:call-template name=\"dvt_1.body\"/>\r\n</xsl:template>\r\n<!-- End of Stylesheet --></xsl:stylesheet>\r\n        ";

	internal virtual string V3_O12_CRWP_XSL => "\r\n<xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" >\r\n<xsl:param name=\"ResultsBy\" />\r\n<xsl:param name=\"ViewByUrl\" />\r\n<xsl:param name=\"ViewByValue\" />\r\n<xsl:param name=\"IsNoKeyword\" />\r\n<xsl:param name=\"IsFixedQuery\" />\r\n<xsl:param name=\"ShowActionLinks\" />\r\n<xsl:param name=\"MoreResultsText\" />\r\n<xsl:param name=\"MoreResultsLink\" />\r\n<xsl:param name=\"CollapsingStatusLink\" />\r\n<xsl:param name=\"CollapseDuplicatesText\" />\r\n<xsl:param name=\"AlertMeLink\" />\r\n<xsl:param name=\"AlertMeText\" />\r\n<xsl:param name=\"SrchRSSText\" />\r\n<xsl:param name=\"SrchRSSLink\" />\r\n<xsl:param name=\"ShowMessage\" />\r\n<xsl:param name=\"IsThisListScope\" />\r\n<xsl:param name=\"DisplayDiscoveredDefinition\" select=\"True\" />\r\n<xsl:param name=\"NoFixedQuery\" />\r\n<xsl:param name=\"NoKeyword\" />\r\n<xsl:param name=\"NoResults\" />\r\n<xsl:param name=\"NoResults1\" />\r\n<xsl:param name=\"NoResults2\" />\r\n<xsl:param name=\"NoResults3\" />\r\n<xsl:param name=\"NoResults4\" />\r\n<xsl:param name=\"DefinitionIntro\" />\r\n\r\n<!-- When there is keywory to issue the search -->\r\n<xsl:template name=\"dvt_1.noKeyword\">\r\n  <span class=\"srch-description\">\r\n  <xsl:choose>\r\n  <xsl:when test=\"$IsFixedQuery\">\r\n      <xsl:value-of select=\"$NoFixedQuery\" />\r\n  </xsl:when>\r\n   <xsl:otherwise>\r\n      <xsl:value-of select=\"$NoKeyword\" />\r\n   </xsl:otherwise>\r\n  </xsl:choose>\r\n  </span>       \r\n</xsl:template>\r\n\r\n\r\n<!-- When empty result set is returned from search -->\r\n<xsl:template name=\"dvt_1.empty\">\r\n <div class=\"srch-sort\">\r\n  <xsl:if test=\"$AlertMeLink and $ShowActionLinks\">  \r\n    <span class=\"srch-alertme\" > <a href =\"{$AlertMeLink}\" id=\"CSR_AM1\" title=\"{$AlertMeText}\"><img style=\"vertical-align: middle;\" src=\"/_layouts/images/bell.gif\" alt=\"\" border=\"0\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$AlertMeText\" /></a>\r\n    </span>\r\n  </xsl:if>\r\n\r\n  <xsl:if test=\"string-length($SrchRSSLink) &gt; 0 and $ShowActionLinks\">     \r\n   <xsl:if test=\"$AlertMeLink\">  \r\n    |\r\n   </xsl:if>\r\n   <a type=\"application/rss+xml\" href =\"{$SrchRSSLink}\" title=\"{$SrchRSSText}\" id=\"SRCHRSSL\"><img style=\"vertical-align: middle;\" border=\"0\" src=\"/_layouts/images/rss.gif\" alt=\"\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$SrchRSSText\"/></a>\r\n  </xsl:if>\r\n </div>\r\n <br/> <br/>\r\n\r\n  <span class=\"srch-description\" id=\"CSR_NO_RESULTS\">\r\n   <xsl:value-of select=\"$NoResults\" />\r\n\r\n    <ol>\r\n    <li><xsl:value-of select=\"$NoResults1\" /></li>\r\n    <li><xsl:value-of select=\"$NoResults2\" /></li>\r\n    <li><xsl:value-of select=\"$NoResults3\" /></li>\r\n    <li><xsl:value-of select=\"$NoResults4\" /></li>\r\n    </ol>\r\n  </span>\r\n</xsl:template>\r\n\r\n\r\n<!-- Main body template. Sets the Results view (Relevance or date) options -->\r\n<xsl:template name=\"dvt_1.body\">\r\n  <div class=\"srch-results\">\r\n  <xsl:if test=\"$ShowActionLinks\">\r\n  <div class=\"srch-sort\"> <xsl:value-of select=\"$ResultsBy\" /> \r\n   <xsl:if test=\"$ViewByUrl\">  \r\n     | \r\n    <a href =\"{$ViewByUrl}\" id=\"CSR_RV\" title=\"{$ViewByValue}\">              \r\n     <xsl:value-of select=\"$ViewByValue\" />\r\n    </a>  \r\n   </xsl:if>\r\n   <xsl:if test=\"$AlertMeLink\">  \r\n     | \r\n    <span class=\"srch-alertme\" > <a href =\"{$AlertMeLink}\" id=\"CSR_AM2\" title=\"{$AlertMeText}\"><img style=\"vertical-align: middle;\" src=\"/_layouts/images/bell.gif\" alt=\"\" border=\"0\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$AlertMeText\" /></a>\r\n    </span>\r\n   </xsl:if>\r\n   <xsl:if test=\"string-length($SrchRSSLink) &gt; 0\">  \r\n     | \r\n     <a type=\"application/rss+xml\" href =\"{$SrchRSSLink}\" title=\"{$SrchRSSText}\" id=\"SRCHRSSL\"><img style=\"vertical-align: middle;\" border=\"0\" src=\"/_layouts/images/rss.gif\" alt=\"\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$SrchRSSText\"/></a>\r\n   </xsl:if>\r\n  </div>\r\n  <br /><br />\r\n  </xsl:if>\r\n  <xsl:apply-templates />\r\n\r\n  </div>  \r\n  <xsl:call-template name=\"DisplayMoreResultsAnchor\" />\r\n</xsl:template><!-- This template is called for each result -->\r\n<xsl:template match=\"Result\"> \r\n  <xsl:variable name=\"id\" select=\"id\"/>\r\n  <xsl:variable name=\"url\" select=\"url\"/>\r\n  <span class=\"srch-Icon\"> \r\n   <a href=\"{$url}\" id=\"{concat('CSR_IMG_',$id)}\" title=\"{$url}\">\r\n   <img align=\"absmiddle\" src=\"{imageurl}\" border=\"0\" alt=\"{imageurl/@imageurldescription}\" />\r\n   </a>\r\n  </span>\r\n  <span class=\"srch-Title\">\r\n   <a href=\"{$url}\" id=\"{concat('CSR_',$id)}\" title=\"{$url}\">\r\n    <xsl:choose>\r\n     <xsl:when test=\"hithighlightedproperties/HHTitle[. != '']\">\r\n         <xsl:call-template name=\"HitHighlighting\">\r\n          <xsl:with-param name=\"hh\" select=\"hithighlightedproperties/HHTitle\" /> \r\n         </xsl:call-template>   \r\n     </xsl:when>\r\n     <xsl:otherwise><xsl:value-of select=\"title\"/></xsl:otherwise> \r\n    </xsl:choose>\r\n   </a>\r\n    <br/> \r\n   </span>\r\n\r\n   <xsl:choose>\r\n     <xsl:when test=\"$IsThisListScope = 'True' and contentclass[. = 'STS_ListItem_PictureLibrary'] and picturethumbnailurl[. != '']\">\r\n       <div style=\"padding-top: 2px; padding-bottom: 2px;\">\r\n        <a href=\"{$url}\" id=\"{concat('CSR_P',$id)}\" title=\"{title}\">\r\n          <img src=\"{picturethumbnailurl}\" alt=\"\" />\r\n        </a>\r\n       </div>\r\n     </xsl:when>\r\n   </xsl:choose>\r\n   <div class=\"srch-Description\">\r\n    <xsl:choose>\r\n    <xsl:when test=\"hithighlightedsummary[. != '']\">\r\n       <xsl:call-template name=\"HitHighlighting\">\r\n          <xsl:with-param name=\"hh\" select=\"hithighlightedsummary\" /> \r\n       </xsl:call-template> \r\n    </xsl:when>   \r\n     <xsl:when test=\"description[. != '']\">\r\n        <xsl:value-of select=\"description\"/>     \r\n     </xsl:when>     \r\n    </xsl:choose>\r\n    </div >\r\n    <p class=\"srch-Metadata\">\r\n    <span class=\"srch-URL\">\r\n     <a href=\"{$url}\" id=\"{concat('CSR_U_',$id)}\" title=\"{$url}\" dir=\"ltr\">      \r\n      <xsl:choose>\r\n        <xsl:when test=\"hithighlightedproperties/HHUrl[. != '']\">\r\n           <xsl:call-template name=\"HitHighlighting\">\r\n              <xsl:with-param name=\"hh\" select=\"hithighlightedproperties/HHUrl\" /> \r\n           </xsl:call-template> \r\n        </xsl:when>\r\n       <xsl:otherwise><xsl:value-of select=\"url\"/></xsl:otherwise> \r\n      </xsl:choose>\r\n     </a>\r\n    </span>           \r\n     <xsl:call-template name=\"DisplaySize\">\r\n      <xsl:with-param name=\"size\" select=\"size\" />\r\n     </xsl:call-template>     \r\n     <xsl:call-template name=\"DisplayString\">\r\n      <xsl:with-param name=\"str\" select=\"author\" /> \r\n     </xsl:call-template>  \r\n     <xsl:call-template name=\"DisplayString\">\r\n      <xsl:with-param name=\"str\" select=\"write\" />\r\n     </xsl:call-template>     \r\n     <xsl:call-template name=\"DisplayCollapsingStatusLink\">\r\n        <xsl:with-param name=\"status\" select=\"collapsingstatus\"/>\r\n        <xsl:with-param name=\"urlEncoded\" select=\"urlEncoded\"/>\r\n        <xsl:with-param name=\"id\" select=\"concat('CSR_CS_',$id)\"/>\r\n     </xsl:call-template>        \r\n    </p>\r\n</xsl:template>\r\n\r\n<xsl:template name=\"HitHighlighting\"> \r\n <xsl:param name=\"hh\" /> \r\n <xsl:apply-templates select=\"$hh\"/> \r\n</xsl:template>\r\n\r\n<xsl:template match=\"ddd\"> \r\n  &#8230;  \r\n</xsl:template> \r\n<xsl:template match=\"c0\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c1\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c2\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c3\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c4\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c5\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c6\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c7\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c8\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c9\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n\r\n\r\n<!-- The size attribute for each result is prepared here -->\r\n<xsl:template name=\"DisplaySize\">\r\n  <xsl:param name=\"size\" /> \r\n  <xsl:if test='string-length($size) &gt; 0'>       \r\n   <xsl:if test=\"number($size) &gt; 0\">\r\n   -\r\n    <xsl:choose>\r\n     <xsl:when test=\"round($size div 1024) &lt; 1\"><xsl:value-of select=\"$size\" /> Bytes</xsl:when>\r\n     <xsl:when test=\"round($size div (1024 *1024)) &lt; 1\"><xsl:value-of select=\"round($size div 1024)\" />KB</xsl:when>\r\n     <xsl:otherwise><xsl:value-of select=\"round($size div (1024 * 1024))\"/>MB</xsl:otherwise>\r\n    </xsl:choose>    \r\n   </xsl:if>\r\n  </xsl:if>\r\n</xsl:template>\r\n\r\n\r\n\r\n<!-- A generic template to display string with non 0 string length (used for author and lastmodified time -->\r\n<xsl:template name=\"DisplayString\">\r\n  <xsl:param name=\"str\" />\r\n  <xsl:if test='string-length($str) &gt; 0'>   \r\n   - \r\n   <xsl:value-of select=\"$str\" /> \r\n  </xsl:if>\r\n</xsl:template>\r\n\r\n<!-- document collapsing link setup -->\r\n<xsl:template name=\"DisplayCollapsingStatusLink\">\r\n    <xsl:param name=\"status\"/>\r\n    <xsl:param name=\"urlEncoded\"/>\r\n    <xsl:param name=\"id\"/>\r\n    <xsl:if test=\"$CollapsingStatusLink\">\r\n      <xsl:choose>\r\n          <xsl:when test=\"$status=1\">\r\n              <br/>\r\n              <xsl:variable name=\"CollapsingStatusHref\" select=\"concat(substring-before($CollapsingStatusLink, '$$COLLAPSE_PARAM$$'), 'duplicates:&quot;', $urlEncoded, '&quot;', substring-after($CollapsingStatusLink, '$$COLLAPSE_PARAM$$'))\"/>\r\n              <span class=\"srch-dup\">\r\n              [<a href=\"{$CollapsingStatusHref}\" id=\"$id\" title=\"{$CollapseDuplicatesText}\">\r\n              <xsl:value-of select=\"$CollapseDuplicatesText\"/>\r\n              </a>]\r\n              </span>\r\n          </xsl:when>\r\n      </xsl:choose>\r\n    </xsl:if>\r\n</xsl:template><!-- The \"view more results\" for fixed query -->\r\n<xsl:template name=\"DisplayMoreResultsAnchor\">\r\n  <xsl:if test=\"$MoreResultsLink\">\r\n   <a href=\"{$MoreResultsLink}\" id=\"CSR_MRL\">\r\n    <xsl:value-of select=\"$MoreResultsText\"/> \r\n    </a>\r\n   </xsl:if>\r\n</xsl:template>\r\n\r\n<xsl:template match=\"All_Results/DiscoveredDefinitions\">\r\n  <xsl:variable name=\"FoundIn\" select=\"DDFoundIn\" />\r\n  <xsl:variable name=\"DDSearchTerm\" select=\"DDSearchTerm\" />\r\n  <xsl:if test=\"$DisplayDiscoveredDefinition = 'True' and string-length($DDSearchTerm) &gt; 0\">\r\n    <script language=\"javascript\">\r\n      function ToggleDefinitionSelection()\r\n      {\r\n        var selection = document.getElementById(\"definitionSelection\");\r\n        if (selection.style.display == \"none\")\r\n        {\r\n          selection.style.display = \"inline\";\r\n        }\r\n        else\r\n        {\r\n          selection.style.display = \"none\";\r\n        }\r\n      }\r\n    </script> \r\n    <div>\r\n      <a href=\"#\" onclick=\"ToggleDefinitionSelection(); return false;\">\r\n        <xsl:value-of select=\"$DefinitionIntro\" /><b><xsl:value-of select=\"$DDSearchTerm\"/></b></a>\r\n      <div id=\"definitionSelection\" class=\"srch-Description\" style=\"display:none;\">\r\n        <xsl:for-each select=\"DDefinitions/DDefinition\">\r\n          <br/>\r\n          <xsl:variable name=\"DDUrl\" select=\"DDUrl\" />\r\n          <xsl:value-of select=\"DDStart\"/>\r\n          <b>\r\n            <xsl:value-of select=\"DDBold\"/>\r\n          </b>\r\n          <xsl:value-of select=\"DDEnd\"/>\r\n          <br/>\r\n          <xsl:value-of select=\"$FoundIn\"/>\r\n          <a href=\"{$DDUrl}\">\r\n          <xsl:value-of select=\"DDTitle\"/> \r\n          </a>\r\n        </xsl:for-each>\r\n      </div>\r\n    </div>\r\n  </xsl:if>   \r\n</xsl:template>\r\n\r\n<!-- XSL transformation starts here -->\r\n<xsl:template match=\"/\">\r\n  <xsl:if test=\"$AlertMeLink\">  \r\n   <input type=\"hidden\" name=\"P_Query\" />\r\n   <input type=\"hidden\" name=\"P_LastNotificationTime\" />\r\n  </xsl:if>\r\n  <xsl:choose>\r\n   <xsl:when test=\"$IsNoKeyword = 'True'\" >\r\n    <xsl:call-template name=\"dvt_1.noKeyword\" />\r\n   </xsl:when>\r\n   <xsl:when test=\"$ShowMessage = 'True'\">\r\n     <xsl:call-template name=\"dvt_1.empty\" />\r\n   </xsl:when>\r\n   <xsl:otherwise>\r\n    <xsl:call-template name=\"dvt_1.body\"/>      \r\n   </xsl:otherwise>\r\n  </xsl:choose>\r\n</xsl:template> \r\n\r\n<!-- End of Stylesheet -->\r\n</xsl:stylesheet>\r\n        ";

	internal virtual string V3_O12_SAWP_XSL => "\r\n<xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" >\r\n<xsl:param name=\"ResultsBy\" />\r\n<xsl:param name=\"ViewByUrl\" />\r\n<xsl:param name=\"ViewByValue\" />\r\n<xsl:param name=\"IsNoKeyword\" />\r\n<xsl:param name=\"ShowActionLinks\" />\r\n<xsl:param name=\"AlertMeLink\" />\r\n<xsl:param name=\"AlertMeText\" />\r\n<xsl:param name=\"SrchRSSText\" />\r\n<xsl:param name=\"SrchRSSLink\" />\r\n<!-- When empty result set is returned from search -->\r\n<xsl:template name=\"dvt_1.empty\">\r\n<div class=\"srch-sort-right\">\r\n<xsl:if test=\"$AlertMeLink and $ShowActionLinks\">\r\n<span class=\"srch-alertme\" > <a href =\"{$AlertMeLink}\" id=\"CSR_AM1\" title=\"{$AlertMeText}\"><img style=\"vertical-align: middle;\" src=\"/_layouts/images/bell.gif\" border=\"0\" alt=\"\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$AlertMeText\" /></a>\r\n</span>\r\n</xsl:if>\r\n<xsl:if test=\"$SrchRSSLink and $ShowActionLinks\">\r\n<xsl:if test=\"$AlertMeLink\"> | </xsl:if>\r\n<a type=\"application/rss+xml\" href =\"{$SrchRSSLink}\" title=\"{$SrchRSSText}\" id=\"SRCHRSSL\"><img style=\"vertical-align: middle;\" border=\"0\" src=\"/_layouts/images/rss.gif\" alt=\"\"/> <xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text> <xsl:value-of select=\"$SrchRSSText\"/></a>\r\n</xsl:if>\r\n</div>\r\n</xsl:template>\r\n<!-- Main body template. Sets the Results view (Relevance or date) options -->\r\n<xsl:template name=\"dvt_1.body\">\r\n<div>\r\n<xsl:if test=\"$ShowActionLinks\">\r\n<div class=\"srch-sort-right\">\r\n<xsl:value-of select=\"$ResultsBy\" />\r\n<xsl:if test=\"$ViewByUrl\"> | <a href =\"{$ViewByUrl}\" id=\"CSR_RV\" title=\"{$ViewByValue}\"><xsl:value-of select=\"$ViewByValue\" /></a>\r\n</xsl:if>\r\n<xsl:if test=\"$AlertMeLink\"> |\r\n<span class=\"srch-alertme\" > <a href =\"{$AlertMeLink}\" id=\"CSR_AM2\" title=\"{$AlertMeText}\"><img style=\"vertical-align: middle;\" src=\"/_layouts/images/bell.gif\" border=\"0\" alt=\"\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$AlertMeText\" /></a>\r\n</span>\r\n</xsl:if>\r\n<xsl:if test=\"$SrchRSSLink\">| <a type=\"application/rss+xml\" href =\"{$SrchRSSLink}\" title=\"{$SrchRSSText}\" id=\"SRCHRSSL\"><img style=\"vertical-align: middle;\" border=\"0\" src=\"/_layouts/images/rss.gif\" alt=\"\"/> <xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text> <xsl:value-of select=\"$SrchRSSText\"/></a>\r\n</xsl:if>\r\n</div>\r\n</xsl:if>\r\n</div>\r\n</xsl:template>\r\n<xsl:template match=\"/\">\r\n<xsl:variable name=\"Rows\" select=\"/All_Results/Result\" />\r\n<xsl:variable name=\"RowCount\" select=\"count($Rows)\" />\r\n<xsl:variable name=\"IsEmpty\" select=\"$RowCount = 0\" />\r\n<xsl:if test=\"$AlertMeLink\"><input type=\"hidden\" name=\"P_Query\" /><input type=\"hidden\" name=\"P_LastNotificationTime\" />\r\n</xsl:if>\r\n<xsl:call-template name=\"dvt_1.body\"/>\r\n</xsl:template>\r\n<!-- End of Stylesheet --></xsl:stylesheet>\r\n        ";

	internal virtual StringCollection DefaultSelectProperties => Configuration.Properties;

	protected override bool ShouldToolPartShowDataSourceID => false;

	protected override bool ShouldToolPartShowParameterBindings => false;

	private string EffectiveLocation
	{
		get
		{
			if (!string.IsNullOrEmpty(Location))
			{
				return Location;
			}
			return DefaultSearchLocation;
		}
	}

	protected override ToolPart ToolPart => (ToolPart)(object)new CoreResultsToolPart(ShowActionLinks);

	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	public CoreResultsWebPart()
	{
	}

	public override string LoadResource(string strId)
	{
		string stringByStringId = WebPartPlatform.Current.GetStringByStringId(strId);
		if (stringByStringId != null)
		{
			return stringByStringId;
		}
		return base.LoadResource(strId);
	}

	public override ToolPart[] GetToolParts()
	{
		ToolPart[] toolParts = base.GetToolParts();
		if (ShowActionLinks && !ShowSearchResults)
		{
			if (toolParts == null)
			{
				return (ToolPart[])(object)new ToolPart[1] { ToolPart };
			}
			ToolPart[] array = toolParts;
			int num = array.Length;
			int num2 = 0;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] is CustomPropertyToolPart)
				{
					array[i] = null;
					num2++;
				}
			}
			num -= num2;
			ToolPart[] array2 = (ToolPart[])(object)new ToolPart[num];
			int j = 0;
			int num3 = 0;
			for (; j < array.Length; j++)
			{
				if (array[j] != null)
				{
					array2[num3++] = array[j];
				}
			}
			return array2;
		}
		if (toolParts != null && toolParts.Length == 4)
		{
			ToolPart val = toolParts[1];
			toolParts[1] = toolParts[3];
			toolParts[3] = toolParts[2];
			toolParts[2] = val;
		}
		return toolParts;
	}

	[Obsolete("CoreResultsWebPart does not support SearchResultHiddenObject anymore. This is mantained to not break existing code.")]
	protected virtual void SetPropertiesOnHiddenObject()
	{
	}

	private void SetPropertiesOnQueryReader()
	{
		if (ShowActionLinks && !ShowSearchResults)
		{
			LocationConfigurationCollection locationConfigurations = LocationCacheManager.GetLocationCache((SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current), forceRefresh: false).LocationConfigurations;
			LocationConfiguration configuration = null;
			locationConfigurations.TryGetLocationConfigurationByInternalName(EffectiveLocation, out configuration);
			if (configuration != null && configuration.Type == LocationType.FASTSearch)
			{
				if (resultSorting == null)
				{
					resultSorting = ResultSorting.GetResultSorting(SortXml);
				}
				SetDefaultDynamicSorting(queryReader, resultSorting);
			}
			return;
		}
		ValidateColumnsXml(base.PropertiesToRetrieve);
		if (string.IsNullOrEmpty(queryReader.RankingModelID) && !string.IsNullOrEmpty(base.DefaultRankingModelID))
		{
			queryReader.RankingModelID = base.DefaultRankingModelID;
		}
		if (queryReader.StartAt > HighestResultPage * base.ResultsPerPage)
		{
			string text = string.Format(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_Config), HighestResultPage * base.ResultsPerPage, queryReader.StartAt);
			_QueryError.AddMessage(ErrorLevel.Fatal, text);
			bIsSrhdcError = true;
			throw new SrhdcException(text, 0);
		}
		if (string.IsNullOrEmpty(queryReader.Scope))
		{
			if (string.IsNullOrEmpty(_Scope))
			{
				if (ScopeID >= 0)
				{
					queryReader.Scope = SearchCommon.GetScopeNameByScopeID(ScopeID);
				}
			}
			else
			{
				queryReader.Scope = _Scope;
			}
		}
		if (!string.IsNullOrEmpty(base.FixedQuery) && QueryNumber != QueryId.Query1)
		{
			queryReader.FixedQuery = base.FixedQuery;
		}
	}

	private void TryUpgradeXsl()
	{
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		SharedPropertiesVersion = 4;
		ULS.SendTraceTag(1701327973u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "CoreResultsWebpart: oninit for xsl upgrade");
		SPContext current = SPContext.Current;
		if (current == null)
		{
			throw new ArgumentNullException("SPContext.Current");
		}
		int uIVersion = current.Web.UIVersion;
		string[] oldValues = new string[2] { V3_S2_CRWP_XSL, V3_O12_CRWP_XSL };
		string[] oldValues2 = new string[2] { V3_S2_SAWP_XSL, V3_O12_SAWP_XSL };
		if (string.IsNullOrEmpty(((DataFormWebPart)this).Xsl))
		{
			if (uIVersion == 3)
			{
				base.UseLocationVisualization = false;
				if (ShowSearchResults)
				{
					((DataFormWebPart)this).Xsl = V3_S2_CRWP_XSL;
				}
				else
				{
					((DataFormWebPart)this).Xsl = V3_S2_SAWP_XSL;
				}
			}
			ULS.SendTraceTag(1701327974u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "CoreResultsWebpart: Xsl is NUll or Empty");
		}
		else if (ShowSearchResults && !VisualUpgrade.IsCustomizedVisualization(((DataFormWebPart)this).Xsl, oldValues))
		{
			if (uIVersion == 3)
			{
				base.UseLocationVisualization = false;
				((DataFormWebPart)this).Xsl = V3_S2_CRWP_XSL;
			}
			ULS.SendTraceTag(1701327975u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "CoreResultsWebpart: core results web part. The xsl is the same as O12 OOB");
		}
		else if (!ShowSearchResults && !VisualUpgrade.IsCustomizedVisualization(((DataFormWebPart)this).Xsl, oldValues2))
		{
			if (uIVersion == 3)
			{
				base.UseLocationVisualization = false;
				((DataFormWebPart)this).Xsl = V3_S2_SAWP_XSL;
			}
			ULS.SendTraceTag(1701327976u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "CoreResultsWebpart: actions link web part. The xsl is the same as O12 OOB");
		}
		else
		{
			base.UseLocationVisualization = false;
			ULS.SendTraceTag(1701327977u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "CoreResultsWebpart: XSL is different from previous version's OOB value. Do not force upgrade to new visual.");
		}
		WebPartManager webPartManager = ((WebPart)(object)this).WebPartManager;
		SPWebPartManager val = (SPWebPartManager)(object)((webPartManager is SPWebPartManager) ? webPartManager : null);
		if (val != null && (int)val.GetPermissions((WebPart)(object)this) == 0)
		{
			((WebPart)(object)this).SetPersonalizationDirty();
		}
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " OnInit";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			DateTime now = DateTime.Now;
			WebpartTypeName = ((object)this).GetType().Name;
			if (ShowActionLinks && !ShowSearchResults)
			{
				WebpartTypeName = "ActionLinks";
			}
			if (string.IsNullOrEmpty(((DataFormWebPart)this).SampleData) && ShowSearchResults)
			{
				((DataFormWebPart)this).SampleData = $"\r\n<All_Results>\r\n  <Result>\r\n    <workid>1</workid>\r\n    <rank>222</rank>\r\n    <title>{WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_SampleData_Title)}</title>\r\n    <author>{WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_SampleData_Author)}</author>\r\n    <size>1025</size>\r\n    <sitename>http://www.sample.com</sitename>\r\n    <url>http://www.sample.com/folder/document.aspx</url>\r\n    <imageurl>/_layouts/images/aspx16.gif</imageurl>\r\n    <description>{WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_SampleData_Description)}</description>\r\n    <write>{WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_SampleData_LastModified)}</write>\r\n  </Result>\r\n</All_Results>\r\n";
			}
			qdra = SharedQueryManager.GetInstance(((Control)(object)this).Page, QueryNumber).QueryManager;
			queryReader = KeywordQueryReader.GetInstance(((Control)(object)this).Page, QueryNumber);
			SetPropertiesOnQueryReader();
			if (!((Control)(object)this).DesignMode && ((Control)(object)this).Page.Cache["SEARCHCACHE_KEY_ITEMIconsList"] == null)
			{
				SearchCommon.LoadIconNamesInCache(((Control)(object)this).Page.Cache);
			}
			bForceOnInit = false;
			strUniqueNamePrefix = "S" + SearchWPCommon.HashString(((Control)(object)this).UniqueID) + "_";
			if (string.IsNullOrEmpty(base.PropertiesToRetrieve))
			{
				StringCollection stringCollection = DefaultSelectProperties;
				if (EffectiveLocation.Equals("FASTSearch"))
				{
					stringCollection = Configuration.FASTSearchProperties;
				}
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<root xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"><Columns>");
				StringEnumerator enumerator = stringCollection.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						string current = enumerator.Current;
						stringBuilder.Append("<Column Name=\"");
						stringBuilder.Append(current);
						stringBuilder.Append("\"/>");
					}
				}
				finally
				{
					if (enumerator is IDisposable disposable)
					{
						disposable.Dispose();
					}
				}
				stringBuilder.Append("</Columns></root>");
				base.PropertiesToRetrieve = stringBuilder.ToString();
			}
			strCreateAlertMeFunc = PrefixPartSpecificID("CreateAlertMeLink");
			base.OnInit(e);
			if (SharedPropertiesVersion < 4)
			{
				TryUpgradeXsl();
			}
			if (qdra != null)
			{
				qdra.TraceLog.Report((WebPart)(object)this, WebpartTypeName + "::OnInit", DateTime.Now - now);
			}
		}
		catch (SrhdcException ex)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, base.ShowMessages));
			bIsSrhdcError = true;
			errorId = ex.ErrorCode;
			if (ex.InnerException != null)
			{
				_QueryError.AddMessage(ErrorLevel.Info, ex.ToString());
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1718434145u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Unexpected, "CoreResultsWebPart::OnInit: Exception initializing: {0}", ex2.GetType());
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, base.ShowMessages));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void SetDefaultDynamicSorting(KeywordQueryReader qr, ResultSorting rs)
	{
		string currentSort = "";
		bool ascendingSort = true;
		FillSorting(qr, ref currentSort, ref ascendingSort, rs);
		if (!string.IsNullOrEmpty(currentSort))
		{
			string text = "";
			text = ((!ascendingSort) ? ("-" + currentSort) : ("+" + currentSort));
			qdra.DefaultFASTSearchSort = text;
		}
	}

	protected override void SetQueryInfoValues()
	{
		base.SetQueryInfoValues();
		if (!(((DataFormWebPart)this).DataSource is CoreResultsDatasource coreResultsDatasource) || base.QueryInfo == null)
		{
			ULS.SendTraceTag(1684942903u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Data source is null. Setting ShouldLogQuery to false");
			base.ShouldLogQuery = false;
			return;
		}
		if (string.IsNullOrEmpty(coreResultsDatasource.Location))
		{
			ULS.SendTraceTag(1684942904u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "Location is null or empty. Setting ShouldLogQuery to false");
			base.ShouldLogQuery = false;
		}
		base.QueryInfo.Location = coreResultsDatasource.Location;
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " OnPreRender";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			DateTime now = DateTime.Now;
			((Control)(object)this).EnsureChildControls();
			ThrowIfInternalException();
			if (bIsSrhdcError)
			{
				return;
			}
			if (_DisplayAlertMeLink && _showActionLinks)
			{
				string text2 = null;
				string text3 = null;
				text3 = queryReader.Keywords;
				Location location = null;
				FullResultLocationList fullResultLocationList = null;
				foreach (LocationList item in qdra)
				{
					if (item is FullResultLocationList)
					{
						fullResultLocationList = (FullResultLocationList)item;
						if (fullResultLocationList != null && fullResultLocationList.Count == 1)
						{
							location = fullResultLocationList[0];
						}
						break;
					}
				}
				if (location != null && location.Config.Type == LocationType.LocalSharepoint)
				{
					qdra.SendRequest(fullResultLocationList, fullResultLocationList.ItemsPerPage);
					text2 = ((SharePointSearchRuntime)location.LocationRuntime).SerializedQuery;
				}
				if (!((Control)(object)this).DesignMode)
				{
					string key = PrefixPartSpecificID("crScripts");
					if (!((Control)(object)this).Page.ClientScript.IsClientScriptBlockRegistered(key))
					{
						StringBuilder stringBuilder = new StringBuilder(1024);
						stringBuilder.Append("<script language=\"JavaScript\" >");
						stringBuilder.Append("function ");
						stringBuilder.Append(strCreateAlertMeFunc);
						stringBuilder.Append("() {var F=document.forms[0]; ");
						stringBuilder.Append("var PQ=document.getElementsByName('P_Query'); ");
						stringBuilder.Append("var PL=document.getElementsByName('P_LastNotificationTime'); ");
						stringBuilder.Append("PQ[0].value='");
						stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(text2));
						stringBuilder.Append("'; PL[0].value='");
						stringBuilder.Append(DateTime.Now.ToString(CultureInfo.InvariantCulture));
						stringBuilder.Append("'; F.method='POST'; F.action='");
						stringBuilder.Append(WebPartPlatform.Current.SiteUrl);
						stringBuilder.Append("_layouts/SubNew.aspx?ATName=");
						stringBuilder.Append(SearchAlertHandler._searchTemplateName);
						stringBuilder.Append("&Title=");
						stringBuilder.Append(WebPartPlatform.Current.HtmlUrlAttributeEncode(SPHttpUtility.EcmaScriptStringLiteralEncode(WebPartPlatform.Current.UrlKeyValueEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_AESearchAlertTitle) + text3))));
						stringBuilder.Append("&Source=");
						Uri uri = new Uri(SPAlternateUrl.ContextUri, ((Control)(object)this).Page.Request.RawUrl);
						stringBuilder.Append(WebPartPlatform.Current.HtmlUrlAttributeEncode(SPHttpUtility.EcmaScriptStringLiteralEncode(WebPartPlatform.Current.UrlKeyValueEncode(uri.ToString()))));
						stringBuilder.Append("'; F.__VIEWSTATE.name='NOVIEWSTATE'; F.submit(); if(F.NOVIEWSTATE!=null){F.NOVIEWSTATE.name='__VIEWSTATE';}; }");
						stringBuilder.Append("</script>");
						((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), key, stringBuilder.ToString());
					}
				}
			}
			CssRegistration.Register("Themable/search.css");
			base.OnPreRender(e);
			if (qdra != null)
			{
				qdra.TraceLog.Report((WebPart)(object)this, WebpartTypeName + "::OnPreRender", DateTime.Now - now);
			}
		}
		catch (SrhdcNoKeywordException)
		{
			xmlResponseDoc = new XmlDocument();
			XmlElement newChild = xmlResponseDoc.CreateElement("All_Results");
			xmlResponseDoc.AppendChild(newChild);
			bIsNoKeywordException = true;
		}
		catch (SrhdcException ex2)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, base.ShowMessages));
			bIsSrhdcError = true;
			errorId = ex2.ErrorCode;
			if (ex2.InnerException != null)
			{
				_QueryError.AddMessage(ErrorLevel.Info, ex2.ToString());
			}
		}
		catch (Exception ex3)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex3, base.ShowMessages));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal override string GetQueryLoggingRegularExpression()
	{
		string text = QueryInfo.NormalizeWebPartIdForScript(base.WebpartId);
		return "/^(SRB_" + text + "_|BBR_|SRSUM_DYM_)/";
	}

	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " RenderWebPart";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			DateTime now = DateTime.Now;
			if (SPContext.Current != null && SPContext.Current.IsDesignTime)
			{
				writer.Write(WebPartPlatform.Current.GetLocResourceString(LocStringId.ActionLinks_StaticString_Text));
				return;
			}
			if (bForceOnInit && !_QueryError.HasError)
			{
				writer.Write("<span class=ms-descriptiontext>" + WebPartPlatform.Current.HtmlEncode(StringResourceManager.GetString(LocStringId.SearchResults_RefreshPageToSeeChanges_Text)) + "</span>");
				return;
			}
			if (!ShowSearchResults && ShowActionLinks)
			{
				writer.Write("<div id=\"SAL\" class=\"srch-WPBody\" >");
			}
			else
			{
				writer.Write("<div id=\"CSR\" class=\"srch-WPBody\" >");
			}
			if (_QueryError.HasError && _QueryError.IsFatal && ShowSearchResults)
			{
				base.ShowMessages = true;
			}
			base.RenderWebPart(writer);
			writer.Write("</div>");
			if (qdra != null)
			{
				qdra.TraceLog.Report((WebPart)(object)this, WebpartTypeName + "::Render", DateTime.Now - now);
			}
		}
		catch (SrhdcException ex)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, base.ShowMessages));
			bIsSrhdcError = true;
			errorId = ex.ErrorCode;
			if (ex.InnerException != null)
			{
				_QueryError.AddMessage(ErrorLevel.Info, ex.ToString());
			}
		}
		catch (Exception ex2)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, base.ShowMessages));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void CreateChildControls()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " CreateChildControls";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			DateTime now = DateTime.Now;
			try
			{
				base.CreateChildControls();
			}
			catch (Exception ex)
			{
				_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, base.ShowMessages));
			}
			ThrowIfInternalException();
			if (qdra != null)
			{
				qdra.TraceLog.Report((WebPart)(object)this, WebpartTypeName + "::CreateChildControls", DateTime.Now - now);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override bool ConnectToDataSourceControl()
	{
		return false;
	}

	private SortXsltList CreateSortXml()
	{
		FullResultLocationList fullResultLocationList = null;
		foreach (LocationList item in qdra)
		{
			if (item is FullResultLocationList)
			{
				fullResultLocationList = (FullResultLocationList)item;
				if (fullResultLocationList != null && fullResultLocationList.Count == 1)
				{
					break;
				}
			}
		}
		SortXsltList sortXsltList = new SortXsltList();
		if (fullResultLocationList != null && fullResultLocationList[0] != null && fullResultLocationList[0].Config.Type == LocationType.FASTSearch)
		{
			if (resultSorting == null)
			{
				resultSorting = ResultSorting.GetResultSorting(SortXml);
			}
			string currentSort = "";
			bool ascendingSort = true;
			FillSorting(queryReader, ref currentSort, ref ascendingSort, resultSorting);
			string rawUrl = ((Control)(object)this).Page.Request.RawUrl;
			IUrlBuilder urlBuilder = WebPartPlatform.Current.CreateUrlBuilder(rawUrl.Split(split)[0]);
			urlBuilder.CopyAllParams();
			urlBuilder.RemoveParam(SearchWPCommon.m_csQIViewArr[(int)_qryID]);
			urlBuilder.RemoveParam(SearchWPCommon.m_csQIStartAtArr[(int)_qryID]);
			if (_qryID == QueryId.Query1)
			{
				urlBuilder.RemoveParam("v");
				urlBuilder.RemoveParam("start");
			}
			if (resultSorting != null)
			{
				foreach (SortableField sortableField in resultSorting.SortableFields)
				{
					bool flag = false;
					if (sortableField.Display)
					{
						if (currentSort.Equals(sortableField.FieldID))
						{
							flag = true;
						}
						if (sortableField.SupportsSortDirection)
						{
							urlBuilder.SetParam(SearchWPCommon.m_csQIViewArr[(int)_qryID], sortableField.GetFSSortProperty(ascending: true));
							string uRL = urlBuilder.URL;
							sortXsltList.SortList.Add(new SortXsltEntry
							{
								DisplayName = sortableField.GetLocalizedDisplayAscDesc(ascending: true),
								SelectionUrl = uRL,
								SortId = sortableField.FieldID,
								IsSelected = (flag && sortableField.IsAscendingSort(ascendingSort))
							});
							urlBuilder.SetParam(SearchWPCommon.m_csQIViewArr[(int)_qryID], sortableField.GetFSSortProperty(ascending: false));
							uRL = urlBuilder.URL;
							sortXsltList.SortList.Add(new SortXsltEntry
							{
								DisplayName = sortableField.GetLocalizedDisplayAscDesc(ascending: false),
								SelectionUrl = uRL,
								SortId = sortableField.FieldID,
								IsSelected = (flag && sortableField.IsAscendingSort(!ascendingSort))
							});
						}
						else
						{
							urlBuilder.SetParam(SearchWPCommon.m_csQIViewArr[(int)_qryID], sortableField.FieldID);
							string uRL2 = urlBuilder.URL;
							sortXsltList.SortList.Add(new SortXsltEntry
							{
								DisplayName = sortableField.DisplayText,
								SelectionUrl = uRL2,
								SortId = sortableField.FieldID,
								IsSelected = flag
							});
						}
					}
				}
			}
		}
		return sortXsltList;
	}

	private static void FillSorting(KeywordQueryReader queryReader, ref string currentSort, ref bool ascendingSort, ResultSorting resultSorting)
	{
		ascendingSort = true;
		currentSort = queryReader.DefaultSort;
		if (!string.IsNullOrEmpty(currentSort))
		{
			if (currentSort.StartsWith("+"))
			{
				currentSort = currentSort.Substring(1);
			}
			else if (currentSort.StartsWith("-"))
			{
				ascendingSort = false;
				currentSort = currentSort.Substring(1);
			}
			if (!resultSorting.ContainsFieldID(currentSort))
			{
				currentSort = GetDefaultExtendedSorting(resultSorting, currentSort, out ascendingSort);
			}
		}
		else
		{
			currentSort = GetDefaultExtendedSorting(resultSorting, currentSort, out ascendingSort);
		}
	}

	private static string GetDefaultExtendedSorting(ResultSorting resSort, string currentSort, out bool ascendingSort)
	{
		ascendingSort = true;
		if (resSort != null)
		{
			SortableField sortableField = resSort.DefaultSortField();
			if (sortableField != null)
			{
				currentSort = sortableField.FieldID;
				ascendingSort = sortableField.DefaultSortDirection == SortDirection.Ascending;
			}
			else if (resSort.SortableFields != null)
			{
				foreach (SortableField sortableField2 in resSort.SortableFields)
				{
					if (sortableField2.Display)
					{
						currentSort = sortableField2.FieldID;
						ascendingSort = sortableField2.DefaultSortDirection == SortDirection.Ascending;
						return currentSort;
					}
				}
			}
		}
		return currentSort;
	}

	protected override void ModifyXsltArgumentList(ArgumentClassWrapper argList)
	{
		try
		{
			base.ModifyXsltArgumentList(argList);
			ModifyXsltArgumentListInternal(argList);
		}
		catch (SrhdcException ex)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, base.ShowMessages));
			bIsSrhdcError = true;
			errorId = ex.ErrorCode;
			if (ex.InnerException != null)
			{
				_QueryError.AddMessage(ErrorLevel.Info, ex.ToString());
			}
		}
		catch (Exception ex2)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, base.ShowMessages));
		}
	}

	private void ModifyXsltArgumentListInternal(ArgumentClassWrapper argList)
	{
		//IL_0f56: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f60: Expected I4, but got Unknown
		FullResultLocationList fullResultLocationList = null;
		foreach (LocationList item in qdra)
		{
			if (item is FullResultLocationList)
			{
				fullResultLocationList = (FullResultLocationList)item;
				if (fullResultLocationList != null && fullResultLocationList.Count == 1)
				{
					break;
				}
			}
		}
		if (_showActionLinks && (fullResultLocationList == null || (fullResultLocationList[0].Config.Type != LocationType.LocalSharepoint && LocationType.FASTSearch != fullResultLocationList[0].Config.Type)))
		{
			argList.SetParameter("ShowActionLinks", string.Empty, (object)false);
			return;
		}
		string rawUrl = ((Control)(object)this).Page.Request.RawUrl;
		if (bIsNoKeywordException)
		{
			if (!_showActionLinks && _ShowSearchResults)
			{
				argList.SetParameter("IsNoKeyword", string.Empty, (object)bIsNoKeywordException);
			}
			argList.SetParameter("ShowActionLinks", string.Empty, (object)false);
			if (_qryID != QueryId.Query1)
			{
				argList.SetParameter("IsFixedQuery", string.Empty, (object)true);
			}
			return;
		}
		argList.SetParameter("ShowActionLinks", string.Empty, (object)_showActionLinks);
		if (ShowActionLinks || (fullResultLocationList != null && !NoResults()))
		{
			argList.SetParameter("ShowMessage", string.Empty, (object)false);
		}
		else
		{
			argList.SetParameter("ShowMessage", string.Empty, (object)true);
		}
		IUrlBuilder urlBuilder = WebPartPlatform.Current.CreateUrlBuilder(rawUrl.Split(split)[0]);
		if (DateView || RelevanceView)
		{
			urlBuilder.CopyAllParams();
			urlBuilder.RemoveParam(SearchWPCommon.m_csQIViewArr[(int)_qryID]);
			urlBuilder.RemoveParam(SearchWPCommon.m_csQIStartAtArr[(int)_qryID]);
			if (_qryID == QueryId.Query1)
			{
				urlBuilder.RemoveParam("v");
				urlBuilder.RemoveParam("start");
			}
		}
		if (fullResultLocationList != null && fullResultLocationList[0] != null && fullResultLocationList[0].Config.Type != LocationType.FASTSearch)
		{
			ResultsView resultsView = ResultsView.Relevance;
			if (!string.IsNullOrEmpty(queryReader.DefaultSort))
			{
				if (string.Compare(queryReader.DefaultSort, "date", StringComparison.OrdinalIgnoreCase) == 0)
				{
					resultsView = ResultsView.Modified_Date;
				}
			}
			else
			{
				resultsView = DefaultSort;
			}
			string text = string.Empty;
			switch (resultsView)
			{
			case ResultsView.Relevance:
				text = "0";
				argList.SetParameter("ResultsBy", string.Empty, (object)(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRResultsBy) + WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRRelevance)));
				if (DateView || DefaultSort == ResultsView.Modified_Date)
				{
					urlBuilder.SetParam(SearchWPCommon.m_csQIViewArr[(int)_qryID], "date");
					string uRL2 = urlBuilder.URL;
					argList.SetParameter("ViewByUrl", string.Empty, (object)uRL2);
					argList.SetParameter("ViewByValue", string.Empty, (object)(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRViewBy) + WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRDate)));
				}
				break;
			case ResultsView.Modified_Date:
				text = "1";
				argList.SetParameter("ResultsBy", string.Empty, (object)(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRResultsBy) + WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRDate)));
				if (RelevanceView || DefaultSort == ResultsView.Relevance)
				{
					urlBuilder.SetParam(SearchWPCommon.m_csQIViewArr[(int)_qryID], "relevance");
					string uRL = urlBuilder.URL;
					argList.SetParameter("ViewByUrl", string.Empty, (object)uRL);
					argList.SetParameter("ViewByValue", string.Empty, (object)(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRViewBy) + WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRRelevance)));
				}
				break;
			}
			if (RelevanceView || DateView)
			{
				argList.SetParameter("ShowDropDown", string.Empty, (object)"true");
			}
			else
			{
				argList.SetParameter("ShowDropDown", string.Empty, (object)"false");
			}
			argList.SetParameter("DropDownOption", string.Empty, (object)text);
			argList.SetParameter("Relevancy", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRRelevance));
			argList.SetParameter("ModifiedDate", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_ModifiedDate));
			argList.SetParameter("SortOptions", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_SortOptions));
		}
		argList.SetParameter("SortBy", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_SortBy));
		argList.SetParameter("PictureTaken", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_PictureTaken));
		argList.SetParameter("Multiply", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_Multiply));
		if (MoreResultsLink != null && _qryID != QueryId.Query1 && !string.IsNullOrEmpty(base.FixedQuery))
		{
			if (string.IsNullOrEmpty(MoreResultsText))
			{
				MoreResultsText = "More results ...";
			}
			argList.SetParameter("MoreResultsText", string.Empty, (object)MoreResultsText);
			argList.SetParameter("MoreResultsLink", string.Empty, (object)MoreResultsLink);
		}
		if (base.RemoveDuplicates)
		{
			argList.SetParameter("CollapseDuplicatesText", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRViewDuplicates));
			IUrlBuilder urlBuilder2 = WebPartPlatform.Current.CreateUrlBuilder(rawUrl.Split(split)[0]);
			urlBuilder2.CopyAllParams();
			urlBuilder2.RemoveParam(SearchWPCommon.m_csQIStartAtArr[(int)_qryID]);
			if (_qryID == QueryId.Query1)
			{
				urlBuilder2.RemoveParam("start");
			}
			urlBuilder2.RemoveParam("k");
			string param = urlBuilder2.GetParam("k");
			if (!string.IsNullOrEmpty(param))
			{
				urlBuilder2.SetParam("k", string.Empty);
				string text2 = urlBuilder2.URL + "$$COLLAPSE_PARAM$$%20";
				argList.SetParameter("CollapsingStatusLink", string.Empty, (object)text2);
			}
		}
		string text3 = queryReader.Keywords;
		if (string.IsNullOrEmpty(text3))
		{
			text3 = string.Empty;
		}
		argList.SetParameter("Keyword", string.Empty, (object)text3);
		argList.SetParameter("DisplayDiscoveredDefinition", string.Empty, (object)_displayDiscoveredDefinition);
		if (fullResultLocationList != null && fullResultLocationList[0] != null && fullResultLocationList[0].Config.Type != LocationType.FASTSearch && _DisplayAlertMeLink && _showActionLinks)
		{
			argList.SetParameter("AlertMeText", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_QSAlerts_Text));
			string text4 = "javascript:" + strCreateAlertMeFunc + "();";
			argList.SetParameter("AlertMeLink", string.Empty, (object)text4);
		}
		SPContext current2 = SPContext.Current;
		if (current2 == null)
		{
			throw new ArgumentNullException("SPContext.Current");
		}
		SPWeb web = current2.Web;
		if (web == null)
		{
			throw new ArgumentNullException("SPContext.Current.Web");
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (web.AllowRssFeeds && _DisplayRSSLink && _showActionLinks)
		{
			string locResourceString = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_QSRSS_Text);
			argList.SetParameter("SrchRSSText", string.Empty, (object)locResourceString);
			string text5 = queryReader.GetSearchedQueryString();
			if (!string.IsNullOrEmpty(text5) && fullResultLocationList != null && fullResultLocationList.Count > 0 && !string.IsNullOrEmpty(fullResultLocationList[0].SupplementaryQueries))
			{
				text5 = text5 + "&a=" + fullResultLocationList[0].SupplementaryQueries;
			}
			string serverRelativeUrl = web.ServerRelativeUrl;
			string url = web.Url;
			string empty = string.Empty;
			empty = (string.IsNullOrEmpty(serverRelativeUrl) ? "/_layouts/srchrss.aspx" : ((!serverRelativeUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase)) ? (serverRelativeUrl + "/_layouts/srchrss.aspx") : (serverRelativeUrl + "_layouts/srchrss.aspx")));
			Uri uri = new Uri(SPAlternateUrl.ContextUri, ((Control)(object)this).Page.Request.RawUrl);
			string originalString = uri.OriginalString;
			stringBuilder.Append(url);
			stringBuilder.Append("/_layouts/srchrss.aspx");
			if (text5.Length > 0)
			{
				if (fullResultLocationList != null && fullResultLocationList[0].EnablePhonetic)
				{
					text5 += "&ep=1";
				}
				if (fullResultLocationList != null && fullResultLocationList[0].EnableNicknames)
				{
					text5 += "&en=1";
				}
				if (fullResultLocationList != null && fullResultLocationList[0].EnableStemming)
				{
					text5 += "&es=1";
				}
				empty = empty + text5 + "&source=" + WebPartPlatform.Current.UrlKeyValueEncode(originalString);
				stringBuilder.Append(text5);
			}
			else
			{
				empty = empty + "?source=" + WebPartPlatform.Current.UrlKeyValueEncode(originalString);
				stringBuilder.Append(text5);
			}
			if (fullResultLocationList != null && fullResultLocationList[0] != null && fullResultLocationList[0].Config.Type == LocationType.FASTSearch)
			{
				empty = empty + "&provider=" + LocationType.FASTSearch.ToString("G");
				stringBuilder.Append("&provider=" + LocationType.FASTSearch.ToString("G"));
			}
			argList.SetParameter("SrchRSSLink", string.Empty, (object)empty);
			string key = "SearchRssLinkScriptKey_" + ((Control)(object)this).ClientID;
			if (!((Control)(object)this).Page.ClientScript.IsStartupScriptRegistered(((object)this).GetType(), key))
			{
				new StringBuilder();
				string script = string.Format(CultureInfo.CurrentUICulture, "\r\n<script type='text/javascript'>\r\n<!--\r\nvar headers = document.getElementsByTagName('head');\r\nif (headers != null && headers.length > 0) {{\r\n    var headElmt = headers[0];\r\n    if (headElmt != null) {{\r\n        var linkNode = document.createElement('link');\r\n        linkNode.type = 'application/rss+xml';\r\n        linkNode.rel = 'alternate';\r\n        linkNode.title = '{0}';\r\n        linkNode.href = '{1}';\r\n        headElmt.appendChild(linkNode);\r\n    }}\r\n}}\r\n// -->\r\n</script>\r\n", new object[2]
				{
					SPHttpUtility.EcmaScriptStringLiteralEncode(locResourceString),
					SPHttpUtility.EcmaScriptStringLiteralEncode(empty)
				});
				((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), key, script);
			}
		}
		string text6 = string.Empty;
		if (HttpContext.Current != null)
		{
			text6 = HttpContext.Current.Request.UserAgent;
		}
		if (_showActionLinks)
		{
			string locResourceString2 = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_QSSP_Text);
			argList.SetParameter("SearchProviderText", string.Empty, (object)locResourceString2);
			string locResourceString3 = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_QSSPALT_Text);
			argList.SetParameter("SearchProviderAlt", string.Empty, (object)locResourceString3);
			string serverRelativeUrl2 = web.ServerRelativeUrl;
			StringBuilder stringBuilder2 = new StringBuilder();
			if (string.IsNullOrEmpty(serverRelativeUrl2))
			{
				stringBuilder2.Append('/');
				stringBuilder2.Append("_layouts/srchconnectorgenerator.aspx");
			}
			else
			{
				stringBuilder2.Append(StringUtils.ConcatUrls(serverRelativeUrl2, "_layouts/srchconnectorgenerator.aspx"));
			}
			Uri uri2 = new Uri(SPAlternateUrl.ContextUri, ((Control)(object)this).Page.Request.RawUrl);
			string originalString2 = uri2.OriginalString;
			stringBuilder2.Append("?resultslink=");
			stringBuilder2.Append(WebPartPlatform.Current.UrlKeyValueEncode(TrimKeyword(originalString2)));
			if (stringBuilder.Length > 0)
			{
				stringBuilder2.Append("&rsslink=");
				stringBuilder2.Append(WebPartPlatform.Current.UrlKeyValueEncode(TrimKeyword(stringBuilder.ToString())));
			}
			string empty2 = string.Empty;
			try
			{
				empty2 = fullResultLocationList[0].Config.InternalName;
			}
			catch (Exception)
			{
				ULS.SendTraceTag(1684942905u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "FullLocationList is not available");
				throw;
			}
			if (!string.IsNullOrEmpty(empty2))
			{
				stringBuilder2.Append("&locationname=");
				stringBuilder2.Append(WebPartPlatform.Current.UrlKeyValueEncode(empty2));
			}
			if (fullResultLocationList != null && fullResultLocationList[0] != null && fullResultLocationList[0].Config.Type == LocationType.FASTSearch)
			{
				stringBuilder2.Append("&provider=" + LocationType.FASTSearch.ToString("G"));
			}
			if (ShowWindowsSearch && !string.IsNullOrEmpty(empty2) && !string.IsNullOrEmpty(text6) && text6.IndexOf("Windows NT 6.1", StringComparison.OrdinalIgnoreCase) > -1)
			{
				argList.SetParameter("SearchProviderLink", string.Empty, (object)stringBuilder2.ToString());
			}
			HtmlHead header = ((Control)(object)this).Page.Header;
			if (header != null && !string.IsNullOrEmpty(((Control)(object)this).ID))
			{
				stringBuilder2.Append("&s=0");
				string script2 = string.Format(CultureInfo.CurrentUICulture, "\r\n<script type='text/javascript'>\r\n<!--\r\ndocument.write('<link rel=\"search\" type=\"application/opensearchdescription+xml\" title=\"{0}\" href=\"{1}\" />');\r\n// -->\r\n</script>\r\n", new object[2]
				{
					HttpEncodingUtility.HtmlAttributeEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_WindowsSearchFromIE)),
					HttpEncodingUtility.HtmlAttributeEncode(stringBuilder2.ToString())
				});
				string key2 = "SearchConnectorProviderKey_" + ((Control)(object)this).ID;
				if (!((Control)(object)this).Page.ClientScript.IsStartupScriptRegistered(((object)this).GetType(), key2))
				{
					((Control)(object)this).Page.ClientScript.RegisterStartupScript(((object)this).GetType(), key2, script2);
				}
			}
		}
		string locResourceString4 = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_ThisList_Label);
		if (string.IsNullOrEmpty(queryReader.Scope) || !queryReader.Scope.Equals(locResourceString4, StringComparison.CurrentCultureIgnoreCase))
		{
			argList.SetParameter("IsThisListScope", string.Empty, (object)false);
		}
		else
		{
			argList.SetParameter("IsThisListScope", string.Empty, (object)true);
		}
		if (fullResultLocationList != null && fullResultLocationList[0] != null && fullResultLocationList[0].Config.Type == LocationType.FASTSearch)
		{
			argList.SetParameter("EnableSimilarFind", string.Empty, (object)EnableSimilarFind);
			string rawUrl2 = ((Control)(object)this).Page.Request.RawUrl;
			IUrlBuilder urlBuilder3 = WebPartPlatform.Current.CreateUrlBuilder(rawUrl2.Split(split)[0]);
			urlBuilder3.CopyAllParams();
			urlBuilder3.RemoveParam("similarto");
			urlBuilder3.RemoveParam("rpf_sortsimilar:enabled");
			urlBuilder3.RemoveParam("similartype");
			urlBuilder3.RemoveParam("start1");
			argList.SetParameter("SimilarFindBaseURL", string.Empty, (object)urlBuilder3.URL);
			StringBuilder stringBuilder3 = new StringBuilder("&Source=");
			stringBuilder3.Append(WebPartPlatform.Current.UrlKeyValueEncode(SPAlternateUrl.ContextUri.AbsoluteUri));
			argList.SetParameter("ViewInBrowserReturnUrl", string.Empty, (object)stringBuilder3.ToString());
			argList.SetParameter("EnableDocumentPreviewPowerPoint", string.Empty, (object)EnableDocumentPreviewPowerPoint);
			argList.SetParameter("EnableDocumentPreviewWord", string.Empty, (object)EnableDocumentPreviewWord);
			argList.SetParameter("PreviewWindowSize", string.Empty, (object)PreviewWindowSize);
			argList.SetParameter("ThumbnailTooltip", string.Empty, (object)SPEncode.ScriptEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.CoreResultsToolPart_FS_ThumbnailTooltip)));
			argList.SetParameter("ThumbnailTooltipLoading", string.Empty, (object)SPEncode.ScriptEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.CoreResultsToolPart_FS_ThumbnailTooltipLoading)));
			argList.SetParameter("ThumbnailTooltipEmptyPres", string.Empty, (object)SPEncode.ScriptEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.CoreResultsToolPart_FS_ThumbnailTooltipEmptyPres)));
			argList.SetParameter("ThumbnailTooltipLoadingFailed", string.Empty, (object)SPEncode.ScriptEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.CoreResultsToolPart_FS_ThumbnailTooltipLoadingFailed)));
			argList.SetParameter("OpenPreviewLink", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.CoreResultsToolPart_FS_OpenPreviewLink));
			argList.SetParameter("ClosePreviewLink", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.CoreResultsToolPart_FS_ClosePreviewLink));
			argList.SetParameter("TotalDocumentPreview", string.Empty, (object)TotalNumberDocumentPreview);
			argList.SetParameter("ConcurrentDocumentPreview", string.Empty, (object)ConcurrentNumberDocumentPreview);
			SPContext context = SPContext.GetContext(HttpContext.Current);
			if (context != null && context.Site != null)
			{
				argList.SetParameter("AAMZone", string.Empty, (object)string.Concat((int)context.Site.Zone));
			}
			else
			{
				argList.SetParameter("AAMZone", string.Empty, (object)string.Concat(0));
			}
			argList.SetParameter("FindSimilarLinkText", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.CoreResultsToolPart_FS_FindSimilarLinkText));
			argList.SetParameter("DuplicatesLinkText", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.CoreResultsToolPart_FS_DuplicatesLinkText));
		}
		if (ShowLangPicker)
		{
			UserPreference userPreference = UserPreference.GetUserPreference();
			if (userPreference != null && userPreference.QueryLanguages != null && userPreference.QueryLanguages.Length > 1)
			{
				argList.SetParameter("LangPickerHeading", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBox_LanguagePicker_Heading));
				StringBuilder stringBuilder4 = new StringBuilder();
				IUrlBuilder urlBuilder4 = WebPartPlatform.Current.CreateUrlBuilder(rawUrl.Split(split)[0]);
				urlBuilder4.CopyAllParams();
				urlBuilder4.RemoveParam(SearchCommon.QIQueryLanguageIDArr[(int)_qryID]);
				int[] queryLanguages = userPreference.QueryLanguages;
				for (int i = 0; i < queryLanguages.Length; i++)
				{
					int num = queryLanguages[i];
					urlBuilder4.SetParam(SearchCommon.QIQueryLanguageIDArr[(int)_qryID], num.ToString(CultureInfo.InvariantCulture));
					AppendLangPickerItemXml(stringBuilder4, num, urlBuilder4.URL, queryReader.QueryLanguageID == num);
				}
				XmlDocument xmlDocument = new XmlDocument();
				XmlDocumentFragment xmlDocumentFragment = xmlDocument.CreateDocumentFragment();
				xmlDocumentFragment.InnerXml = stringBuilder4.ToString();
				argList.SetParameter("LangPickerNodeSet", string.Empty, (object)xmlDocumentFragment.CreateNavigator().Select("language"));
			}
		}
		argList.SetParameter("NoFixedQuery", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRNoFixedQuery));
		argList.SetParameter("NoKeyword", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRNoKeyword));
		argList.SetParameter("NoResults", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRNoResults));
		argList.SetParameter("NoResults1", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRNoResults1));
		argList.SetParameter("NoResults2", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRNoResults2));
		argList.SetParameter("NoResults3", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRNoResults3));
		argList.SetParameter("NoResults4", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRNoResults4));
		argList.SetParameter("ResultsNotFound", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_ResultsNotFound));
		argList.SetParameter("NoResultsSuggestion", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_NoResultsSuggestion));
		argList.SetParameter("NoResultsSuggestion1", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_NoResultsSuggestion1));
		argList.SetParameter("NoResultsSuggestion2", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_NoResultsSuggestion2));
		argList.SetParameter("NoResultsSuggestion3", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_NoResultsSuggestion3));
		argList.SetParameter("NoResultsSuggestion4", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_NoResultsSuggestion4));
		if (web.WebTemplate.Equals("SRCHCEN", StringComparison.OrdinalIgnoreCase))
		{
			argList.SetParameter("NoResultsSuggestion5", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_NoResultsSuggestion5));
		}
		if (SearchHelper.IsSearchSKU)
		{
			argList.SetParameter("IsSearchServer", string.Empty, (object)"1");
		}
		argList.SetParameter("AdditionalResources", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_AdditionalResources));
		argList.SetParameter("AdditionalResources1", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_AdditionalResources1));
		argList.SetParameter("AdditionalResources2", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_AdditionalResources2));
		argList.SetParameter("Period", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_Period));
		argList.SetParameter("SearchHelp", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_SearchHelp));
		argList.SetParameter("DefinitionIntro", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRDefinition_Intro));
		argList.SetParameter("Tags", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_Tags));
		argList.SetParameter("Authors", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_Authors));
		argList.SetParameter("Date", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_Date));
		argList.SetParameter("Size", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_Size));
		argList.SetParameter("ViewInBrowser", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_ViewInBrowser));
	}

	private static string TrimKeyword(string inputUrl)
	{
		string[] array = inputUrl.Split(new char[1] { '?' }, 2);
		if (array.Length == 2 && !string.IsNullOrEmpty(array[1]))
		{
			string[] array2 = array[1].Split('&');
			string[] array3 = array2;
			foreach (string text in array3)
			{
				if (text.StartsWith("k=", StringComparison.OrdinalIgnoreCase))
				{
					string text2 = text + '&';
					if (array[1].Contains(text2))
					{
						return array[0] + '?' + array[1].Replace(text2, "");
					}
					if (array[1].Contains(text))
					{
						return array[0] + '?' + array[1].Replace(text, "");
					}
				}
			}
		}
		return inputUrl;
	}

	internal string PrefixPartSpecificID(string str)
	{
		return strUniqueNamePrefix + str;
	}

	private bool NoResults()
	{
		if (qdra == null)
		{
			return true;
		}
		foreach (LocationList item in qdra)
		{
			if (item != null && item.ReturnedResults > 0)
			{
				return false;
			}
		}
		return true;
	}

	private void ValidateColumnsXml(string columnsXml)
	{
		if (!string.IsNullOrEmpty(columnsXml))
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.CloseInput = true;
			xmlReaderSettings.XmlResolver = null;
			XmlReaderSettings settings = xmlReaderSettings;
			using (XmlReader reader = XmlReader.Create(new StringReader(columnsXml), settings))
			{
				xmlDocument.Load(reader);
			}
			ParseColumnInfo(xmlDocument);
		}
	}

	private void ParseColumnInfo(XmlDocument doc)
	{
		if (selectColumnsCollection == null)
		{
			selectColumnsCollection = new StringCollection();
		}
		else
		{
			selectColumnsCollection.Clear();
		}
		XmlNodeList elementsByTagName = doc.GetElementsByTagName("Column");
		foreach (XmlElement item in elementsByTagName)
		{
			string attribute = item.GetAttribute("Name");
			selectColumnsCollection.Add(attribute);
		}
	}

	private void ThrowIfInternalException()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (internalException != null)
		{
			throw new WebPartPageUserException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_SearchInternalError_Text), internalException);
		}
	}

	protected override XPathNavigator GetXPathNavigator(string viewPath)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " GetXPathNavigator";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (bIsSrhdcError || _QueryError.HasError)
			{
				return null;
			}
			try
			{
				if (!ShowSearchResults)
				{
					xmlResponseDoc = new XmlDocument();
					XmlElement xmlElement = xmlResponseDoc.CreateElement("All_Results");
					SortXsltList sortXsltList = CreateSortXml();
					if (sortXsltList != null && sortXsltList.SortList != null && sortXsltList.SortList.Count > 0)
					{
						XmlElement asXmlNode = sortXsltList.GetAsXmlNode(xmlResponseDoc);
						if (asXmlNode != null)
						{
							xmlElement.AppendChild(asXmlNode);
						}
					}
					xmlResponseDoc.AppendChild(xmlElement);
					return xmlResponseDoc.CreateNavigator();
				}
				EnsureWebpartReady();
				CoreResultsDatasource coreResultsDatasource = ((DataFormWebPart)this).DataSource as CoreResultsDatasource;
				CoreResultsDatasourceView coreResultsDatasourceView = coreResultsDatasource.GetView() as CoreResultsDatasourceView;
				xmlResponseDoc = coreResultsDatasourceView.GetXmlResponseDoc(null);
				XPathNavigator result = ((xmlResponseDoc == null) ? null : xmlResponseDoc.CreateNavigator());
				base.ShouldRender = true;
				return result;
			}
			catch (SrhdcNoKeywordException)
			{
				xmlResponseDoc = new XmlDocument();
				XmlElement newChild = xmlResponseDoc.CreateElement("All_Results");
				xmlResponseDoc.AppendChild(newChild);
				bIsNoKeywordException = true;
				return xmlResponseDoc.CreateNavigator();
			}
			catch (SrhdcException ex2)
			{
				_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, base.ShowMessages));
				bIsSrhdcError = true;
				errorId = ex2.ErrorCode;
				if (ex2.InnerException != null)
				{
					_QueryError.AddMessage(ErrorLevel.Info, ex2.ToString());
				}
				return null;
			}
			catch (Exception ex3)
			{
				_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex3, base.ShowMessages));
				return null;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal override void SetQueryLoggingValues()
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		base.SetQueryLoggingValues();
		if (!(((DataFormWebPart)this).DataSource is SearchResultsBaseDatasource searchResultsBaseDatasource))
		{
			ULS.SendTraceTag(1702442873u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "Data source is null.");
			throw new WebPartPageUserException(_DataSourceIsNullError);
		}
		SearchResultsBaseDatasourceView view = searchResultsBaseDatasource.GetView();
		if (view.LocationList == null || view.LocationList.Count != 1 || view.LocationList[0].Config.Type == LocationType.OpenSearch)
		{
			return;
		}
		try
		{
			view.LocationList[0].QueryInfo.ResultView = (short)(ResultsView)Enum.Parse(typeof(ResultsView), queryReader.DefaultSort, ignoreCase: true);
		}
		catch (ArgumentException)
		{
			view.LocationList[0].QueryInfo.ResultView = 0;
		}
	}

	protected override void SetVisualization()
	{
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		if (!base.UseLocationVisualization || string.IsNullOrEmpty(EffectiveLocation))
		{
			return;
		}
		LocationConfigurationCollection locationConfigurations = LocationCacheManager.GetLocationCache((SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current), forceRefresh: false).LocationConfigurations;
		LocationConfiguration configuration = null;
		locationConfigurations.TryGetLocationConfigurationByInternalName(EffectiveLocation, out configuration);
		if (configuration == null)
		{
			ULS.SendTraceTag(1684942945u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "CoreResultsWebpart: Couldnt find location with internal name {0}", EffectiveLocation);
			return;
		}
		if (configuration.FullVisualization == null)
		{
			ULS.SendTraceTag(1684942946u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "CoreResultsWebpart: Couldnt find full visualisation for location: {0}", EffectiveLocation);
			return;
		}
		if (!string.Equals(((DataFormWebPart)this).Xsl, configuration.FullVisualization.Xsl, StringComparison.Ordinal))
		{
			string text = ((Part)(object)this).Title + " SetVisualization";
			SPMonitoredScope val = new SPMonitoredScope(text);
			try
			{
				((DataFormWebPart)this).Xsl = configuration.FullVisualization.Xsl;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		base.PropertiesToRetrieve = configuration.FullVisualization.Properties;
		if (ShowSearchResults)
		{
			((DataFormWebPart)this).SampleData = configuration.FullVisualization.SampleData;
		}
		else
		{
			((DataFormWebPart)this).SampleData = "<All_Results></All_Results>";
		}
	}

	protected override void CreateDataSource()
	{
		((DataFormWebPart)this).DataSource = new CoreResultsDatasource(this);
	}

	protected override void ConfigureDataSourceProperties()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (!ShowSearchResults)
		{
			return;
		}
		base.ConfigureDataSourceProperties();
		if (!(((DataFormWebPart)this).DataSource is CoreResultsDatasource coreResultsDatasource))
		{
			throw new WebPartPageUserException(_DataSourceIsNullError);
		}
		coreResultsDatasource.Location = EffectiveLocation;
		coreResultsDatasource.ResultsPerPage = ((base.ResultsPerPage >= 1 && base.ResultsPerPage <= 50) ? base.ResultsPerPage : 10);
		coreResultsDatasource.SupplementalQuery = coreResultsDatasource.SupplementalQuery + " " + queryReader.AppendedQuery;
		LocationConfigurationCollection locationConfigurations = LocationCacheManager.GetLocationCache((SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current), forceRefresh: false).LocationConfigurations;
		LocationConfiguration configuration = null;
		locationConfigurations.TryGetLocationConfigurationByInternalName(EffectiveLocation, out configuration);
		if (configuration != null && configuration.Type == LocationType.FASTSearch)
		{
			string defaultFASTSearchSort = qdra.DefaultFASTSearchSort;
			if (!string.IsNullOrEmpty(defaultFASTSearchSort))
			{
				defaultFASTSearchSort = SPHttpUtility.UrlKeyValueEncode(defaultFASTSearchSort);
				if (defaultFASTSearchSort.StartsWith("%2d", StringComparison.OrdinalIgnoreCase))
				{
					coreResultsDatasource.SortOrder.Add(defaultFASTSearchSort.Substring(3), SortDirection.Descending);
				}
				else if (defaultFASTSearchSort.StartsWith("%2b", StringComparison.OrdinalIgnoreCase))
				{
					coreResultsDatasource.SortOrder.Add(defaultFASTSearchSort.Substring(3), SortDirection.Ascending);
				}
				else
				{
					coreResultsDatasource.SortOrder.Add(defaultFASTSearchSort, SortDirection.Ascending);
				}
			}
		}
		else if (!string.IsNullOrEmpty(queryReader.DefaultSort))
		{
			if (string.Compare(queryReader.DefaultSort, "date", ignoreCase: false, CultureInfo.InvariantCulture) == 0)
			{
				coreResultsDatasource.SortOrder.Add("Write", SortDirection.Descending);
			}
		}
		else if (ResultsView.Modified_Date == ((CoreResultsWebPart)coreResultsDatasource.ParentWebpart).DefaultSort)
		{
			coreResultsDatasource.SortOrder.Add("Write", SortDirection.Descending);
		}
		if (!string.IsNullOrEmpty(queryReader.RankingModelID))
		{
			coreResultsDatasource.RankingModelID = queryReader.RankingModelID;
		}
		if (!base.UseLocationVisualization)
		{
			coreResultsDatasource.PropertiesToRetrieve = base.PropertiesToRetrieve;
		}
	}

	protected override bool RequiresWebPartClientScript()
	{
		return false;
	}

	private static void AppendLangPickerItemXml(StringBuilder sb, int lcid, string url, bool selected)
	{
		if (sb == null)
		{
			return;
		}
		string queryLanguageDisplayName = SearchAdminUtils.GetQueryLanguageDisplayName(lcid);
		if (!string.IsNullOrEmpty(queryLanguageDisplayName) && !string.IsNullOrEmpty(url))
		{
			sb.Append("<");
			sb.Append("language");
			sb.Append(" title=\"");
			sb.Append(HttpEncodingUtility.HtmlAttributeEncode(queryLanguageDisplayName));
			sb.Append("\" url=\"");
			sb.Append(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.NoEncode(url)));
			sb.Append("\" selected=\"");
			if (selected)
			{
				sb.Append("true");
			}
			else
			{
				sb.Append("false");
			}
			sb.Append("\"/>");
		}
	}
}
