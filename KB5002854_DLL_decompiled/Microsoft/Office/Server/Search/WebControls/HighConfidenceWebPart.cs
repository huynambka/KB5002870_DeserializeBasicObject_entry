using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:HighConfidenceWebPart")]
public sealed class HighConfidenceWebPart : SearchResultsBaseWebPart
{
	private IQueryUIError m_error;

	private bool m_bIsSrhdcError;

	private bool m_bForceOnInit = true;

	private QueryManager m_qdra;

	private QueryId _qryId;

	private bool _displayTerm = true;

	private bool _displayDefinition = true;

	private bool _displayBestBetTitle = true;

	private bool _displayDescription = true;

	private bool _displayUrl = true;

	private int _bbLimit = 3;

	private bool _displayHCTitle = true;

	private bool _displayHCImage = true;

	private bool _displayHCDescription;

	private bool _displayHCProps = true;

	private int _resultsPerTypeLimit = 1;

	private int _sharedPropertiesVersion = 3;

	private bool NeedHighConfidenceResults
	{
		get
		{
			if (!_displayHCImage && !_displayHCDescription && !_displayHCProps)
			{
				return _displayHCTitle;
			}
			return true;
		}
	}

	private bool NeedSpecialTerms
	{
		get
		{
			if (!_displayDefinition && !_displayDescription && !_displayBestBetTitle && !_displayUrl)
			{
				return _displayTerm;
			}
			return true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_QueryId", "SearchResults_HCResults", "SearchResults_QueryId_ToolTip")]
	[WebBrowsable(true)]
	public QueryId QueryID
	{
		get
		{
			return _qryId;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_qryId = value;
			m_bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_HCTerm", "SearchResults_HCSt", "SearchResults_HCTerm_ToolTip")]
	[WebBrowsable(true)]
	public bool DisplayTerm
	{
		get
		{
			return _displayTerm;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_displayTerm = value;
			m_bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_HCDefinition", "SearchResults_HCSt", "SearchResults_HCDefinition_ToolTip")]
	[WebBrowsable(true)]
	public bool DisplayDefinition
	{
		get
		{
			return _displayDefinition;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_displayDefinition = value;
			m_bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_HCBBTitle", "SearchResults_HCBB", "SearchResults_HCBBTitle_ToolTip")]
	[WebBrowsable(true)]
	public bool DisplayBestBetTitle
	{
		get
		{
			return _displayBestBetTitle;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_displayBestBetTitle = value;
			m_bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_HCBBDesc", "SearchResults_HCBB", "SearchResults_HCBBDesc_ToolTip")]
	[WebBrowsable(true)]
	public bool DisplayDescription
	{
		get
		{
			return _displayDescription;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_displayDescription = value;
			m_bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_HCURL", "SearchResults_HCBB", "SearchResults_HCURL_ToolTip")]
	[WebBrowsable(true)]
	public bool DisplayUrl
	{
		get
		{
			return _displayUrl;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_displayUrl = value;
			m_bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_HCBBLimit", "SearchResults_HCBB", "SearchResults_HCBBLimit_ToolTip")]
	[WebBrowsable(true)]
	public int BestBetsLimit
	{
		get
		{
			return _bbLimit;
		}
		set
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			WebPartPlatform.Current.DemandPermission();
			if (value < 0 || value > 15)
			{
				throw new WebPartPageUserException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_HCNegative_Error));
			}
			_bbLimit = value;
			m_bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_HCTitle", "SearchResults_HC", "SearchResults_HCTitle_ToolTip")]
	[WebBrowsable(true)]
	public bool DisplayHCTitle
	{
		get
		{
			return _displayHCTitle;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_displayHCTitle = value;
			m_bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_HCImage", "SearchResults_HC", "SearchResults_HCImage_ToolTip")]
	[WebBrowsable(true)]
	public bool DisplayHCImage
	{
		get
		{
			return _displayHCImage;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_displayHCImage = value;
			m_bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_HCDesc", "SearchResults_HC", "SearchResults_HCDesc_ToolTip")]
	[WebBrowsable(true)]
	public bool DisplayHCDescription
	{
		get
		{
			return _displayHCDescription;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_displayHCDescription = value;
			m_bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_HCProp", "SearchResults_HC", "SearchResults_HCProp_ToolTip")]
	[WebBrowsable(true)]
	public bool DisplayHCProps
	{
		get
		{
			return _displayHCProps;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_displayHCProps = value;
			m_bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_HCLimit", "SearchResults_HC", "SearchResults_HCLimit_ToolTip")]
	[WebBrowsable(true)]
	public int ResultsPerTypeLimit
	{
		get
		{
			return _resultsPerTypeLimit;
		}
		set
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			WebPartPlatform.Current.DemandPermission();
			if (value < 0 || value > 15)
			{
				throw new WebPartPageUserException(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_HCNegative_Error));
			}
			_resultsPerTypeLimit = value;
			m_bForceOnInit = true;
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

	protected override ToolPart ToolPart => null;

	protected override bool ShouldToolPartShowDataSourceID => false;

	protected override bool ShouldToolPartShowParameterBindings => false;

	private bool IsBestBetsOnly
	{
		get
		{
			if (!_displayHCTitle && !_displayHCImage && !_displayHCDescription)
			{
				return !_displayHCProps;
			}
			return false;
		}
	}

	public HighConfidenceWebPart()
	{
		m_error = WebPartPlatform.Current.CreateQueryUIErrorObject();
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
		if (toolParts.Length == 3)
		{
			ToolPart val = toolParts[0];
			toolParts[0] = toolParts[2];
			toolParts[2] = toolParts[1];
			toolParts[1] = val;
		}
		return toolParts;
	}

	private void AssignOOBXsl()
	{
		if (IsBestBetsOnly)
		{
			((DataFormWebPart)this).Xsl = string.Format(CultureInfo.InstalledUICulture, "<xsl:stylesheet version=\"1.0\" \r\n    xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" \r\n    xmlns:srwrt=\"http://schemas.microsoft.com/WebParts/v3/searchresults/runtime\"\r\n    xmlns:ddwrt=\"http://schemas.microsoft.com/WebParts/v2/DataView/runtime\">\r\n<xsl:output method=\"xml\" indent=\"no\"/>\r\n<xsl:param name=\"BBLimit\">3</xsl:param>\r\n<xsl:param name=\"DisplayDefinition\">True</xsl:param>\r\n<xsl:param name=\"DisplayDescription\">False</xsl:param>\r\n<xsl:param name=\"DisplayHCDescription\">False</xsl:param>\r\n<xsl:param name=\"DisplayHCImage\">True</xsl:param>\r\n<xsl:param name=\"DisplayHCProps\">True</xsl:param>\r\n<xsl:param name=\"DisplayHCTitle\">True</xsl:param>\r\n<xsl:param name=\"DisplayTerm\">True</xsl:param>\r\n<xsl:param name=\"DisplayTitle\">True</xsl:param>\r\n<xsl:param name=\"DisplayUrl\">True</xsl:param>\r\n<xsl:param name=\"ResultsPerTypeLimit\">1</xsl:param>\r\n<xsl:param name=\"DisplayST\">True</xsl:param>\r\n<xsl:param name=\"DisplayBB\">True</xsl:param>\r\n<xsl:param name=\"DisplayHC\">True</xsl:param>\r\n<xsl:param name=\"ResponsibilityText\" />\r\n<xsl:param name=\"SkillsText\" />\r\n<xsl:param name=\"HighConfTitle\" />\r\n<xsl:param name=\"IsFirstPage\">True</xsl:param>\r\n<xsl:param name=\"BestBetTitle\"></xsl:param>\r\n<xsl:param name=\"RecommendationText\"></xsl:param>\r\n<xsl:param name=\"IsDesignMode\">True</xsl:param>\r\n\r\n<xsl:template match=\"All_Results/SpecialTermInformation\">\r\n <xsl:variable name=\"keyword\" select=\"Keyword\" />\r\n <xsl:if test=\"$DisplayST = 'True'\" >\r\n   <xsl:if test=\"($DisplayTerm = 'True'and string-length($keyword) &gt; 0) or ($DisplayDefinition = 'True' and string-length(Description) &gt; 0)\" >\r\n     <div class=\"srch-BB-Result\"> \r\n       <xsl:if test=\"$DisplayTerm = 'True'and string-length($keyword) &gt; 0\">  \r\n         <span class=\"srch-Title\">\r\n           <img src=\"/_layouts/images/star.png\" title=\"{{$RecommendationText}}\" />\r\n           <span class=\"srch-BBTitle\">\r\n               <strong>\r\n               <xsl:value-of select=\"$keyword\"/>\r\n               </strong>\r\n           </span>\r\n         </span>\r\n       </xsl:if>\r\n       <xsl:if test=\"$DisplayDefinition = 'True'\" >\r\n         <div class=\"srch-BB-Description2\">      \r\n         <xsl:value-of disable-output-escaping=\"yes\" select=\"Description\"/>\r\n         </div>\r\n       </xsl:if>   \r\n     </div>  \r\n   </xsl:if>   \r\n </xsl:if>\r\n</xsl:template>\r\n\r\n\r\n<xsl:template match=\"All_Results/BestBetResults/Result\"> \r\n <xsl:if test=\"$DisplayBB = 'True'\" >\r\n  <xsl:if test=\"position() &lt;= $BBLimit\" >\r\n  <xsl:variable name=\"url\" select=\"url\"/>\r\n  <xsl:variable name=\"id\" select=\"id\" />\r\n  <div class=\"srch-BB-Result\">\r\n  <xsl:if test=\"$DisplayTitle = 'True'\" >\r\n    <span class=\"srch-Title\"> \r\n     <img src=\"/_layouts/images/star.png\" title=\"{{$RecommendationText}}\" />\r\n     <span class=\"srch-BBTitle\">\r\n        <!-- links with the file scheme only work in ie if they are unescaped. For  \r\n             this reason here we will render the link using disable-output-escaping if the url \r\n             begins with file.-->\r\n        <xsl:choose>\r\n          <xsl:when test=\"substring($url,1,5) = 'file:' and $IsDesignMode = 'False'\">\r\n            <xsl:text     disable-output-escaping=\"yes\">&lt;a href=\"</xsl:text>\r\n            <xsl:value-of disable-output-escaping=\"yes\" select=\"srwrt:HtmlAttributeEncode($url)\" />\r\n            <xsl:text     disable-output-escaping=\"yes\">\" id=\"</xsl:text>\r\n            <xsl:value-of disable-output-escaping=\"yes\" select=\"srwrt:HtmlAttributeEncode(concat('BBR_',$id))\" />\r\n            <xsl:text     disable-output-escaping=\"yes\">\" title=\"</xsl:text>\r\n            <xsl:value-of disable-output-escaping=\"yes\" select=\"srwrt:HtmlAttributeEncode(title)\" />\r\n            <xsl:text     disable-output-escaping=\"yes\">\"&gt;</xsl:text>\r\n            <xsl:value-of disable-output-escaping=\"yes\" select=\"srwrt:HtmlEncode(title)\"/>\r\n            <xsl:text     disable-output-escaping=\"yes\">&lt;/a&gt;</xsl:text>\r\n          </xsl:when>\r\n          <xsl:otherwise>\r\n            <a id=\"{{concat('BBR_',$id)}}\">\r\n              <xsl:attribute name=\"href\">\r\n                <xsl:value-of  select=\"$url\"/>\r\n              </xsl:attribute>\r\n              <xsl:attribute name=\"title\">\r\n                <xsl:value-of select=\"title\"/>\r\n              </xsl:attribute>\r\n              <xsl:value-of select=\"title\"/> \r\n            </a> \r\n          </xsl:otherwise>\r\n        </xsl:choose>\r\n     </span>\r\n    </span>\r\n  </xsl:if>\r\n\r\n  <xsl:if test=\"$DisplayDescription = 'True' and description[. != '']\" >\r\n      <div class=\"srch-BB-Description2\">\r\n      <xsl:value-of select=\"description\"/> \r\n      </div>\r\n  </xsl:if>\r\n  <xsl:if test=\"$DisplayUrl = 'True'\" >\r\n     <div class=\"srch-BB-URL3\">\r\n     <span class=\"srch-BB-URL2\">\r\n      <xsl:value-of select=\"$url\"/> \r\n     </span>\r\n     </div>\r\n  </xsl:if>\r\n  </div>\r\n  </xsl:if>\r\n </xsl:if>   \r\n</xsl:template>\r\n\r\n<xsl:template match=\"All_Results/HighConfidenceResults/Result\"> \r\n <xsl:if test=\"$DisplayHC = 'True' and $IsFirstPage = 'True'\" >\r\n  <xsl:variable name=\"prefix\">IMNRC('</xsl:variable>\r\n  <xsl:variable name=\"suffix\">')</xsl:variable>\r\n  <xsl:variable name=\"url\" select=\"url\"/>\r\n  <xsl:variable name=\"id\" select=\"id\"/>\r\n  <xsl:variable name=\"pictureurl\" select=\"highconfidenceimageurl\"/>\r\n  <xsl:variable name=\"jobtitle\" select=\"highconfidencedisplayproperty1\"/>\r\n  <xsl:variable name=\"workphone\" select=\"highconfidencedisplayproperty2\"/>\r\n  <xsl:variable name=\"department\" select=\"highconfidencedisplayproperty3\"/>\r\n  <xsl:variable name=\"officenumber\" select=\"highconfidencedisplayproperty4\"/>\r\n  <xsl:variable name=\"preferredname\" select=\"highconfidencedisplayproperty5\"/>\r\n  <xsl:variable name=\"aboutme\" select=\"highconfidencedisplayproperty8\"/>\r\n  <xsl:variable name=\"responsibility\" select=\"highconfidencedisplayproperty9\"/>\r\n  <xsl:variable name=\"skills\" select=\"highconfidencedisplayproperty10\"/>\r\n  <xsl:variable name=\"workemail\" select=\"highconfidencedisplayproperty11\"/>\r\n  <xsl:variable name=\"imgid\" select=\"concat('HSR_IMG_',$id)\"/>\r\n\r\n  <div class=\"srch-HCMain \">\r\n  <span class=\"srch-HCSocDistTitle\">\r\n    <xsl:value-of select=\"$HighConfTitle\" />\r\n  </span> \r\n  <table class=\"psrch-HCresult\" CELLPADDING=\"0\" CELLSPACING=\"0\" BORDER=\"0\" width=\"100%\">\r\n    <tr>\r\n      <td class=\"psrch-imgcell\" width=\"0%\">\r\n        <xsl:if test = \"$DisplayHCImage = 'True'\">\r\n          <table class=\"psrch-profimg\" CELLPADDING=\"0\" CELLSPACING=\"0\" BORDER=\"0\" WIDTH=\"77px\" HEIGHT=\"77px\">\r\n            <tr>\r\n              <td align=\"middle\" valign=\"middle\">\r\n                <a href=\"{{$url}}\" id=\"{{concat('HSR_IMGL_',$id)}}\" title=\"{{$url}}\">\r\n                  <img id=\"{{$imgid}}\" alt=\"{{$preferredname}}\" border=\"0\" onload=\"resizeProfileImage('{{$imgid}}')\">\r\n                    <xsl:attribute name=\"src\">\r\n                    <xsl:choose>\r\n                      <xsl:when test = \"string-length($pictureurl) &gt; 0\"><xsl:value-of select=\"$pictureurl\" /></xsl:when>\r\n                      <xsl:otherwise>/_layouts/images/no_pic.gif</xsl:otherwise>\r\n\t\t\t\t    </xsl:choose>                    \r\n\t\t\t\t    </xsl:attribute>\r\n                  </img>\r\n                  <script>\r\n                    window.setTimeout(\"resizeProfileImage('<xsl:value-of select=\"$imgid\"/>')\", 1)\r\n                  </script>\r\n                </a>\r\n              </td>\r\n            </tr>\r\n          </table>\r\n        </xsl:if>\r\n      </td>\r\n      <td valign=\"top\" class=\"psrch-propcell\" width=\"100%\">\r\n        <span class=\"psrch-Title\">\r\n          <img border=\"0\" height=\"12\" width=\"12\" src=\"/_layouts/images/imnhdr.gif\" onload=\"{{concat($prefix, $workemail, $suffix)}}\" ShowOfflinePawn=\"1\" id=\"{{concat('HSRP_',$id)}}\" />\r\n          <a href=\"{{$url}}\" id=\"{{concat('HSR_',$id)}}\">\r\n            <xsl:value-of select=\"$preferredname\"/>\r\n          </a>\r\n        </span>\r\n        <br/>\r\n        <div class=\"psrch-Description\">\r\n          <xsl:call-template name=\"DisplayOfficeProfile\">\r\n            <xsl:with-param name=\"title\" select=\"$jobtitle\" />\r\n            <xsl:with-param name=\"dep\" select=\"$department\" />\r\n            <xsl:with-param name=\"phone\" select=\"$workphone\" />\r\n            <xsl:with-param name=\"office\" select=\"$officenumber\" />\r\n          </xsl:call-template>\r\n        </div>\r\n        <div class=\"psrch-Description\">\r\n          <xsl:choose>\r\n            <xsl:when test=\"$aboutme[. != '']\">\r\n              <xsl:value-of disable-output-escaping=\"yes\" select=\"$aboutme\"/>\r\n              <br/>\r\n            </xsl:when>\r\n          </xsl:choose>\r\n          <xsl:choose>\r\n            <xsl:when test=\"$responsibility[. != ''] or $skills[. != '']\">\r\n              <xsl:choose>\r\n                <xsl:when test=\"$responsibility[. != '']\">\r\n                  <span class=\"psrch-PropLabel\">\r\n                    <xsl:value-of disable-output-escaping=\"yes\" select=\"$ResponsibilityText\"/>\r\n                  </span>\r\n                  <span class=\"psrch-PropValue\">\r\n                    <xsl:value-of select=\"translate($responsibility,';',',')\"/>\r\n                    <xsl:text> </xsl:text>\r\n                  </span>\r\n                </xsl:when>\r\n              </xsl:choose>\r\n              <xsl:choose>\r\n                <xsl:when test=\"$skills[. != '']\">\r\n                  <xsl:if test=\"$responsibility[. != ''] and $skills[. != '']\">\r\n                    <br/>\r\n                  </xsl:if>\r\n                  <span class=\"psrch-PropLabel\">\r\n                    <xsl:value-of disable-output-escaping=\"yes\" select=\"$SkillsText\"/>\r\n                  </span>\r\n                  <span class=\"psrch-PropValue\">\r\n                    <xsl:value-of select=\"translate($skills,';',',')\"/>\r\n                  </span>\r\n                </xsl:when>\r\n              </xsl:choose>\r\n              <br/>\r\n            </xsl:when>\r\n            <xsl:otherwise><span /></xsl:otherwise>\r\n          </xsl:choose>\r\n        </div>\r\n      </td>\r\n    </tr>\r\n  </table>          \r\n  </div>\r\n </xsl:if>   \r\n</xsl:template>\r\n\r\n<!-- XSL transformation starts here -->\r\n<xsl:template match=\"/\">\r\n    <xsl:call-template name=\"dvt_1.body\"/>     \r\n</xsl:template> \r\n\r\n<xsl:template name=\"DisplayOfficeProfile\">\r\n  <xsl:param name=\"title\" />\r\n  <xsl:param name=\"dep\" />\r\n  <xsl:param name=\"phone\" />\r\n  <xsl:param name=\"office\" />\r\n\r\n  <span class=\"psrch-Metadata\">\r\n  <xsl:if test='string-length($title) &gt; 0'>   \r\n   <xsl:value-of select=\"$title\" />  \r\n   -\r\n  </xsl:if>\r\n  <xsl:if test='string-length($dep) &gt; 0'>   \r\n   <xsl:value-of select=\"$dep\" />  \r\n   -\r\n  </xsl:if>\r\n  <xsl:if test='string-length($phone) &gt; 0'>   \r\n   <xsl:value-of select=\"$phone\" />  \r\n   -\r\n  </xsl:if>\r\n  <xsl:if test='string-length($office) &gt; 0'>   \r\n   <xsl:value-of select=\"$office\" />  \r\n  </xsl:if>\r\n  </span>\r\n  <br/>\r\n</xsl:template>\r\n\r\n\r\n<xsl:template name=\"dvt_1.body\">\r\n<xsl:if test=\"(/*/*)\">\r\n  <div class=\"srch-BestBets\">\r\n    <xsl:if test=\"$IsFirstPage = 'True'\" >\r\n      <xsl:apply-templates />\r\n      <xsl:if test=\"string-length($BestBetTitle) &gt; 0\">\r\n        <div class=\"srch-BestBetsBottom\">\r\n        <div class=\"srch-BestBetsBottom2\">\r\n           <img alt=\"\" src=\"/_layouts/images/blank.gif\" />\r\n        </div>\r\n        </div>\r\n      </xsl:if>\r\n    </xsl:if>\r\n  </div>\r\n</xsl:if>\r\n</xsl:template>\r\n\r\n\r\n<!-- End of Stylesheet -->\r\n</xsl:stylesheet>");
			if (string.IsNullOrEmpty(((DataFormWebPart)this).SampleData))
			{
				((DataFormWebPart)this).SampleData = $"\r\n<All_Results>\r\n  <SpecialTermInformation>\r\n  <Keyword>{WebPartPlatform.Current.GetLocResourceString(LocStringId.BestBetResult_SampleData_Keyword)}</Keyword> \r\n  <Description>{WebPartPlatform.Current.GetLocResourceString(LocStringId.BestBetResult_SampleData_Keyword_Description)}</Description> \r\n  </SpecialTermInformation>\r\n  <BestBetResults>\r\n  <Result>\r\n  <id>1</id> \r\n  <title>{WebPartPlatform.Current.GetLocResourceString(LocStringId.BestBetResult_SampleData_Title1)}</title> \r\n  <url>http://example</url> \r\n  <description>{WebPartPlatform.Current.GetLocResourceString(LocStringId.BestBetResult_SampleData_Description1)}</description> \r\n  </Result>\r\n  <Result>\r\n  <id>2</id> \r\n  <title>{WebPartPlatform.Current.GetLocResourceString(LocStringId.BestBetResult_SampleData_Title2)}</title> \r\n  <url>http://windows/</url> \r\n  <description>{WebPartPlatform.Current.GetLocResourceString(LocStringId.BestBetResult_SampleData_Description2)}</description> \r\n  </Result>\r\n  </BestBetResults>\r\n  <HighConfidenceResults /> \r\n  </All_Results>\r\n";
			}
			return;
		}
		((DataFormWebPart)this).Xsl = string.Format(CultureInfo.InvariantCulture, "<xsl:stylesheet version=\"1.0\" \r\n    xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" \r\n    xmlns:srwrt=\"http://schemas.microsoft.com/WebParts/v3/searchresults/runtime\"\r\n    xmlns:ddwrt=\"http://schemas.microsoft.com/WebParts/v2/DataView/runtime\">\r\n<xsl:output method=\"xml\" indent=\"no\"/>\r\n<xsl:param name=\"BBLimit\">3</xsl:param>\r\n<xsl:param name=\"DisplayDefinition\">True</xsl:param>\r\n<xsl:param name=\"DisplayDescription\">False</xsl:param>\r\n<xsl:param name=\"DisplayHCDescription\">False</xsl:param>\r\n<xsl:param name=\"DisplayHCImage\">True</xsl:param>\r\n<xsl:param name=\"DisplayHCProps\">True</xsl:param>\r\n<xsl:param name=\"DisplayHCTitle\">True</xsl:param>\r\n<xsl:param name=\"DisplayTerm\">True</xsl:param>\r\n<xsl:param name=\"DisplayTitle\">True</xsl:param>\r\n<xsl:param name=\"DisplayUrl\">True</xsl:param>\r\n<xsl:param name=\"ResultsPerTypeLimit\">1</xsl:param>\r\n<xsl:param name=\"DisplayST\">True</xsl:param>\r\n<xsl:param name=\"DisplayBB\">True</xsl:param>\r\n<xsl:param name=\"DisplayHC\">True</xsl:param>\r\n<xsl:param name=\"ResponsibilityText\" />\r\n<xsl:param name=\"SkillsText\" />\r\n<xsl:param name=\"HighConfTitle\" />\r\n<xsl:param name=\"IsFirstPage\">True</xsl:param>\r\n<xsl:param name=\"BestBetTitle\"></xsl:param>\r\n<xsl:param name=\"RecommendationText\"></xsl:param>\r\n<xsl:param name=\"IsDesignMode\">True</xsl:param>\r\n\r\n<xsl:template match=\"All_Results/SpecialTermInformation\">\r\n <xsl:variable name=\"keyword\" select=\"Keyword\" />\r\n <xsl:if test=\"$DisplayST = 'True'\" >\r\n   <xsl:if test=\"($DisplayTerm = 'True'and string-length($keyword) &gt; 0) or ($DisplayDefinition = 'True' and string-length(Description) &gt; 0)\" >\r\n     <div class=\"srch-BB-Result\"> \r\n       <xsl:if test=\"$DisplayTerm = 'True'and string-length($keyword) &gt; 0\">  \r\n         <span class=\"srch-Title\">\r\n           <img src=\"/_layouts/images/star.png\" title=\"{{$RecommendationText}}\" />\r\n           <span class=\"srch-BBTitle\">\r\n               <strong>\r\n               <xsl:value-of select=\"$keyword\"/>\r\n               </strong>\r\n           </span>\r\n         </span>\r\n       </xsl:if>\r\n       <xsl:if test=\"$DisplayDefinition = 'True'\" >\r\n         <div class=\"srch-BB-Description2\">      \r\n         <xsl:value-of disable-output-escaping=\"yes\" select=\"Description\"/>\r\n         </div>\r\n       </xsl:if>   \r\n     </div>  \r\n   </xsl:if>   \r\n </xsl:if>\r\n</xsl:template>\r\n\r\n\r\n<xsl:template match=\"All_Results/BestBetResults/Result\"> \r\n <xsl:if test=\"$DisplayBB = 'True'\" >\r\n  <xsl:if test=\"position() &lt;= $BBLimit\" >\r\n  <xsl:variable name=\"url\" select=\"url\"/>\r\n  <xsl:variable name=\"id\" select=\"id\" />\r\n  <div class=\"srch-BB-Result\">\r\n  <xsl:if test=\"$DisplayTitle = 'True'\" >\r\n    <span class=\"srch-Title\"> \r\n     <img src=\"/_layouts/images/star.png\" title=\"{{$RecommendationText}}\" />\r\n     <span class=\"srch-BBTitle\">\r\n        <!-- links with the file scheme only work in ie if they are unescaped. For  \r\n             this reason here we will render the link using disable-output-escaping if the url \r\n             begins with file.-->\r\n        <xsl:choose>\r\n          <xsl:when test=\"substring($url,1,5) = 'file:' and $IsDesignMode = 'False'\">\r\n            <xsl:text     disable-output-escaping=\"yes\">&lt;a href=\"</xsl:text>\r\n            <xsl:value-of disable-output-escaping=\"yes\" select=\"srwrt:HtmlAttributeEncode($url)\" />\r\n            <xsl:text     disable-output-escaping=\"yes\">\" id=\"</xsl:text>\r\n            <xsl:value-of disable-output-escaping=\"yes\" select=\"srwrt:HtmlAttributeEncode(concat('BBR_',$id))\" />\r\n            <xsl:text     disable-output-escaping=\"yes\">\" title=\"</xsl:text>\r\n            <xsl:value-of disable-output-escaping=\"yes\" select=\"srwrt:HtmlAttributeEncode(title)\" />\r\n            <xsl:text     disable-output-escaping=\"yes\">\"&gt;</xsl:text>\r\n            <xsl:value-of disable-output-escaping=\"yes\" select=\"srwrt:HtmlEncode(title)\"/>\r\n            <xsl:text     disable-output-escaping=\"yes\">&lt;/a&gt;</xsl:text>\r\n          </xsl:when>\r\n          <xsl:otherwise>\r\n            <a id=\"{{concat('BBR_',$id)}}\">\r\n              <xsl:attribute name=\"href\">\r\n                <xsl:value-of  select=\"$url\"/>\r\n              </xsl:attribute>\r\n              <xsl:attribute name=\"title\">\r\n                <xsl:value-of select=\"title\"/>\r\n              </xsl:attribute>\r\n              <xsl:value-of select=\"title\"/> \r\n            </a> \r\n          </xsl:otherwise>\r\n        </xsl:choose>\r\n     </span>\r\n    </span>\r\n  </xsl:if>\r\n\r\n  <xsl:if test=\"$DisplayDescription = 'True' and description[. != '']\" >\r\n      <div class=\"srch-BB-Description2\">\r\n      <xsl:value-of select=\"description\"/> \r\n      </div>\r\n  </xsl:if>\r\n  <xsl:if test=\"$DisplayUrl = 'True'\" >\r\n     <div class=\"srch-BB-URL3\">\r\n     <span class=\"srch-BB-URL2\">\r\n      <xsl:value-of select=\"$url\"/> \r\n     </span>\r\n     </div>\r\n  </xsl:if>\r\n  </div>\r\n  </xsl:if>\r\n </xsl:if>   \r\n</xsl:template>\r\n\r\n<xsl:template match=\"All_Results/HighConfidenceResults/Result\"> \r\n <xsl:if test=\"$DisplayHC = 'True' and $IsFirstPage = 'True'\" >\r\n  <xsl:variable name=\"prefix\">IMNRC('</xsl:variable>\r\n  <xsl:variable name=\"suffix\">')</xsl:variable>\r\n  <xsl:variable name=\"url\" select=\"url\"/>\r\n  <xsl:variable name=\"id\" select=\"id\"/>\r\n  <xsl:variable name=\"pictureurl\" select=\"highconfidenceimageurl\"/>\r\n  <xsl:variable name=\"jobtitle\" select=\"highconfidencedisplayproperty1\"/>\r\n  <xsl:variable name=\"workphone\" select=\"highconfidencedisplayproperty2\"/>\r\n  <xsl:variable name=\"department\" select=\"highconfidencedisplayproperty3\"/>\r\n  <xsl:variable name=\"officenumber\" select=\"highconfidencedisplayproperty4\"/>\r\n  <xsl:variable name=\"preferredname\" select=\"highconfidencedisplayproperty5\"/>\r\n  <xsl:variable name=\"aboutme\" select=\"highconfidencedisplayproperty8\"/>\r\n  <xsl:variable name=\"responsibility\" select=\"highconfidencedisplayproperty9\"/>\r\n  <xsl:variable name=\"skills\" select=\"highconfidencedisplayproperty10\"/>\r\n  <xsl:variable name=\"workemail\" select=\"highconfidencedisplayproperty11\"/>\r\n  <xsl:variable name=\"imgid\" select=\"concat('HSR_IMG_',$id)\"/>\r\n\r\n  <div class=\"srch-HCMain \">\r\n  <span class=\"srch-HCSocDistTitle\">\r\n    <xsl:value-of select=\"$HighConfTitle\" />\r\n  </span> \r\n  <table class=\"psrch-HCresult\" CELLPADDING=\"0\" CELLSPACING=\"0\" BORDER=\"0\" width=\"100%\">\r\n    <tr>\r\n      <td class=\"psrch-imgcell\" width=\"0%\">\r\n        <xsl:if test = \"$DisplayHCImage = 'True'\">\r\n          <table class=\"psrch-profimg\" CELLPADDING=\"0\" CELLSPACING=\"0\" BORDER=\"0\" WIDTH=\"77px\" HEIGHT=\"77px\">\r\n            <tr>\r\n              <td align=\"middle\" valign=\"middle\">\r\n                <a href=\"{{$url}}\" id=\"{{concat('HSR_IMGL_',$id)}}\" title=\"{{$url}}\">\r\n                  <img id=\"{{$imgid}}\" alt=\"{{$preferredname}}\" border=\"0\" onload=\"resizeProfileImage('{{$imgid}}')\">\r\n                    <xsl:attribute name=\"src\">\r\n                    <xsl:choose>\r\n                      <xsl:when test = \"string-length($pictureurl) &gt; 0\"><xsl:value-of select=\"$pictureurl\" /></xsl:when>\r\n                      <xsl:otherwise>/_layouts/images/no_pic.gif</xsl:otherwise>\r\n\t\t\t\t    </xsl:choose>                    \r\n\t\t\t\t    </xsl:attribute>\r\n                  </img>\r\n                  <script>\r\n                    window.setTimeout(\"resizeProfileImage('<xsl:value-of select=\"$imgid\"/>')\", 1)\r\n                  </script>\r\n                </a>\r\n              </td>\r\n            </tr>\r\n          </table>\r\n        </xsl:if>\r\n      </td>\r\n      <td valign=\"top\" class=\"psrch-propcell\" width=\"100%\">\r\n        <span class=\"psrch-Title\">\r\n          <img border=\"0\" height=\"12\" width=\"12\" src=\"/_layouts/images/imnhdr.gif\" onload=\"{{concat($prefix, $workemail, $suffix)}}\" ShowOfflinePawn=\"1\" id=\"{{concat('HSRP_',$id)}}\" />\r\n          <a href=\"{{$url}}\" id=\"{{concat('HSR_',$id)}}\">\r\n            <xsl:value-of select=\"$preferredname\"/>\r\n          </a>\r\n        </span>\r\n        <br/>\r\n        <div class=\"psrch-Description\">\r\n          <xsl:call-template name=\"DisplayOfficeProfile\">\r\n            <xsl:with-param name=\"title\" select=\"$jobtitle\" />\r\n            <xsl:with-param name=\"dep\" select=\"$department\" />\r\n            <xsl:with-param name=\"phone\" select=\"$workphone\" />\r\n            <xsl:with-param name=\"office\" select=\"$officenumber\" />\r\n          </xsl:call-template>\r\n        </div>\r\n        <div class=\"psrch-Description\">\r\n          <xsl:choose>\r\n            <xsl:when test=\"$aboutme[. != '']\">\r\n              <xsl:value-of disable-output-escaping=\"yes\" select=\"$aboutme\"/>\r\n              <br/>\r\n            </xsl:when>\r\n          </xsl:choose>\r\n          <xsl:choose>\r\n            <xsl:when test=\"$responsibility[. != ''] or $skills[. != '']\">\r\n              <xsl:choose>\r\n                <xsl:when test=\"$responsibility[. != '']\">\r\n                  <span class=\"psrch-PropLabel\">\r\n                    <xsl:value-of disable-output-escaping=\"yes\" select=\"$ResponsibilityText\"/>\r\n                  </span>\r\n                  <span class=\"psrch-PropValue\">\r\n                    <xsl:value-of select=\"translate($responsibility,';',',')\"/>\r\n                    <xsl:text> </xsl:text>\r\n                  </span>\r\n                </xsl:when>\r\n              </xsl:choose>\r\n              <xsl:choose>\r\n                <xsl:when test=\"$skills[. != '']\">\r\n                  <xsl:if test=\"$responsibility[. != ''] and $skills[. != '']\">\r\n                    <br/>\r\n                  </xsl:if>\r\n                  <span class=\"psrch-PropLabel\">\r\n                    <xsl:value-of disable-output-escaping=\"yes\" select=\"$SkillsText\"/>\r\n                  </span>\r\n                  <span class=\"psrch-PropValue\">\r\n                    <xsl:value-of select=\"translate($skills,';',',')\"/>\r\n                  </span>\r\n                </xsl:when>\r\n              </xsl:choose>\r\n              <br/>\r\n            </xsl:when>\r\n            <xsl:otherwise><span /></xsl:otherwise>\r\n          </xsl:choose>\r\n        </div>\r\n      </td>\r\n    </tr>\r\n  </table>          \r\n  </div>\r\n </xsl:if>   \r\n</xsl:template>\r\n\r\n<!-- XSL transformation starts here -->\r\n<xsl:template match=\"/\">\r\n    <xsl:call-template name=\"dvt_1.body\"/>     \r\n</xsl:template> \r\n\r\n<xsl:template name=\"DisplayOfficeProfile\">\r\n  <xsl:param name=\"title\" />\r\n  <xsl:param name=\"dep\" />\r\n  <xsl:param name=\"phone\" />\r\n  <xsl:param name=\"office\" />\r\n\r\n  <span class=\"psrch-Metadata\">\r\n  <xsl:if test='string-length($title) &gt; 0'>   \r\n   <xsl:value-of select=\"$title\" />  \r\n   -\r\n  </xsl:if>\r\n  <xsl:if test='string-length($dep) &gt; 0'>   \r\n   <xsl:value-of select=\"$dep\" />  \r\n   -\r\n  </xsl:if>\r\n  <xsl:if test='string-length($phone) &gt; 0'>   \r\n   <xsl:value-of select=\"$phone\" />  \r\n   -\r\n  </xsl:if>\r\n  <xsl:if test='string-length($office) &gt; 0'>   \r\n   <xsl:value-of select=\"$office\" />  \r\n  </xsl:if>\r\n  </span>\r\n  <br/>\r\n</xsl:template>\r\n\r\n\r\n<xsl:template name=\"dvt_1.body\">\r\n\r\n  <xsl:apply-templates />\r\n</xsl:template>\r\n\r\n\r\n<!-- End of Stylesheet -->\r\n</xsl:stylesheet>");
		if (string.IsNullOrEmpty(((DataFormWebPart)this).SampleData))
		{
			((DataFormWebPart)this).SampleData = $"\r\n<All_Results>\r\n    <SpecialTermInformation>\r\n        <Keyword /> \r\n        <Description /> \r\n  </SpecialTermInformation>\r\n  <BestBetResults /> \r\n<HighConfidenceResults>\r\n<Result>\r\n  <id>1</id> \r\n  <title>{WebPartPlatform.Current.GetLocResourceString(LocStringId.HighConfidenceResult_SampleData_Title)}</title> \r\n  <url>http://example/page.aspx</url> \r\n  <description>{WebPartPlatform.Current.GetLocResourceString(LocStringId.HighConfidenceResult_SampleData_Description)}</description> \r\n  <highconfidenceimageurl>/_layouts/images/no_pic.gif</highconfidenceimageurl> \r\n  <highconfidencedisplayproperty1>{WebPartPlatform.Current.GetLocResourceString(LocStringId.HighConfidenceResult_SampleData_DisplayProperty1)}</highconfidencedisplayproperty1> \r\n  <highconfidencedisplayproperty2>{WebPartPlatform.Current.GetLocResourceString(LocStringId.HighConfidenceResult_SampleData_DisplayProperty2)}</highconfidencedisplayproperty2> \r\n  <highconfidencedisplayproperty3>{WebPartPlatform.Current.GetLocResourceString(LocStringId.HighConfidenceResult_SampleData_DisplayProperty3)}</highconfidencedisplayproperty3> \r\n  <highconfidencedisplayproperty4>{WebPartPlatform.Current.GetLocResourceString(LocStringId.HighConfidenceResult_SampleData_DisplayProperty4)}</highconfidencedisplayproperty4> \r\n  <highconfidencedisplayproperty5>{WebPartPlatform.Current.GetLocResourceString(LocStringId.HighConfidenceResult_SampleData_DisplayProperty5)}</highconfidencedisplayproperty5> \r\n  <highconfidencedisplayproperty6>{WebPartPlatform.Current.GetLocResourceString(LocStringId.HighConfidenceResult_SampleData_DisplayProperty6)}</highconfidencedisplayproperty6> \r\n  <highconfidencedisplayproperty7>{WebPartPlatform.Current.GetLocResourceString(LocStringId.HighConfidenceResult_SampleData_DisplayProperty7)}</highconfidencedisplayproperty7> \r\n  <highconfidencedisplayproperty8>{WebPartPlatform.Current.GetLocResourceString(LocStringId.HighConfidenceResult_SampleData_DisplayProperty8)}</highconfidencedisplayproperty8> \r\n  <highconfidencedisplayproperty9>{WebPartPlatform.Current.GetLocResourceString(LocStringId.HighConfidenceResult_SampleData_DisplayProperty9)}</highconfidencedisplayproperty9> \r\n  <highconfidencedisplayproperty10>{WebPartPlatform.Current.GetLocResourceString(LocStringId.HighConfidenceResult_SampleData_DisplayProperty10)}</highconfidencedisplayproperty10> \r\n  <highconfidencedisplayproperty11>{WebPartPlatform.Current.GetLocResourceString(LocStringId.HighConfidenceResult_SampleData_DisplayProperty11)}</highconfidencedisplayproperty11> \r\n  <highconfidencedisplayproperty12>{WebPartPlatform.Current.GetLocResourceString(LocStringId.HighConfidenceResult_SampleData_DisplayProperty12)}</highconfidencedisplayproperty12> \r\n  <highconfidencedisplayproperty13>{WebPartPlatform.Current.GetLocResourceString(LocStringId.HighConfidenceResult_SampleData_DisplayProperty13)}</highconfidencedisplayproperty13> \r\n  <highconfidencedisplayproperty14>{WebPartPlatform.Current.GetLocResourceString(LocStringId.HighConfidenceResult_SampleData_DisplayProperty14)}</highconfidencedisplayproperty14> \r\n  <highconfidencedisplayproperty15>{WebPartPlatform.Current.GetLocResourceString(LocStringId.HighConfidenceResult_SampleData_DisplayProperty15)}</highconfidencedisplayproperty15> \r\n  <highconfidencetype>High Confidence Result type identifier</highconfidencetype> \r\n  </Result>\r\n  </HighConfidenceResults>\r\n  </All_Results>\r\n";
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
			try
			{
				KeywordQueryReader instance = KeywordQueryReader.GetInstance(((Control)(object)this).Page, QueryID);
				bool flag = instance != null && !string.IsNullOrEmpty(instance.RefinementFilters);
				m_qdra = SharedQueryManager.GetInstance(((Control)(object)this).Page, QueryID).QueryManager;
				m_qdra.NeedHighConfidenceResults |= NeedHighConfidenceResults && !flag;
				m_qdra.NeedSpecialTerms |= NeedSpecialTerms && !flag;
				m_bForceOnInit = false;
				base.OnInit(e);
				if (m_qdra != null)
				{
					m_qdra.TraceLog.Report((WebPart)(object)this, "HighConfidence::OnInit", DateTime.Now - now);
				}
				if (SharedPropertiesVersion < 4)
				{
					TryUpgradeXsl();
				}
			}
			catch (SrhdcException ex)
			{
				m_error.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, base.ShowMessages));
				m_bIsSrhdcError = true;
				if (ex.InnerException != null)
				{
					m_error.AddMessage(ErrorLevel.Info, ex.ToString());
				}
			}
			catch (Exception ex2)
			{
				m_error.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, base.ShowMessages));
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void TryUpgradeXsl()
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		SharedPropertiesVersion = 4;
		ULS.SendTraceTag(1701327978u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "HighConfidenceWebpart: oninit for xsl upgrade");
		SPContext current = SPContext.Current;
		if (current == null)
		{
			throw new ArgumentNullException("SPContext.Current");
		}
		int uIVersion = current.Web.UIVersion;
		if ((IsBestBetsOnly && !VisualUpgrade.IsCustomizedBestBetsWebPartXSL(((DataFormWebPart)this).Xsl)) || (!IsBestBetsOnly && !VisualUpgrade.IsCustomizedHighConfidenceWebPartXSL(((DataFormWebPart)this).Xsl)))
		{
			if (uIVersion == 4)
			{
				AssignOOBXsl();
			}
			ULS.SendTraceTag(1701327979u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "HighConfidenceWebPart: core results web part. The xsl is the same as O12 OOB");
		}
		else
		{
			ULS.SendTraceTag(1701327980u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "HighConfidenceWebPart: XSL is different from previous version's OOB value. Do not force upgrade to new visual.");
		}
		WebPartManager webPartManager = ((WebPart)(object)this).WebPartManager;
		SPWebPartManager val = (SPWebPartManager)(object)((webPartManager is SPWebPartManager) ? webPartManager : null);
		if (val != null && (int)val.GetPermissions((WebPart)(object)this) == 0)
		{
			((WebPart)(object)this).SetPersonalizationDirty();
		}
	}

	protected override void CreateDataSource()
	{
		((DataFormWebPart)this).DataSource = new HighConfidenceResultsDataSource(this);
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
			base.ShouldLogQuery = false;
			if (!m_bIsSrhdcError)
			{
				CssRegistration.Register("Themable/search.css");
				if (!((Control)(object)this).Page.ClientScript.IsClientScriptBlockRegistered("resizeprofileimg_peoplesearch"))
				{
					((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "resizeprofileimg_peoplesearch", "\r\n<script>\r\nfunction resizeProfileImageCore(objid, maxWidth, maxHeight) {\r\n    var obj = document.getElementById(objid);\r\n    var oldResize=obj.onresize;\r\n    obj.onresize=null;\r\n    if ((obj != null) && (obj.height > 0) && (obj.width > 0)) {\r\n        try {\r\n            var ratiomax = maxHeight/maxWidth;\r\n            var ratioobj = obj.height/obj.width;\r\n\r\n            if (ratiomax > ratioobj) { // too wide\r\n                obj.width = maxWidth;\r\n            }\r\n            else { // too tall\r\n                obj.height = maxHeight;\r\n            }\r\n        }\r\n        catch (e) {\r\n        }\r\n    }\r\n    obj.onresize=oldResize;\r\n}\r\nfunction resizeProfileImage(objid) {\r\n    resizeProfileImageCore(objid, 75, 75);\r\n}\r\n</script>\r\n");
				}
				base.OnPreRender(e);
				if (m_qdra != null)
				{
					m_qdra.TraceLog.Report((WebPart)(object)this, "HighConfidence::OnPreRender", DateTime.Now - now);
				}
			}
		}
		catch (SrhdcException ex)
		{
			m_error.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, base.ShowMessages));
			m_bIsSrhdcError = true;
			if (ex.InnerException != null)
			{
				m_error.AddMessage(ErrorLevel.Info, ex.ToString());
			}
		}
		catch (Exception ex2)
		{
			m_error.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, base.ShowMessages));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void RenderWebPart(HtmlTextWriter writer)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " RenderWebPart";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (SPContext.Current != null && SPContext.Current.IsDesignTime)
			{
				writer.Write(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchStats_StaticString_Text));
				return;
			}
			DateTime now = DateTime.Now;
			if (m_bIsSrhdcError && !base.ShowMessages)
			{
				return;
			}
			if (m_error.IsFatal)
			{
				writer.Write(m_error.ToHtmlString());
				return;
			}
			if (m_bForceOnInit)
			{
				writer.Write("<span class=ms-descriptiontext>" + WebPartPlatform.Current.HtmlEncode(StringResourceManager.GetString(LocStringId.SearchResults_RefreshPageToSeeChanges_Text)) + "</span>");
				return;
			}
			writer.Write(m_error.ToHtmlString());
			writer.Write("<div id=\"HCR\" class=\"srch-WPBody\" >");
			base.RenderWebPart(writer);
			writer.Write("</div>");
			if (m_qdra != null)
			{
				m_qdra.TraceLog.Report((WebPart)(object)this, "HighConfidence::Render", DateTime.Now - now);
			}
		}
		catch (SrhdcException ex)
		{
			m_error.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, base.ShowMessages));
			m_bIsSrhdcError = true;
			if (ex.InnerException != null)
			{
				m_error.AddMessage(ErrorLevel.Info, ex.ToString());
			}
		}
		catch (Exception ex2)
		{
			m_error.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, base.ShowMessages));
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
				m_error.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, base.ShowMessages));
			}
			if (m_qdra != null)
			{
				m_qdra.TraceLog.Report((WebPart)(object)this, "HighConfidence::CreateChildControls", DateTime.Now - now);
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

	protected override void SetVisualization()
	{
		if (string.IsNullOrEmpty(((DataFormWebPart)this).Xsl))
		{
			AssignOOBXsl();
		}
	}

	protected override XPathNavigator GetXPathNavigator(string viewPath)
	{
		XPathNavigator xPathNavigator = null;
		try
		{
			EnsureWebpartReady();
			HighConfidenceResultsDataSource highConfidenceResultsDataSource = ((DataFormWebPart)this).DataSource as HighConfidenceResultsDataSource;
			xPathNavigator = (highConfidenceResultsDataSource.GetView() as HighConfidenceResultsDataSourceView).GetXPathNavigator(null);
			if (xPathNavigator != null)
			{
				RecordDataXmlAsInfo(xPathNavigator);
			}
		}
		catch (SrhdcException ex)
		{
			m_error.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, base.ShowMessages));
			m_bIsSrhdcError = true;
			if (ex.InnerException != null)
			{
				m_error.AddMessage(ErrorLevel.Info, ex.ToString());
			}
			return null;
		}
		catch (Exception ex2)
		{
			m_error.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, base.ShowMessages));
			return null;
		}
		return xPathNavigator;
	}

	protected override void ModifyXsltArgumentList(ArgumentClassWrapper argList)
	{
		try
		{
			argList.SetParameter("BBLimit", string.Empty, (object)_bbLimit);
			argList.SetParameter("DisplayDefinition", string.Empty, (object)_displayDefinition);
			argList.SetParameter("DisplayDescription", string.Empty, (object)_displayDescription);
			argList.SetParameter("DisplayHCDescription", string.Empty, (object)_displayHCDescription);
			argList.SetParameter("DisplayHCImage", string.Empty, (object)_displayHCImage);
			argList.SetParameter("DisplayHCProps", string.Empty, (object)_displayHCProps);
			argList.SetParameter("DisplayHCTitle", string.Empty, (object)_displayHCTitle);
			argList.SetParameter("DisplayTerm", string.Empty, (object)_displayTerm);
			argList.SetParameter("DisplayTitle", string.Empty, (object)_displayBestBetTitle);
			argList.SetParameter("DisplayUrl", string.Empty, (object)_displayUrl);
			argList.SetParameter("ResultsPerTypeLimit", string.Empty, (object)_resultsPerTypeLimit);
			argList.SetParameter("DisplayST", string.Empty, (object)(_displayTerm | _displayDefinition));
			argList.SetParameter("DisplayBB", string.Empty, (object)(_displayBestBetTitle | _displayUrl | _displayDescription));
			argList.SetParameter("DisplayHC", string.Empty, (object)(_displayHCDescription | _displayHCImage | _displayHCProps | _displayHCTitle));
			argList.SetParameter("ResponsibilityText", string.Empty, (object)WebPartPlatform.Current.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_PCRResponsibilities)));
			argList.SetParameter("SkillsText", string.Empty, (object)WebPartPlatform.Current.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_PCRSkills)));
			argList.SetParameter("HighConfTitle", string.Empty, (object)WebPartPlatform.Current.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchHighConfidenceResult_Title)));
			argList.SetParameter("IsDesignMode", string.Empty, (object)(((Control)(object)this).DesignMode ? "True" : "False"));
			argList.SetParameter("RecommendationText", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_RecommendedResult));
			bool flag = false;
			bool flag2 = false;
			if (!(((DataFormWebPart)this).DataSource is HighConfidenceResultsDataSource highConfidenceResultsDataSource))
			{
				throw new ArgumentOutOfRangeException();
			}
			if (!(highConfidenceResultsDataSource.GetView() is HighConfidenceResultsDataSourceView highConfidenceResultsDataSourceView))
			{
				throw new ArgumentOutOfRangeException();
			}
			if (highConfidenceResultsDataSourceView.ResultsXml != null)
			{
				XmlNode xmlNode = highConfidenceResultsDataSourceView.ResultsXml.SelectSingleNode("/All_Results/SpecialTermInformation");
				if (xmlNode != null && xmlNode.HasChildNodes)
				{
					flag = true;
				}
				xmlNode = highConfidenceResultsDataSourceView.ResultsXml.SelectSingleNode("/All_Results/BestBetResults");
				if (xmlNode != null && xmlNode.HasChildNodes)
				{
					flag2 = true;
				}
			}
			if (((DisplayTerm || DisplayDefinition) && flag) || ((DisplayBestBetTitle || DisplayDescription || DisplayUrl) && flag2))
			{
				argList.SetParameter("BestBetTitle", string.Empty, (object)WebPartPlatform.Current.HtmlEncode(WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchBestBetResult_Title)));
			}
			KeywordQueryReader instance = KeywordQueryReader.GetInstance(((Control)(object)this).Page, QueryID);
			bool flag3 = instance.StartAt <= 1;
			argList.SetParameter("IsFirstPage", string.Empty, (object)flag3);
			SearchResultsBaseRuntime searchResultsBaseRuntime = new SearchResultsBaseRuntime();
			argList.AddExtensionObject("http://schemas.microsoft.com/WebParts/v3/searchresults/runtime", (object)searchResultsBaseRuntime);
		}
		catch (SrhdcException ex)
		{
			_QueryError.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex, base.ShowMessages));
			m_bIsSrhdcError = true;
			if (ex.InnerException != null)
			{
				_QueryError.AddMessage(ErrorLevel.Info, ex.ToString());
			}
		}
		catch (Exception ex2)
		{
			m_error.AddMessage(ErrorLevel.Fatal, QueryUIError.GetErrorMessageOrRedirectToErrorPage(ex2, base.ShowMessages));
		}
	}
}
