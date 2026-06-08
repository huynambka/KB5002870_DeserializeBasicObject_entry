using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ComVisible(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:PeopleCoreResultsWebPart")]
public sealed class PeopleCoreResultsWebPart : CoreResultsWebPart
{
	private const string FilterNodeName = "filter";

	private PeopleResultsView _peopleView;

	private bool _showPeopleSortDropdown = true;

	private PeopleSortBy _sortBy;

	private bool _sortByFetched;

	[Obsolete]
	[Personalizable(PersonalizationScope.Shared)]
	[Resources("SearchResults_CRResultsView", "SearchResults_CR", "SearchResults_CRResultsView_ToolTip")]
	[WebBrowsable(false)]
	public new ResultsView View
	{
		get
		{
			return ResultsView.Relevance;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public PeopleResultsView DefaultPeopleView
	{
		get
		{
			return _peopleView;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_peopleView = value;
			bForceOnInit = true;
		}
	}

	[Personalizable(PersonalizationScope.Shared)]
	[WebBrowsable(false)]
	public bool ShowPeopleSortDropdown
	{
		get
		{
			return _showPeopleSortDropdown;
		}
		set
		{
			WebPartPlatform.Current.DemandPermission();
			_showPeopleSortDropdown = value;
			bForceOnInit = true;
		}
	}

	private PeopleSortBy SortBy
	{
		get
		{
			if (!_sortByFetched)
			{
				_sortByFetched = true;
				if (!((Control)(object)this).DesignMode)
				{
					_sortBy = SearchCommon.GetCurrentPeopleSortBy(((Control)(object)this).Page, base.QueryNumber);
				}
			}
			return _sortBy;
		}
	}

	protected override string DefaultSearchLocation => "LocalPeopleSearchIndex";

	internal override string V3_S2_CRWP_XSL => "<xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" >\r\n<xsl:param name=\"ResultsBy\" />\r\n<xsl:param name=\"ViewByUrl\" />\r\n<xsl:param name=\"ViewByValue\" />\r\n<xsl:param name=\"IsNoKeyword\" />\r\n<xsl:param name=\"IsFixedQuery\" />\r\n<xsl:param name=\"MoreResultsText\" />\r\n<xsl:param name=\"MoreResultsLink\" />\r\n<xsl:param name=\"CollapsingStatusLink\" />\r\n<xsl:param name=\"CollapseDuplicatesText\" />\r\n<xsl:param name=\"MeHeaderValue\" />\r\n<xsl:param name=\"CollHeaderValue\" />\r\n<xsl:param name=\"CollOfCollHeaderValue\" />\r\n<xsl:param name=\"EveryoneHeaderValue\" />\r\n<xsl:param name=\"AddToMyColleaguesText\" />\r\n<xsl:param name=\"SrchRSSText\" />\r\n<xsl:param name=\"SrchRSSLink\" />\r\n<xsl:param name=\"ShowMessage\" />\r\n<xsl:param name=\"ShowActionLinks\" />\r\n\r\n<!-- When there is keywory to issue the search -->\r\n<xsl:template name=\"dvt_1.noKeyword\">\r\n  <span class=\"ms-sbplain\">\r\n  <xsl:choose>\r\n  <xsl:when test=\"$IsFixedQuery\">\r\n      Please set the 'Fixed Query' property for the webpart.\r\n  </xsl:when>\r\n   <xsl:otherwise>\r\n      Enter one or more words to search for in the search box.\r\n   </xsl:otherwise>\r\n  </xsl:choose>\r\n  </span>       \r\n</xsl:template>\r\n\r\n\r\n<!-- When empty result set is returned from search -->\r\n <xsl:template name=\"dvt_1.empty\">\r\n<xsl:if test=\"$ShowActionLinks\">\r\n <div class=\"srch-sort\">\r\n  <xsl:if test=\"string-length($SrchRSSLink) &gt; 0\">     \r\n   <a type=\"application/rss+xml\" href =\"{$SrchRSSLink}\" title=\"{$SrchRSSText}\" id=\"SRCHRSSL\"><img border=\"0\" src=\"/_layouts/images/rss.gif\" alt=\"\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$SrchRSSText\"/></a>\r\n  </xsl:if>\r\n </div>\r\n</xsl:if>\r\n <br/> <br/>\r\n\r\n  <span class=\"ms-sbplain\" id=\"CSR_NO_RESULTS\">\r\n   No results matching your search were found.\r\n\r\n    <ol>\r\n    <li>Check your spelling. Are the words in your query spelled correctly?</li>\r\n    <li>Try using synonyms. Maybe what you're looking for uses slightly different words.</li>\r\n    <li>Make your search more general. Try more general terms in place of specific ones.</li>\r\n    <li>Try your search in a different scope. Different scopes can have different results.</li>\r\n    </ol>\r\n  </span>\r\n</xsl:template>\r\n\r\n\r\n<!-- Main body template. Sets the Results view (Relevance or date) options -->\r\n<xsl:template name=\"dvt_1.body\">\r\n  <xsl:if test=\"$ShowActionLinks\">\r\n  <div class=\"srch-sort\"> <xsl:value-of select=\"$ResultsBy\" /> \r\n   <xsl:if test=\"$ViewByUrl\">  \r\n     |     \r\n    <a href =\"{$ViewByUrl}\" id=\"CSR_RV\" title=\"{$ViewByValue}\">\r\n     <xsl:value-of select=\"$ViewByValue\" />\r\n    </a>  \r\n   </xsl:if>\r\n   <xsl:if test=\"string-length($SrchRSSLink) &gt; 0\">     \r\n     | \r\n     <a type=\"application/rss+xml\" href =\"{$SrchRSSLink}\" title=\"{$SrchRSSText}\" id=\"SRCHRSSL\"><img border=\"0\" src=\"/_layouts/images/rss.gif\" alt=\"\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$SrchRSSText\"/></a>\r\n   </xsl:if>\r\n   </div>\r\n   <div style=\"margin-top: 15px;\"></div>\r\n   <br /> <br />\r\n  </xsl:if>\r\n  \r\n  <xsl:apply-templates />\r\n  \r\n  <xsl:call-template name=\"DisplayMoreResultsAnchor\" />\r\n</xsl:template>\r\n\r\n\r\n<!-- This template is called for each result -->\r\n<xsl:template match=\"All_Results/Result\">\r\n  <xsl:variable name=\"id\" select=\"id\"/>\r\n  <xsl:variable name=\"url\" select=\"url\"/>\r\n  <xsl:variable name=\"email\" select=\"workemail\"/>\r\n  <xsl:variable name=\"sip\" select=\"sipaddress\"/>\r\n  <xsl:variable name=\"prefix\">IMNRC('</xsl:variable>\r\n  <xsl:variable name=\"suffix\">')</xsl:variable>\r\n  <table class=\"psrch-result\" CELLPADDING=\"0\" CELLSPACING=\"0\" BORDER=\"0\" width=\"100%\">\r\n    <tr>\r\n      <td class=\"psrch-imgcell\" width=\"0%\">\r\n        <table class=\"psrch-profimg\" CELLPADDING=\"0\" CELLSPACING=\"0\" BORDER=\"0\" WIDTH=\"77px\" HEIGHT=\"77px\">\r\n          <tr>\r\n            <td align=\"middle\" valign=\"middle\">\r\n              <a href=\"{$url}\" id=\"{concat('CSR_IMGL_',$id)}\" title=\"{$url}\">\r\n                <xsl:variable name=\"imgid\" select=\"concat('CSR_IMG_',$id)\"/>\r\n                <xsl:choose>\r\n                  <xsl:when test=\"pictureurl[. != '']\">\r\n                    <img id=\"{$imgid}\" src=\"{pictureurl}\" alt=\"{preferredname}\" border=\"0\" onload=\"resizeProfileImage('{$imgid}')\"/>\r\n                  </xsl:when>\r\n                  <xsl:otherwise>\r\n                    <img id=\"{$imgid}\" src=\"/_layouts/images/no_pic.gif\" alt=\"{preferredname}\" border=\"0\" onload=\"resizeProfileImage('{$imgid}')\"/>\r\n                  </xsl:otherwise>\r\n                </xsl:choose>\r\n                <script>\r\n                  window.setTimeout(\"resizeProfileImage('<xsl:value-of select=\"$imgid\"/>')\", 1)\r\n                </script>\r\n              </a>\r\n            </td>\r\n          </tr>\r\n        </table>\r\n      </td>\r\n      <td valign=\"top\" class=\"psrch-propcell\" width=\"100%\">\r\n        <span class=\"psrch-Title\">\r\n          <xsl:choose>\r\n           <xsl:when test=\"sipaddress[. != '']\">\r\n             <img border=\"0\" height=\"12\" width=\"12\" src=\"/_layouts/images/imnhdr.gif\" onload=\"{concat($prefix, $sip, $suffix)}\" ShowOfflinePawn=\"1\" id=\"{concat('CSRP_',$id,',type=sip')}\" />\r\n           </xsl:when>\r\n          <xsl:otherwise>\r\n            <img border=\"0\" height=\"12\" width=\"12\" src=\"/_layouts/images/imnhdr.gif\" onload=\"{concat($prefix, $email, $suffix)}\" ShowOfflinePawn=\"1\" id=\"{concat('CSRP_',$id,',type=smtp')}\" />\r\n         </xsl:otherwise>\r\n        </xsl:choose>\r\n          <a href=\"{$url}\" id=\"{concat('CSR_',$id)}\">\r\n            <xsl:value-of select=\"preferredname\"/>\r\n          </a>\r\n        </span>\r\n        <br/>\r\n        <div class=\"psrch-Description\">\r\n          <xsl:call-template name=\"DisplayOfficeProfile\">\r\n            <xsl:with-param name=\"title\" select=\"jobtitle\" />\r\n            <xsl:with-param name=\"dep\" select=\"department\" />\r\n            <xsl:with-param name=\"phone\" select=\"workphone\" />\r\n            <xsl:with-param name=\"office\" select=\"officenumber\" />\r\n          </xsl:call-template>\r\n        </div>\r\n\r\n        <div class=\"psrch-Description\">\r\n          <xsl:choose>\r\n            <xsl:when test=\"hithighlightedsummary[. != '']\">\r\n              <xsl:apply-templates select=\"hithighlightedsummary\" />\r\n              <br/>\r\n            </xsl:when>\r\n            <xsl:when test=\"aboutme[. != '']\">\r\n              <xsl:value-of disable-output-escaping=\"yes\" select=\"aboutme\"/>\r\n              <br/>\r\n            </xsl:when>\r\n          </xsl:choose>\r\n           <xsl:choose>\r\n            <xsl:when test=\"responsibility[. != ''] or skills[. != '']\">\r\n              <xsl:choose>\r\n                <xsl:when test=\"responsibility[. != '']\">\r\n                  <span class=\"psrch-PropLabel\">\r\n                    <xsl:text>Responsibilities: </xsl:text>\r\n                  </span>\r\n                  <span class=\"psrch-PropValue\">\r\n                    <xsl:value-of select=\"translate(responsibility,';',',')\"/>\r\n                    <xsl:text> </xsl:text>\r\n                  </span>\r\n                </xsl:when>\r\n              </xsl:choose>\r\n              <xsl:choose>\r\n                <xsl:when test=\"skills[. != '']\">\r\n                  <xsl:if test=\"responsibility[. != ''] and skills[. != '']\">\r\n                    <br/>\r\n                  </xsl:if>\r\n                  <span class=\"psrch-PropLabel\">\r\n                    <xsl:text>Skills: </xsl:text>\r\n                  </span>\r\n                  <span class=\"psrch-PropValue\">\r\n                    <xsl:value-of select=\"translate(skills,';',',')\"/>\r\n                  </span>\r\n                </xsl:when>\r\n              </xsl:choose>\r\n              <br/>\r\n            </xsl:when>\r\n            <xsl:otherwise><span /></xsl:otherwise>\r\n          </xsl:choose>\r\n        </div>\r\n        <div class=\"psrch-Description\">\r\n          <span class=\"psrch-Action\">\r\n            <xsl:call-template name=\"DisplaySize\">\r\n              <xsl:with-param name=\"size\" select=\"size\" />\r\n            </xsl:call-template>\r\n            <xsl:call-template name=\"DisplayCollapsingStatusLink\">\r\n              <xsl:with-param name=\"status\" select=\"collapsingstatus\"/>\r\n              <xsl:with-param name=\"url\" select=\"$url\"/>\r\n            </xsl:call-template>\r\n            <xsl:choose>\r\n              <xsl:when test=\"addtomycolleaguesurl[. != '']\">\r\n                <xsl:call-template name=\"DisplayAddToMyColleaguesLink\">\r\n                  <xsl:with-param name=\"url\" select=\"addtomycolleaguesurl\"/>\r\n                </xsl:call-template>\r\n              </xsl:when>\r\n            </xsl:choose>\r\n          </span>\r\n          <br/>\r\n        </div >\r\n      </td>\r\n    </tr>\r\n  </table>          \r\n</xsl:template>\r\n\r\n<xsl:template name=\"HitHighlighting\"> \r\n <xsl:param name=\"hh\" /> \r\n <xsl:apply-templates select=\"$hh\"/> \r\n</xsl:template>\r\n\r\n<xsl:template match=\"ddd\"> \r\n  &#8230;  \r\n</xsl:template> \r\n<xsl:template match=\"c0\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c1\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c2\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c3\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c4\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c5\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c6\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c7\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c8\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c9\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"All_Results/DummyResult/Me\">\r\n    <span class=\"srch-SocDistTitle\">\r\n\t<xsl:value-of select=\"$MeHeaderValue\" />\r\n    </span>\r\n   \r\n</xsl:template> \r\n\r\n<xsl:template match=\"All_Results/DummyResult/Colleague\">\r\n    <span class=\"srch-SocDistTitle\">\r\n\t<xsl:value-of select=\"$CollHeaderValue\" />\r\n    </span>\r\n   \r\n</xsl:template> \r\n<xsl:template match=\"All_Results/DummyResult/ColleagueOfColleague\">\r\n    <span class=\"srch-SocDistTitle\">\r\n\t<xsl:value-of select=\"$CollOfCollHeaderValue\" />\r\n    </span> \r\n</xsl:template>\r\n<xsl:template match=\"All_Results/DummyResult/Everyone\">\r\n    <span class=\"srch-SocDistTitle\">\r\n\t<xsl:value-of select=\"$EveryoneHeaderValue\" />\r\n    </span> \r\n</xsl:template>\r\n\r\n<!-- The size attribute for each result is prepared here -->\r\n<xsl:template name=\"DisplaySize\">\r\n  <xsl:param name=\"size\" /> \r\n  <xsl:if test='string-length($size) &gt; 0'>       \r\n   <xsl:if test=\"number($size) &gt; 0\">\r\n   - <b>\r\n    <xsl:choose>\r\n     <xsl:when test=\"round($size div 1024) &lt; 1\"><xsl:value-of select=\"$size\" /> Bytes</xsl:when>\r\n     <xsl:when test=\"round($size div (1024 *1024)) &lt; 1\"><xsl:value-of select=\"round($size div 1024)\" />KB</xsl:when>\r\n     <xsl:otherwise><xsl:value-of select=\"round($size div (1024 * 1024))\"/>MB</xsl:otherwise>\r\n    </xsl:choose>\r\n    </b>\r\n   </xsl:if>\r\n  </xsl:if>\r\n</xsl:template>\r\n\r\n<!-- The \"view more results\" for fixed query -->\r\n<xsl:template name=\"DisplayMoreResultsAnchor\">\r\n  <xsl:if test=\"$MoreResultsLink\">\r\n   <a href=\"{$MoreResultsLink}\">\r\n    <xsl:value-of select=\"$MoreResultsText\"/> \r\n    </a>\r\n   </xsl:if>\r\n</xsl:template>\r\n\r\n<xsl:template name=\"DisplayAddToMyColleaguesLink\">\r\n    <xsl:param name=\"url\"/>\r\n       <a href=\"{$url}\">\r\n          <xsl:value-of select=\"$AddToMyColleaguesText\"/>\r\n       </a><br/>\r\n</xsl:template>\r\n\r\n<!-- document collapsing link setup -->\r\n<xsl:template name=\"DisplayCollapsingStatusLink\">\r\n    <xsl:param name=\"status\"/>\r\n    <xsl:param name=\"url\"/>\r\n    <xsl:if test=\"$CollapsingStatusLink\">\r\n      <xsl:choose>\r\n          <xsl:when test=\"$status=1\">\r\n              <br/>\r\n              <xsl:variable name=\"CollapsingStatusHref\" select=\"concat(substring-before($CollapsingStatusLink, '$$COLLAPSE_PARAM$$'), 'duplicates:&quot;', $url, '&quot;', substring-after($CollapsingStatusLink, '$$COLLAPSE_PARAM$$'))\"/>\r\n              [<a href=\"{$CollapsingStatusHref}\" title=\"{$CollapseDuplicatesText}\">\r\n              <xsl:value-of select=\"$CollapseDuplicatesText\"/>\r\n              </a>]\r\n          </xsl:when>\r\n      </xsl:choose>\r\n    </xsl:if>\r\n</xsl:template>\r\n\r\n<!-- XSL transformation starts here -->\r\n<xsl:template match=\"/\">\r\n  <xsl:choose>\r\n   <xsl:when test=\"$IsNoKeyword = 'True'\" >\r\n    <xsl:call-template name=\"dvt_1.noKeyword\" />\r\n   </xsl:when>\r\n   <xsl:when test=\"$ShowMessage = 'True'\">\r\n     <xsl:call-template name=\"dvt_1.empty\" />\r\n   </xsl:when>\r\n   <xsl:otherwise>\r\n    <xsl:call-template name=\"dvt_1.body\"/>      \r\n   </xsl:otherwise>\r\n  </xsl:choose>\r\n</xsl:template>\r\n<xsl:template name=\"DisplayOfficeProfile\">\r\n  <xsl:param name=\"title\" />\r\n  <xsl:param name=\"dep\" />\r\n  <xsl:param name=\"phone\" />\r\n  <xsl:param name=\"office\" />\r\n\r\n  <span class=\"psrch-Metadata\">\r\n  <xsl:if test='string-length($title) &gt; 0'>   \r\n   <xsl:value-of select=\"$title\" />  \r\n   -\r\n  </xsl:if>\r\n  <xsl:if test='string-length($dep) &gt; 0'>   \r\n   <xsl:value-of select=\"$dep\" />  \r\n   -\r\n  </xsl:if>\r\n  <xsl:if test='string-length($phone) &gt; 0'>   \r\n   <xsl:value-of select=\"$phone\" />  \r\n   -\r\n  </xsl:if>\r\n  <xsl:if test='string-length($office) &gt; 0'>   \r\n   <xsl:value-of select=\"$office\" />  \r\n  </xsl:if>\r\n  </span>\r\n  <br/>\r\n</xsl:template>\r\n\r\n<!-- End of Stylesheet -->\r\n</xsl:stylesheet>";

	internal override string V3_S2_SAWP_XSL => "<xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" >\r\n<xsl:param name=\"ResultsBy\" />\r\n<xsl:param name=\"ViewByLiteral\" />\r\n<xsl:param name=\"ViewByUrl\" />\r\n<xsl:param name=\"ViewByValue\" />\r\n<xsl:param name=\"IsNoKeyword\" />\r\n<xsl:param name=\"ShowActionLinks\" />\r\n<xsl:param name=\"AlertMeLink\" />\r\n<xsl:param name=\"AlertMeText\" />\r\n<xsl:param name=\"SrchRSSText\" />\r\n<xsl:param name=\"SrchRSSLink\" />\r\n<!-- When empty result set is returned from search -->\r\n<xsl:template name=\"dvt_1.empty\">\r\n<div class=\"srch-sort-right\">\r\n<xsl:if test=\"$AlertMeLink and $ShowActionLinks\">\r\n<span class=\"srch-alertme\" > <a href =\"{$AlertMeLink}\" id=\"CSR_AM1\"><img style=\"vertical-align: middle;\" src=\"/_layouts/images/bell.gif\" border=\"0\" alt=\"\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$AlertMeText\" /></a>\r\n</span>\r\n</xsl:if>\r\n<xsl:if test=\"$SrchRSSLink and $ShowActionLinks\">\r\n<xsl:if test=\"$AlertMeLink\"> | </xsl:if>\r\n<a type=\"application/rss+xml\" href =\"{$SrchRSSLink}\" title=\"{$SrchRSSText}\" id=\"SRCHRSSL\"><img style=\"vertical-align: middle;\" border=\"0\" src=\"/_layouts/images/rss.gif\" alt=\"\"/> <xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text> <xsl:value-of select=\"$SrchRSSText\"/></a>\r\n</xsl:if>\r\n</div>\r\n</xsl:template>\r\n<!-- Main body template. Sets the Results view (Relevance or date) options -->\r\n<xsl:template name=\"dvt_1.body\">\r\n<div>\r\n<xsl:if test=\"$ShowActionLinks\">\r\n<div class=\"srch-sort-right\">\r\n<xsl:value-of select=\"$ResultsBy\" />\r\n<xsl:if test=\"$ViewByUrl\"> | <a href =\"{$ViewByUrl}\" id=\"CSR_RV\"><xsl:value-of select=\"$ViewByLiteral\" /><xsl:value-of select=\"$ViewByValue\" /></a>\r\n</xsl:if>\r\n<xsl:if test=\"$AlertMeLink\"> |\r\n<span class=\"srch-alertme\" > <a href =\"{$AlertMeLink}\" id=\"CSR_AM2\"><img style=\"vertical-align: middle;\" src=\"/_layouts/images/bell.gif\" border=\"0\" alt=\"\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$AlertMeText\" /></a>\r\n</span>\r\n</xsl:if>\r\n<xsl:if test=\"$SrchRSSLink\">| <a type=\"application/rss+xml\" href =\"{$SrchRSSLink}\" title=\"{$SrchRSSText}\" id=\"SRCHRSSL\"><img style=\"vertical-align: middle;\" border=\"0\" src=\"/_layouts/images/rss.gif\" alt=\"\"/> <xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text> <xsl:value-of select=\"$SrchRSSText\"/></a>\r\n</xsl:if>\r\n</div>\r\n</xsl:if>\r\n</div>\r\n</xsl:template>\r\n<xsl:template match=\"/\">\r\n<xsl:variable name=\"Rows\" select=\"/All_Results/Result\" />\r\n<xsl:variable name=\"RowCount\" select=\"count($Rows)\" />\r\n<xsl:variable name=\"IsEmpty\" select=\"$RowCount = 0\" />\r\n<xsl:if test=\"$AlertMeLink\"><input type=\"hidden\" name=\"P_Query\" /><input type=\"hidden\" name=\"P_LastNotificationTime\" />\r\n</xsl:if>\r\n\r\n<xsl:call-template name=\"dvt_1.body\"/>\r\n\r\n</xsl:template>\r\n<!-- End of Stylesheet --></xsl:stylesheet>";

	internal override string V3_O12_CRWP_XSL => "<xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" >\r\n<xsl:param name=\"ResultsBy\" />\r\n<xsl:param name=\"ViewByUrl\" />\r\n<xsl:param name=\"ViewByValue\" />\r\n<xsl:param name=\"IsNoKeyword\" />\r\n<xsl:param name=\"IsFixedQuery\" />\r\n<xsl:param name=\"MoreResultsText\" />\r\n<xsl:param name=\"MoreResultsLink\" />\r\n<xsl:param name=\"CollapsingStatusLink\" />\r\n<xsl:param name=\"CollapseDuplicatesText\" />\r\n<xsl:param name=\"MeHeaderValue\" />\r\n<xsl:param name=\"CollHeaderValue\" />\r\n<xsl:param name=\"CollOfCollHeaderValue\" />\r\n<xsl:param name=\"EveryoneHeaderValue\" />\r\n<xsl:param name=\"AddToMyColleaguesText\" />\r\n<xsl:param name=\"SrchRSSText\" />\r\n<xsl:param name=\"SrchRSSLink\" />\r\n<xsl:param name=\"ShowMessage\" />\r\n<xsl:param name=\"ShowActionLinks\" />\r\n\r\n<!-- When there is keywory to issue the search -->\r\n<xsl:template name=\"dvt_1.noKeyword\">\r\n  <span class=\"ms-sbplain\">\r\n  <xsl:choose>\r\n  <xsl:when test=\"$IsFixedQuery\">\r\n      Please set the 'Fixed Query' property for the webpart.\r\n  </xsl:when>\r\n   <xsl:otherwise>\r\n      Enter one or more words to search for in the search box.\r\n   </xsl:otherwise>\r\n  </xsl:choose>\r\n  </span>       \r\n</xsl:template>\r\n\r\n\r\n<!-- When empty result set is returned from search -->\r\n <xsl:template name=\"dvt_1.empty\">\r\n<xsl:if test=\"$ShowActionLinks\">\r\n <div class=\"srch-sort\">\r\n  <xsl:if test=\"string-length($SrchRSSLink) &gt; 0\">     \r\n   <a type=\"application/rss+xml\" href =\"{$SrchRSSLink}\" title=\"{$SrchRSSText}\" id=\"SRCHRSSL\"><img border=\"0\" src=\"/_layouts/images/rss.gif\" alt=\"\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$SrchRSSText\"/></a>\r\n  </xsl:if>\r\n </div>\r\n</xsl:if>\r\n <br/> <br/>\r\n\r\n  <span class=\"ms-sbplain\" id=\"CSR_NO_RESULTS\">\r\n   No results matching your search were found.\r\n\r\n    <ol>\r\n    <li>Check your spelling. Are the words in your query spelled correctly?</li>\r\n    <li>Try using synonyms. Maybe what you're looking for uses slightly different words.</li>\r\n    <li>Make your search more general. Try more general terms in place of specific ones.</li>\r\n    <li>Try your search in a different scope. Different scopes can have different results.</li>\r\n    </ol>\r\n  </span>\r\n</xsl:template>\r\n\r\n\r\n<!-- Main body template. Sets the Results view (Relevance or date) options -->\r\n<xsl:template name=\"dvt_1.body\">\r\n  <xsl:if test=\"$ShowActionLinks\">\r\n  <div class=\"srch-sort\"> <xsl:value-of select=\"$ResultsBy\" /> \r\n   <xsl:if test=\"$ViewByUrl\">  \r\n     |     \r\n    <a href =\"{$ViewByUrl}\" id=\"CSR_RV\" title=\"{$ViewByValue}\">\r\n     <xsl:value-of select=\"$ViewByValue\" />\r\n    </a>  \r\n   </xsl:if>\r\n   <xsl:if test=\"string-length($SrchRSSLink) &gt; 0\">     \r\n     | \r\n     <a type=\"application/rss+xml\" href =\"{$SrchRSSLink}\" title=\"{$SrchRSSText}\" id=\"SRCHRSSL\"><img border=\"0\" src=\"/_layouts/images/rss.gif\" alt=\"\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$SrchRSSText\"/></a>\r\n   </xsl:if>\r\n   </div>\r\n   <div style=\"margin-top: 15px;\"></div>\r\n   <br /> <br />\r\n  </xsl:if>\r\n  \r\n  <xsl:apply-templates />\r\n  \r\n  <xsl:call-template name=\"DisplayMoreResultsAnchor\" />\r\n</xsl:template>\r\n\r\n\r\n<!-- This template is called for each result -->\r\n<xsl:template match=\"All_Results/Result\">\r\n  <xsl:variable name=\"id\" select=\"id\"/>\r\n  <xsl:variable name=\"url\" select=\"url\"/>\r\n  <xsl:variable name=\"email\" select=\"workemail\"/>\r\n  <xsl:variable name=\"sip\" select=\"sipaddress\"/>\r\n  <xsl:variable name=\"prefix\">IMNRC('</xsl:variable>\r\n  <xsl:variable name=\"suffix\">')</xsl:variable>\r\n  <table class=\"psrch-result\" CELLPADDING=\"0\" CELLSPACING=\"0\" BORDER=\"0\" width=\"100%\">\r\n    <tr>\r\n      <td class=\"psrch-imgcell\" width=\"0%\">\r\n        <table class=\"psrch-profimg\" CELLPADDING=\"0\" CELLSPACING=\"0\" BORDER=\"0\" WIDTH=\"77px\" HEIGHT=\"77px\">\r\n          <tr>\r\n            <td align=\"middle\" valign=\"middle\">\r\n              <a href=\"{$url}\" id=\"{concat('CSR_IMGL_',$id)}\" title=\"{$url}\">\r\n                <xsl:variable name=\"imgid\" select=\"concat('CSR_IMG_',$id)\"/>\r\n                <xsl:choose>\r\n                  <xsl:when test=\"pictureurl[. != '']\">\r\n                    <img id=\"{$imgid}\" src=\"{pictureurl}\" alt=\"{preferredname}\" border=\"0\" onload=\"resizeProfileImage('{$imgid}')\"/>\r\n                  </xsl:when>\r\n                  <xsl:otherwise>\r\n                    <img id=\"{$imgid}\" src=\"/_layouts/images/no_pic.gif\" alt=\"{preferredname}\" border=\"0\" onload=\"resizeProfileImage('{$imgid}')\"/>\r\n                  </xsl:otherwise>\r\n                </xsl:choose>\r\n                <script>\r\n                  window.setTimeout(\"resizeProfileImage('<xsl:value-of select=\"$imgid\"/>')\", 1)\r\n                </script>\r\n              </a>\r\n            </td>\r\n          </tr>\r\n        </table>\r\n      </td>\r\n      <td valign=\"top\" class=\"psrch-propcell\" width=\"100%\">\r\n        <span class=\"psrch-Title\">\r\n          <xsl:choose>\r\n           <xsl:when test=\"sipaddress[. != '']\">\r\n             <img border=\"0\" height=\"12\" width=\"12\" src=\"/_layouts/images/imnhdr.gif\" onload=\"{concat($prefix, $sip, $suffix)}\" ShowOfflinePawn=\"1\" id=\"{concat('CSRP_',$id,',type=sip')}\" />\r\n           </xsl:when>\r\n          <xsl:otherwise>\r\n            <img border=\"0\" height=\"12\" width=\"12\" src=\"/_layouts/images/imnhdr.gif\" onload=\"{concat($prefix, $email, $suffix)}\" ShowOfflinePawn=\"1\" id=\"{concat('CSRP_',$id,',type=smtp')}\" />\r\n         </xsl:otherwise>\r\n        </xsl:choose>\r\n          <a href=\"{$url}\" id=\"{concat('CSR_',$id)}\">\r\n            <xsl:value-of select=\"preferredname\"/>\r\n          </a>\r\n        </span>\r\n        <br/>\r\n        <div class=\"psrch-Description\">\r\n          <xsl:call-template name=\"DisplayOfficeProfile\">\r\n            <xsl:with-param name=\"title\" select=\"jobtitle\" />\r\n            <xsl:with-param name=\"dep\" select=\"department\" />\r\n            <xsl:with-param name=\"phone\" select=\"workphone\" />\r\n            <xsl:with-param name=\"office\" select=\"officenumber\" />\r\n          </xsl:call-template>\r\n        </div>\r\n\r\n        <div class=\"psrch-Description\">\r\n          <xsl:choose>\r\n            <xsl:when test=\"hithighlightedsummary[. != '']\">\r\n              <xsl:apply-templates select=\"hithighlightedsummary\" />\r\n              <br/>\r\n            </xsl:when>\r\n            <xsl:when test=\"aboutme[. != '']\">\r\n              <xsl:value-of disable-output-escaping=\"yes\" select=\"aboutme\"/>\r\n              <br/>\r\n            </xsl:when>\r\n          </xsl:choose>\r\n           <xsl:choose>\r\n            <xsl:when test=\"responsibility[. != ''] or skills[. != '']\">\r\n              <xsl:choose>\r\n                <xsl:when test=\"responsibility[. != '']\">\r\n                  <span class=\"psrch-PropLabel\">\r\n                    <xsl:text>Responsibilities: </xsl:text>\r\n                  </span>\r\n                  <span class=\"psrch-PropValue\">\r\n                    <xsl:value-of select=\"translate(responsibility,';',',')\"/>\r\n                    <xsl:text> </xsl:text>\r\n                  </span>\r\n                </xsl:when>\r\n              </xsl:choose>\r\n              <xsl:choose>\r\n                <xsl:when test=\"skills[. != '']\">\r\n                  <xsl:if test=\"responsibility[. != ''] and skills[. != '']\">\r\n                    <br/>\r\n                  </xsl:if>\r\n                  <span class=\"psrch-PropLabel\">\r\n                    <xsl:text>Skills: </xsl:text>\r\n                  </span>\r\n                  <span class=\"psrch-PropValue\">\r\n                    <xsl:value-of select=\"translate(skills,';',',')\"/>\r\n                  </span>\r\n                </xsl:when>\r\n              </xsl:choose>\r\n              <br/>\r\n            </xsl:when>\r\n            <xsl:otherwise><span /></xsl:otherwise>\r\n          </xsl:choose>\r\n        </div>\r\n        <div class=\"psrch-Description\">\r\n          <span class=\"psrch-Action\">\r\n            <xsl:call-template name=\"DisplaySize\">\r\n              <xsl:with-param name=\"size\" select=\"size\" />\r\n            </xsl:call-template>\r\n            <xsl:call-template name=\"DisplayCollapsingStatusLink\">\r\n              <xsl:with-param name=\"status\" select=\"collapsingstatus\"/>\r\n              <xsl:with-param name=\"url\" select=\"$url\"/>\r\n            </xsl:call-template>\r\n            <xsl:choose>\r\n              <xsl:when test=\"addtomycolleaguesurl[. != '']\">\r\n                <xsl:call-template name=\"DisplayAddToMyColleaguesLink\">\r\n                  <xsl:with-param name=\"url\" select=\"addtomycolleaguesurl\"/>\r\n                </xsl:call-template>\r\n              </xsl:when>\r\n            </xsl:choose>\r\n          </span>\r\n          <br/>\r\n        </div >\r\n      </td>\r\n    </tr>\r\n  </table>          \r\n</xsl:template>\r\n\r\n<xsl:template name=\"HitHighlighting\"> \r\n <xsl:param name=\"hh\" /> \r\n <xsl:apply-templates select=\"$hh\"/> \r\n</xsl:template>\r\n\r\n<xsl:template match=\"ddd\"> \r\n  &#8230;  \r\n</xsl:template> \r\n<xsl:template match=\"c0\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c1\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c2\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c3\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c4\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c5\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c6\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c7\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c8\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"c9\"> \r\n    <b><xsl:value-of select=\".\"/></b>\r\n</xsl:template> \r\n<xsl:template match=\"All_Results/DummyResult/Me\">\r\n    <span class=\"srch-SocDistTitle\">\r\n\t<xsl:value-of select=\"$MeHeaderValue\" />\r\n    </span>\r\n   \r\n</xsl:template> \r\n\r\n<xsl:template match=\"All_Results/DummyResult/Colleague\">\r\n    <span class=\"srch-SocDistTitle\">\r\n\t<xsl:value-of select=\"$CollHeaderValue\" />\r\n    </span>\r\n   \r\n</xsl:template> \r\n<xsl:template match=\"All_Results/DummyResult/ColleagueOfColleague\">\r\n    <span class=\"srch-SocDistTitle\">\r\n\t<xsl:value-of select=\"$CollOfCollHeaderValue\" />\r\n    </span> \r\n</xsl:template>\r\n<xsl:template match=\"All_Results/DummyResult/Everyone\">\r\n    <span class=\"srch-SocDistTitle\">\r\n\t<xsl:value-of select=\"$EveryoneHeaderValue\" />\r\n    </span> \r\n</xsl:template>\r\n\r\n<!-- The size attribute for each result is prepared here -->\r\n<xsl:template name=\"DisplaySize\">\r\n  <xsl:param name=\"size\" /> \r\n  <xsl:if test='string-length($size) &gt; 0'>       \r\n   <xsl:if test=\"number($size) &gt; 0\">\r\n   - <b>\r\n    <xsl:choose>\r\n     <xsl:when test=\"round($size div 1024) &lt; 1\"><xsl:value-of select=\"$size\" /> Bytes</xsl:when>\r\n     <xsl:when test=\"round($size div (1024 *1024)) &lt; 1\"><xsl:value-of select=\"round($size div 1024)\" />KB</xsl:when>\r\n     <xsl:otherwise><xsl:value-of select=\"round($size div (1024 * 1024))\"/>MB</xsl:otherwise>\r\n    </xsl:choose>\r\n    </b>\r\n   </xsl:if>\r\n  </xsl:if>\r\n</xsl:template>\r\n\r\n<!-- The \"view more results\" for fixed query -->\r\n<xsl:template name=\"DisplayMoreResultsAnchor\">\r\n  <xsl:if test=\"$MoreResultsLink\">\r\n   <a href=\"{$MoreResultsLink}\">\r\n    <xsl:value-of select=\"$MoreResultsText\"/> \r\n    </a>\r\n   </xsl:if>\r\n</xsl:template>\r\n\r\n<xsl:template name=\"DisplayAddToMyColleaguesLink\">\r\n    <xsl:param name=\"url\"/>\r\n       <a href=\"{$url}\">\r\n          <xsl:value-of select=\"$AddToMyColleaguesText\"/>\r\n       </a><br/>\r\n</xsl:template>\r\n\r\n<!-- document collapsing link setup -->\r\n<xsl:template name=\"DisplayCollapsingStatusLink\">\r\n    <xsl:param name=\"status\"/>\r\n    <xsl:param name=\"url\"/>\r\n    <xsl:if test=\"$CollapsingStatusLink\">\r\n      <xsl:choose>\r\n          <xsl:when test=\"$status=1\">\r\n              <br/>\r\n              <xsl:variable name=\"CollapsingStatusHref\" select=\"concat(substring-before($CollapsingStatusLink, '$$COLLAPSE_PARAM$$'), 'duplicates:&quot;', $url, '&quot;', substring-after($CollapsingStatusLink, '$$COLLAPSE_PARAM$$'))\"/>\r\n              [<a href=\"{$CollapsingStatusHref}\" title=\"{$CollapseDuplicatesText}\">\r\n              <xsl:value-of select=\"$CollapseDuplicatesText\"/>\r\n              </a>]\r\n          </xsl:when>\r\n      </xsl:choose>\r\n    </xsl:if>\r\n</xsl:template>\r\n\r\n<!-- XSL transformation starts here -->\r\n<xsl:template match=\"/\">\r\n  <xsl:choose>\r\n   <xsl:when test=\"$IsNoKeyword = 'True'\" >\r\n    <xsl:call-template name=\"dvt_1.noKeyword\" />\r\n   </xsl:when>\r\n   <xsl:when test=\"$ShowMessage = 'True'\">\r\n     <xsl:call-template name=\"dvt_1.empty\" />\r\n   </xsl:when>\r\n   <xsl:otherwise>\r\n    <xsl:call-template name=\"dvt_1.body\"/>      \r\n   </xsl:otherwise>\r\n  </xsl:choose>\r\n</xsl:template>\r\n<xsl:template name=\"DisplayOfficeProfile\">\r\n  <xsl:param name=\"title\" />\r\n  <xsl:param name=\"dep\" />\r\n  <xsl:param name=\"phone\" />\r\n  <xsl:param name=\"office\" />\r\n\r\n  <span class=\"psrch-Metadata\">\r\n  <xsl:if test='string-length($title) &gt; 0'>   \r\n   <xsl:value-of select=\"$title\" />  \r\n   -\r\n  </xsl:if>\r\n  <xsl:if test='string-length($dep) &gt; 0'>   \r\n   <xsl:value-of select=\"$dep\" />  \r\n   -\r\n  </xsl:if>\r\n  <xsl:if test='string-length($phone) &gt; 0'>   \r\n   <xsl:value-of select=\"$phone\" />  \r\n   -\r\n  </xsl:if>\r\n  <xsl:if test='string-length($office) &gt; 0'>   \r\n   <xsl:value-of select=\"$office\" />  \r\n  </xsl:if>\r\n  </span>\r\n  <br/>\r\n</xsl:template>\r\n\r\n<!-- End of Stylesheet -->\r\n</xsl:stylesheet>";

	internal override string V3_O12_SAWP_XSL => "<xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" >\r\n<xsl:param name=\"ResultsBy\" />\r\n<xsl:param name=\"ViewByLiteral\" />\r\n<xsl:param name=\"ViewByUrl\" />\r\n<xsl:param name=\"ViewByValue\" />\r\n<xsl:param name=\"IsNoKeyword\" />\r\n<xsl:param name=\"ShowActionLinks\" />\r\n<xsl:param name=\"AlertMeLink\" />\r\n<xsl:param name=\"AlertMeText\" />\r\n<xsl:param name=\"SrchRSSText\" />\r\n<xsl:param name=\"SrchRSSLink\" />\r\n<!-- When empty result set is returned from search -->\r\n<xsl:template name=\"dvt_1.empty\">\r\n<div class=\"srch-sort-right\">\r\n<xsl:if test=\"$AlertMeLink and $ShowActionLinks\">\r\n<span class=\"srch-alertme\" > <a href =\"{$AlertMeLink}\" id=\"CSR_AM1\"><img style=\"vertical-align: middle;\" src=\"/_layouts/images/bell.gif\" border=\"0\" alt=\"\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$AlertMeText\" /></a>\r\n</span>\r\n</xsl:if>\r\n<xsl:if test=\"$SrchRSSLink and $ShowActionLinks\">\r\n<xsl:if test=\"$AlertMeLink\"> | </xsl:if>\r\n<a type=\"application/rss+xml\" href =\"{$SrchRSSLink}\" title=\"{$SrchRSSText}\" id=\"SRCHRSSL\"><img style=\"vertical-align: middle;\" border=\"0\" src=\"/_layouts/images/rss.gif\" alt=\"\"/> <xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text> <xsl:value-of select=\"$SrchRSSText\"/></a>\r\n</xsl:if>\r\n</div>\r\n</xsl:template>\r\n<!-- Main body template. Sets the Results view (Relevance or date) options -->\r\n<xsl:template name=\"dvt_1.body\">\r\n<div>\r\n<xsl:if test=\"$ShowActionLinks\">\r\n<div class=\"srch-sort-right\">\r\n<xsl:value-of select=\"$ResultsBy\" />\r\n<xsl:if test=\"$ViewByUrl\"> | <a href =\"{$ViewByUrl}\" id=\"CSR_RV\"><xsl:value-of select=\"$ViewByLiteral\" /><xsl:value-of select=\"$ViewByValue\" /></a>\r\n</xsl:if>\r\n<xsl:if test=\"$AlertMeLink\"> |\r\n<span class=\"srch-alertme\" > <a href =\"{$AlertMeLink}\" id=\"CSR_AM2\"><img style=\"vertical-align: middle;\" src=\"/_layouts/images/bell.gif\" border=\"0\" alt=\"\"/><xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text><xsl:value-of select=\"$AlertMeText\" /></a>\r\n</span>\r\n</xsl:if>\r\n<xsl:if test=\"$SrchRSSLink\">| <a type=\"application/rss+xml\" href =\"{$SrchRSSLink}\" title=\"{$SrchRSSText}\" id=\"SRCHRSSL\"><img style=\"vertical-align: middle;\" border=\"0\" src=\"/_layouts/images/rss.gif\" alt=\"\"/> <xsl:text disable-output-escaping=\"yes\">&amp;nbsp;</xsl:text> <xsl:value-of select=\"$SrchRSSText\"/></a>\r\n</xsl:if>\r\n</div>\r\n</xsl:if>\r\n</div>\r\n</xsl:template>\r\n<xsl:template match=\"/\">\r\n<xsl:variable name=\"Rows\" select=\"/All_Results/Result\" />\r\n<xsl:variable name=\"RowCount\" select=\"count($Rows)\" />\r\n<xsl:variable name=\"IsEmpty\" select=\"$RowCount = 0\" />\r\n<xsl:if test=\"$AlertMeLink\"><input type=\"hidden\" name=\"P_Query\" /><input type=\"hidden\" name=\"P_LastNotificationTime\" />\r\n</xsl:if>\r\n\r\n<xsl:call-template name=\"dvt_1.body\"/>\r\n\r\n</xsl:template>\r\n<!-- End of Stylesheet --></xsl:stylesheet>";

	internal override StringCollection DefaultSelectProperties => Configuration.PeopleProperties;

	protected override ToolPart ToolPart => (ToolPart)(object)new PeopleCoreResultsToolPart(base.ShowActionLinks);

	private void SetXsltArgumentListParameter(ArgumentClassWrapper argList, string parameterName, string parameterValue)
	{
		try
		{
			argList.RemoveParameter(parameterName, string.Empty);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1684943159u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "PeopleCoreResultsWebPart: Removing XsltArgumentListParameter '{0}' failed with exception {1}", "<PII parameterName>", ex.GetType());
		}
		if (parameterValue == null)
		{
			parameterValue = string.Empty;
		}
		argList.SetParameter(parameterName, string.Empty, (object)parameterValue);
	}

	private void AddFilterCategoryArgument(ArgumentClassWrapper argList)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " AddFilterCategoryArgument";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (!base.ShowSearchResults)
			{
				return;
			}
			string text2 = ((Control)(object)this).Page.Request.QueryString["r"];
			if (string.IsNullOrEmpty(text2))
			{
				return;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.CurrentCulture);
			MatchCollection matchCollection = new Regex("owstaxId\"?(?<filter>[^=\"]+)\"?=#0?(?<guid>[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12})(:\"(?<label>[^\"]*)\")?").Matches(text2);
			if (matchCollection != null)
			{
				foreach (Match item in matchCollection)
				{
					if (item == null)
					{
						continue;
					}
					GroupCollection groups = item.Groups;
					if (groups != null)
					{
						Group obj = groups["filter"];
						if (obj != null && !string.IsNullOrEmpty(obj.Value) && !dictionary.ContainsKey(obj.Value))
						{
							dictionary.Add(obj.Value, string.Empty);
						}
					}
				}
			}
			if (dictionary.Keys.Count <= 0)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string key in dictionary.Keys)
			{
				if (!string.IsNullOrEmpty(key))
				{
					AppendFilterCategoryNameXml(stringBuilder, key);
				}
			}
			XmlDocument xmlDocument = new XmlDocument();
			XmlDocumentFragment xmlDocumentFragment = xmlDocument.CreateDocumentFragment();
			xmlDocumentFragment.InnerXml = stringBuilder.ToString();
			argList.SetParameter("FilterNodeSet", string.Empty, (object)xmlDocumentFragment.CreateNavigator().Select("filter"));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void AppendFilterCategoryNameXml(StringBuilder sb, string filterName)
	{
		if (sb != null)
		{
			sb.Append("<");
			sb.Append("filter");
			sb.Append(" title=\"");
			sb.Append(HttpEncodingUtility.HtmlAttributeEncode(filterName));
			sb.Append("\"/>");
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
			if (!base.ShowSearchResults)
			{
				xmlResponseDoc = new XmlDocument();
				XmlElement newChild = xmlResponseDoc.CreateElement("All_Results");
				xmlResponseDoc.AppendChild(newChild);
				return xmlResponseDoc.CreateNavigator();
			}
			XPathNavigator xPathNavigator = base.GetXPathNavigator(viewPath);
			if (xPathNavigator != null && xmlResponseDoc != null)
			{
				XmlNodeList xmlNodeList = xmlResponseDoc.SelectNodes("/All_Results/Result");
				if (xmlNodeList == null || xmlNodeList.Count < 1)
				{
					ULS.SendTraceTag(1684943160u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "PeopleCoreResultsWebPart: No results were returned.");
					return xPathNavigator;
				}
			}
			return xPathNavigator;
		}
		catch (SrhdcNoKeywordException)
		{
			ULS.SendTraceTag(1684943161u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Verbose, "PeopleCoreResultsWebPart: No Keyword was specified");
			xmlResponseDoc = new XmlDocument();
			XmlElement newChild2 = xmlResponseDoc.CreateElement("All_Results");
			xmlResponseDoc.AppendChild(newChild2);
			bIsNoKeywordException = true;
			return xmlResponseDoc.CreateNavigator();
		}
		catch (SrhdcException ex2)
		{
			ULS.SendTraceTag(1684943201u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "PeopleCoreResultsWebPart: SearchException was thrown {0}", ex2.GetType());
			_QueryError.AddMessage(ErrorLevel.Fatal, ex2.Message);
			bIsSrhdcError = true;
			errorId = ex2.ErrorCode;
			return null;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1684943202u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "PeopleCoreResultsWebPart: Exception was thrown {0}", ex3.GetType());
			_QueryError.AddMessage(ErrorLevel.Fatal, ex3.ToString());
			return null;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void ConfigureDataSourceProperties()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		string text = ((Part)(object)this).Title + " ConfigureDataSourceProperties";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			if (base.ShowSearchResults)
			{
				base.ConfigureDataSourceProperties();
				if (!(((DataFormWebPart)this).DataSource is CoreResultsDatasource coreResultsDatasource))
				{
					throw new WebPartPageUserException(_DataSourceIsNullError);
				}
				KeywordQueryReader instance = KeywordQueryReader.GetInstance(((Control)(object)this).Page, base.QueryNumber);
				if (SortBy == PeopleSortBy.Name || (!instance.HasPeopleSort && DefaultPeopleView == PeopleResultsView.Name))
				{
					coreResultsDatasource.SortOrder.Clear();
					coreResultsDatasource.SortOrder.Add("FirstName", SortDirection.Ascending);
					instance.DefaultSort = "name";
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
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
			if (DefaultPeopleView == PeopleResultsView.SocialDistance)
			{
				base.DefaultRankingModelID = "4790B250-E2AF-4E4A-8136-600739EE3163";
			}
			else
			{
				base.DefaultRankingModelID = "D9BFB1A1-9036-4627-83B2-BBD9983AC8A1";
			}
			base.EnablePhonetic = true;
			base.EnableNicknames = true;
			base.OnInit(e);
			KeywordQueryReader instance = KeywordQueryReader.GetInstance(((Control)(object)this).Page, base.QueryNumber);
			if (string.IsNullOrEmpty(instance.Scope))
			{
				instance.IsPeopleScope = true;
			}
			EnsureWebpartReady();
			if (string.IsNullOrEmpty(base.PropertiesToRetrieve))
			{
				return;
			}
			string text2 = string.Empty;
			if (base.PropertiesToRetrieve.IndexOf("ServiceApplicationID", StringComparison.OrdinalIgnoreCase) == -1)
			{
				text2 += "<Column Name=\"ServiceApplicationID\"/>";
			}
			if (base.PropertiesToRetrieve.IndexOf("SocialDistance", StringComparison.OrdinalIgnoreCase) == -1)
			{
				text2 += "<Column Name=\"SocialDistance\"/>";
			}
			if (!string.IsNullOrEmpty(text2))
			{
				int num = base.PropertiesToRetrieve.IndexOf("</Columns>", StringComparison.OrdinalIgnoreCase);
				if (num != -1)
				{
					base.PropertiesToRetrieve = base.PropertiesToRetrieve.Insert(num, text2);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void ModifyXsltArgumentList(ArgumentClassWrapper argList)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " ModifyXsltArgumentList";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			base.ModifyXsltArgumentList(argList);
			argList.SetParameter("IsPeopleCoreResultsWebPart", string.Empty, (object)true);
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
			int num = fullResultLocationList?.ReturnedResults ?? 0;
			if (!bIsNoKeywordException && (num > 0 || !base.ShowSearchResults))
			{
				argList.RemoveParameter("ShowMessage", string.Empty);
				argList.SetParameter("ShowMessage", string.Empty, (object)false);
			}
			string rawUrl = HttpContext.Current.Request.RawUrl;
			IUrlBuilder urlBuilder = WebPartPlatform.Current.CreateUrlBuilder(rawUrl.Split(CoreResultsWebPart.split)[0]);
			urlBuilder.CopyAllParams();
			urlBuilder.RemoveParam(SearchWPCommon.m_csQIStartAtArr[(int)base.QueryNumber]);
			urlBuilder.SetParam(SearchCommon.QIHasSortArr[(int)base.QueryNumber], "True");
			RankingModel currentRankingModel = SearchCommon.GetCurrentRankingModel(((Control)(object)this).Page, base.QueryNumber);
			string val2 = "D9BFB1A1-9036-4627-83B2-BBD9983AC8A1";
			switch (currentRankingModel)
			{
			case RankingModel.Name:
				val2 = "0BBA4D7D-4F2C-4086-975A-8F9D2B6C6D53";
				break;
			case RankingModel.Expertise:
				val2 = "C8BDD081-7379-4c71-AAC8-61B6AA6E25A6";
				break;
			}
			urlBuilder.RemoveParam(SearchWPCommon.m_csQIViewArr[(int)base.QueryNumber]);
			urlBuilder.SetParam(SearchCommon.m_csQIRankingModelIDArr[(int)base.QueryNumber], val2);
			string uRL = urlBuilder.URL;
			SetXsltArgumentListParameter(argList, "RelevanceSortUrl", uRL);
			SetXsltArgumentListParameter(argList, "RelevanceSortLabel", WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRRelevance));
			urlBuilder.SetParam(SearchWPCommon.m_csQIViewArr[(int)base.QueryNumber], "name");
			string uRL2 = urlBuilder.URL;
			SetXsltArgumentListParameter(argList, "NameSortUrl", uRL2);
			SetXsltArgumentListParameter(argList, "NameSortLabel", WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_PCRName));
			string text2 = null;
			if (!SearchCommon.ShouldHideColleaguesFeature)
			{
				val2 = "4790B250-E2AF-4E4A-8136-600739EE3163";
				switch (currentRankingModel)
				{
				case RankingModel.Name:
					val2 = "5DF7BA10-55D6-4da1-B55F-896F7BCB486B";
					break;
				case RankingModel.Expertise:
					val2 = "02B657FE-924F-4b2b-BB91-4A12BAF9929A";
					break;
				}
				urlBuilder.RemoveParam(SearchWPCommon.m_csQIViewArr[(int)base.QueryNumber]);
				urlBuilder.SetParam(SearchCommon.m_csQIRankingModelIDArr[(int)base.QueryNumber], val2);
				text2 = urlBuilder.URL;
				SetXsltArgumentListParameter(argList, "SocialDistanceSortUrl", text2);
				SetXsltArgumentListParameter(argList, "SocialDistanceSortLabel", WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_PCRSocialDistance));
			}
			string empty = string.Empty;
			string parameterValue = string.Empty;
			string parameterValue2 = string.Empty;
			SetXsltArgumentListParameter(argList, "ViewByValue", string.Empty);
			SetXsltArgumentListParameter(argList, "ViewByUrl", string.Empty);
			if (SortBy == PeopleSortBy.SocialDistance)
			{
				SetXsltArgumentListParameter(argList, "DropDownOption", "1");
				empty = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRResultsBy) + WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_PCRSocialDistance);
				parameterValue = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRViewBy) + WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRRelevance);
				parameterValue2 = uRL;
			}
			else if (SortBy == PeopleSortBy.Name)
			{
				SetXsltArgumentListParameter(argList, "DropDownOption", "2");
				empty = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRResultsBy) + WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_PCRName);
				parameterValue = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRViewBy) + WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRRelevance);
				parameterValue2 = uRL;
			}
			else
			{
				SetXsltArgumentListParameter(argList, "DropDownOption", "0");
				empty = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRResultsBy) + WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRRelevance);
				if (!string.IsNullOrEmpty(text2))
				{
					parameterValue = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRViewBy) + WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_PCRSocialDistance);
					parameterValue2 = text2;
				}
			}
			SetXsltArgumentListParameter(argList, "ResultsBy", empty);
			SetXsltArgumentListParameter(argList, "ViewByValue", parameterValue);
			SetXsltArgumentListParameter(argList, "ViewByUrl", parameterValue2);
			SetXsltArgumentListParameter(argList, "RecentContentLabel", StringResourceManager.GetString(LocStringId.SearchResults_PCRRecentcontent));
			SetXsltArgumentListParameter(argList, "PopupFetcingResultLabel", StringResourceManager.GetString(LocStringId.SearchResults_PopupFetcingResult));
			argList.SetParameter("NoPeopleResults", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRNoPeopleResults));
			argList.SetParameter("NoPeopleResults1", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRNoPeopleResults1));
			argList.SetParameter("NoPeopleResults2", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRNoPeopleResults2));
			argList.SetParameter("NoPeopleResults3", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRNoPeopleResults3));
			argList.SetParameter("NoPeopleResults4", string.Empty, (object)WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_CRNoPeopleResults4));
			argList.SetParameter("ShowPeopleSortDropdown", string.Empty, (object)ShowPeopleSortDropdown);
			argList.SetParameter("RecentUpdateTabLabel", string.Empty, (object)SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.SearchResults_MostRecentUpdated)));
			AddFilterCategoryArgument(argList);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		string text = ((Part)(object)this).Title + " OnPreRender";
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			base.OnPreRender(e);
			if (!((Control)(object)this).Page.ClientScript.IsClientScriptBlockRegistered("resizeprofileimg_peoplesearch"))
			{
				((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "resizeprofileimg_peoplesearch", "\r\n<script>\r\nfunction resizeProfileImageCore(objid, maxWidth, maxHeight) {\r\n    var obj = document.getElementById(objid);\r\n    var oldResize=obj.onresize;\r\n    obj.onresize=null;\r\n    if ((obj != null) && (obj.height > 0) && (obj.width > 0)) {\r\n        try {\r\n            var ratiomax = maxHeight/maxWidth;\r\n            var ratioobj = obj.height/obj.width;\r\n\r\n            if (ratiomax > ratioobj) { // too wide\r\n                obj.width = maxWidth;\r\n            }\r\n            else { // too tall\r\n                obj.height = maxHeight;\r\n            }\r\n        }\r\n        catch (e) {\r\n        }\r\n    }\r\n    obj.onresize=oldResize;\r\n}\r\nfunction resizeProfileImage(objid) {\r\n    resizeProfileImageCore(objid, 75, 75);\r\n}\r\n</script>\r\n");
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
