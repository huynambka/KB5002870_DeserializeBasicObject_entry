using System.Globalization;
using System.Security.Permissions;
using System.Web.UI.WebControls;

namespace Microsoft.Office.Server.Search.Extended.Administration.Common;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
internal sealed class SearchAdminConstants
{
	internal static string EXTENDED_SEARCH_SITEMAP_PROVIDER => "ExtendedSearchXmlContentMapProvider";

	internal static string QS_USER_CTX_NAME => "kwd";

	internal static string QS_KEYWORD_NAME => "kwd";

	internal static string QS_SPELLCHECK_EXCEPTION_NAME => "k";

	internal static string QS_ENTITY_EXTRACTOR_NAME => "k";

	internal static string QS_ENTITY_NAME => "e";

	internal static string QS_ENTITY_MODE => "m";

	internal static string QS_PROMOTION_NAME => "p";

	internal static string QS_BOOSTDEMOTION_MODE => "mode";

	internal static string QS_FEATUREDCONTENT_NAME => "f";

	internal static string QS_CRAWLED_PROPERTY_NAME => "p";

	internal static string QS_CRAWLED_CATEGORY_NAME => "k";

	internal static string QS_SERVICE_APPLICATION_ID => "appid";

	internal static string QS_PROPERTY_SET => "propSet";

	internal static string QS_VARIANT_TYPE => "v";

	internal static string QS_LANGUAGE => "l";

	internal static string QS_USERCONTEXTS => "uc";

	internal static int KEYWORD_BOOST_VALUE => 1000000;

	internal static int KEYWORD_DEMOTION_VALUE => -1000000;

	internal static int SITE_BOOST_VALUE => 1000;

	internal static int SITE_DEMOTION_VALUE => -1000;

	internal static string USER_CONTEXT_DISPLAY_NAME => "DisplayName";

	internal static string USER_CONTEXT_NAME => "Name";

	internal static string USER_CONTEXT_KEY => "Key";

	internal static string USER_CONTEXT_LOCATIONS => "locations";

	internal static string USER_CONTEXT_ROLES => "roles";

	internal static string USER_CONTEXT_MANAGEMENT_PAGE_NAME => "UserContextmanagement.aspx";

	internal static string USER_CONTEXT_DISPLAY_NAME_COLUMN => "DisplayName";

	internal static string USER_CONTEXT_DISPLAY_NAME_URL_COLUMN => "DisplayNameURL";

	internal static string USER_CONTEXT_ROLES_COLUMN => "roles";

	internal static string USER_CONTEXT_LOCATIONS_COLUMN => "locations";

	internal static string USER_CONTEXT_ADD_USER_CONTEXT_PAGE_NAME => "AddUserContext.aspx";

	internal static string SPELLCHECK_MANAGEMENT_PAGE_NAME => "SpellCheckManagement.aspx";

	internal static string SPELLCHECK_ADD_PAGE_NAME => "AddSpellCheck.aspx";

	internal static string ENTITY_MANAGEMENT_PAGE_NAME => "EntityManagement.aspx";

	internal static string ENTITY_ADD_PAGE_NAME => "AddEntity.aspx";

	internal static string ENTITY_INCLUDE_LIST_PAGE_NAME => "EntityIncludeList.aspx";

	internal static string ENTITY_EXCLUDE_LIST_PAGE_NAME => "EntityExcludeList.aspx";

	internal static string ADD_FEATURED_CONTENT_PAGE_NAME => "AddFeaturedContent.aspx";

	internal static string ADD_BEST_BET_PAGE_NAME => "AddBestBet.aspx";

	internal static string RANK_PROMOTION_MANAGEMENT_PAGE_NAME => "RankPromotionManagement.aspx";

	internal static string ADD_RANK_PROMOTION_PAGE_NAME => "AddRankPromotion.aspx";

	internal static string CRAWLED_PROPERTIES_MANAGEMENT_PAGE_NAME => "CrawledProperties.aspx";

	internal static string CRAWLED_CATEGORIES_MANAGEMENT_PAGE_NAME => "CrawledCategories.aspx";

	internal static string KEYWORD_MANAGEMENT_PAGE_NAME => "ContextualKeywordManagement.aspx";

	internal static string ADDKEYWORD_PAGE_NAME => "AddKeyword.aspx";

	internal static string KEYWORDDETAILS_PAGE_NAME => "KeywordDetails.aspx";

	internal static string KEYWORD_COLUMN_NAME => "Keyword";

	internal static string SYNONYMS_COLUMN_NAME => "Synonyms";

	internal static string FEATUREDCONTENT_COLUMN_NAME => "FeaturedContent";

	internal static string BESTBETS_COLUMN_NAME => "BestBets";

	internal static string RANKPROMOTION_COLUMN_NAME => "RankPromotion";

	internal static string DEMOTIONS_COLUMN_NAME => "Demotions";

	internal static string MODIFIED_COLUMN_NAME => "Modified";

	internal static string CHANGED_COLUMN_NAME => "Changed";

	internal static char SEPARATOR => ',';

	internal static string USERCTX_SEPARATOR => ";";

	internal static string ADMINOM_EXCEPTION_MESSAGE => "Unexpected error occurred while communicating with Administration Service";

	internal static int DUP_USER_CONTEXT_ERROR_CODE => 100;

	internal static int INVALID_OR_DELETED_USER_CONTEXT_ERROR_CODE => 101;

	internal static string ALPHANUMERIC_REGEX => "^[\\u3000-\\ufaff\\u0590-\\u05FF\\u0600-\\u06FF\\uFB50-\\uFDFF\\uFE70-\\uFEFE\\u0E00-\\u0E7F\\u0900-\\u097F\\u0400-\\u04FF\\u0370-\\u03FF\\u1F00-\\u1FFF\\u0000-\\u017F\\u0180-\\u024F\\u1E00-\\u1EFF\\uFB00-\\uFB4F\\uFF00-\\uFFEF\\uFFF0-\\uFFFD\\u00c0-\\u01ffa-zA-Z0-9&\\-\\s]+$";

	internal static string ALPHANUMERIC_REGEX_LETTER_NUMBERS => "^[a-zA-Z0-9]+$";

	internal static string URL_REGEX => "^(?:(?:ht|f)tp(?:s?)\\:\\/\\/)(?:\\w+:\\w+@)?(?:(?:(?:[-\\w]+\\.)+(?:com|org|net|gov|mil|biz|info|mobi|name|aero|jobs|museum|travel|[a-z]{2}))|localhost|([\\w]{1,1})+[-.\\w]+([\\w]{1,1})+)(?::[\\d]{1,5})?(?:(?:(?:/(?:[-\\w~!$+|.,=]|%[a-f\\d]{2})+)+|/)+|\\?|#)?(?:(?:\\?(?:[-\\w~!$+|.,*:]|%[a-f\\d{2}])+=(?:[-\\w~!$+|.,*:=]|%[a-f\\d]{2})*)(?:&(?:[-\\w~!$+|.,*:]|%[a-f\\d{2}])+=(?:[-\\w~!$+|.,*:=]|%[a-f\\d]{2})*)*)*(?:#(?:[-\\w~!$+|.,*:=]|%[a-f\\d]{2})*)?$";

	internal static string FAST_SITE_ADMIN_FEATURE_ID => "5EAC763D-FBF5-4d6f-A76B-EDED7DD7B0A5";

	internal static string FAST_CENTRAL_ADMIN_FEATURE_ID => "4379B5B4-DB63-43ca-A78E-D3E281BAB561";

	internal static string WILDCARD_REGEX => "[^\\u00c0-\\u01ffa-zA-Z0-9&\\-\\s]";

	internal static string ERROR_IMG => string.Format(CultureInfo.InvariantCulture, "<img src='{0}'/> ", new object[1] { ImageUrl(images.Error) });

	internal static string KEYWORD_EXCEPTION => " <a href='" + ADDKEYWORD_PAGE_NAME + "?" + QS_KEYWORD_NAME + "={0}'>" + StringResourceManager.GetString(LocStringId.FSADMIN_EditKeywordInformation_Link_Title) + "</a>";

	internal static string USERCONTEXT_POPUP_URL => "<a href=\"{0}\" id=\"linkUserContexts\" class=\"ms-toolbar\">{1}</a>";

	internal static HorizontalAlign DEFAULT_ALIGNMENT
	{
		get
		{
			if (!CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
			{
				return HorizontalAlign.Left;
			}
			return HorizontalAlign.Right;
		}
	}

	internal static string ImageUrl(images Images)
	{
		string text = "/_layouts/images/";
		return Images switch
		{
			images.AddNew => text + "newitem.gif", 
			images.Delete => text + "delete.gif", 
			images.Edit => text + "edit.gif", 
			images.Refresh => text + "refresh.gif", 
			images.SortUpImageUrl => text + "sortup.gif", 
			images.SortDownImageUrl => text + "sortdown.gif", 
			images.Prev => text + ((!CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft) ? "pprevon.gif" : "pnexton.gif"), 
			images.Next => text + ((!CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft) ? "pnexton.gif" : "pprevon.gif"), 
			images.Error => text + "crit_16.gif", 
			images.PrevCentral => "/_layouts/" + CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + "/images/prev.gif", 
			images.NextCentral => "/_layouts/" + CultureInfo.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture) + "/images/next.gif", 
			_ => "", 
		};
	}
}
