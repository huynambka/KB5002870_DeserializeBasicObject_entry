using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Infrastructure;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Strings
{
	public class LengthRestrictions
	{
		public class Categories
		{
			public const int Title = 100;

			public const int Description = 1000;

			public const int OverrideUrl = 1000;

			public const int SmallIconUrl = 1000;

			public const int LargeIconUrl = 1000;

			public const int ContactName = 120;

			public const int ContactEmail = 150;

			public const int ContactImageUrl = 1000;

			public const int Synonym = 1000;
		}

		public class Listings
		{
			public const int Title = 100;

			public const int GroupTitle = 100;

			public const int Description = 1000;

			public const int Url = 2048;

			public const int PersonEmail = 150;

			public const int PersonPreferredName = 150;

			public const int SmallIconUrl = 1000;

			public const int LargeIconUrl = 1000;
		}

		public class InputField
		{
			public const int Date = 30;

			public const int Integer = 11;

			public const int GenericSmall = 100;

			public const int GenericMedium = 500;

			public const int GenericLarge = 1000;

			public const int GenericHuge = 2048;
		}

		public class PortalProperties
		{
			public const int Title = 80;

			public const int Description = 200;

			public const int TeamServicesURL = 260;

			public const int PersonalSitesAdminVServer = 128;

			public const int PersonalSitesURL = 220;
		}
	}

	public class ImageFileNames
	{
		public const string Empty = "empty.gif";

		public const string Blank = "blank.gif";

		public const string Transparent = "trans.gif";

		public const string LargeError = "crit_32.gif";

		public const string SmallError = "crit_16.gif";

		public const string Warning = "errlg.GIF";

		public const string ReturnToSiteLeftArrow = "leftarro.gif";

		public const string ControlPanelItemBullet = "rect.gif";

		public const string ListBullet = "lstbulet.gif";

		public const string ListingMenuNew = "newitem.gif";

		public const string ListingMenuEdit = "edititem.gif";

		public const string ListingMenuDelete = "delitem.gif";

		public const string ListingMenuMakeBestBet = "trans.gif";

		public const string ListingMenuRemoveBestBet = "trans.gif";

		public const string ListingMenuApprove = "trans.gif";

		public const string ListingMenuReject = "trans.gif";

		public const string ListingMenuMakePending = "trans.gif";

		public const string ListingMenuArchive = "trans.gif";

		public const string ListingMenuPreview = "trans.gif";

		public const string ListingMenuMove = "trans.gif";

		public const string ListingMenuPin = "trans.gif";

		public const string DefaultSiteLogoUrl = "sitelogo.gif";
	}

	public class SiteFileNames
	{
		public const string TextListingViewerPage = "txtlstvw.aspx";

		public const string EditListingPage = "speditlisting.aspx";

		public const string EditCategoryPage = "speditcategory.aspx";

		public const string MoveListingPage = "spmovelisting.aspx";

		public const string ProxyPage = "proxy.aspx";

		public const string DefaultTeamSitesCreationUrl = "scsignup.aspx";
	}

	public class QueryStringParameters
	{
		public const string AccountName = "AccountName";

		public const string Source = "Source";

		public const string CategoryID = "CatID";

		public const string ListingID = "LstID";

		public const string AnchorCategoryID = "AnchorID";

		public const string Mode = "Mode";

		public const string ExpandLevel = "ExpandLevel";

		public const string ConsoleView = "ConsoleView";

		public const string PageView = "PageView";

		public const string SelectedCategories = "SelectedCategories";

		public const string MultiSelect = "MultiSelect";

		public const string View = "View";

		public const string ReturnToCategory = "RetToCat";

		public const string Url = "Url";

		public const string PreSetBestBet = "PreSetBestBet";

		public const string UniqueID = "UniqueID";

		public const string Data = "Data";

		public const string PortalName = "PortalName";

		public const string PortalUrl = "PortalUrl";

		public const string Public = "Public";

		public const string SiteTitle = "Title";

		public const string SiteDescription = "Description";

		public const string ReturnUrl = "ReturnUrl";

		public const string SiteUrl = "SiteUrl";

		public const string ListingTitle = "ListingTitle";

		public const string ListingUrl = "ListingUrl";

		public const string ListingDescription = "ListingDescription";

		public const string ListTitle = "ListTitle";

		public const string ListViewUrl = "ListViewUrl";

		public const string ListDescription = "ListDescription";

		public const string ListParseUrl = "pu";

		public const string BaseType = "BaseType";

		public const string IconUrl = "IconUrl";

		public const string ServerTemplate = "ServerTemplate";

		public const string ErrorText = "ErrorText";

		public const string LastModified = "LastMod";

		public const string SearchString = "SearchString";

		public const string ProxyCmd = "ProxyCmd";

		public const string Operation = "op";

		public const string Page = "Page";

		public const string ListItemID = "ID";

		public const string CreateBlog = "Blog";

		public const string MySiteView = "MySiteView";

		public const string ApplicationId = "ApplicationID";

		public const string ProfileType = "ProfileType";

		public const string ProfileSubtype = "ProfileSubtypeType";

		public const string ProfileSettingQuery = "Section";

		public const string LinksType = "LinksType";

		public const string CreateQuickLinkOnPageLoad = "CreateQuickLinkOnPageLoad";

		public const string NewsFeedPreferences = "NewsFeedPreferences";

		public const string Keywords = "Keywords";

		public const string Interests = "Interests";

		public const string ServerId = "ServerId";

		public const string ProfileSynchronizationServiceInstanceId = "ProfileSynchronizationServiceInstanceId";

		public const string FollowedContent = "FollowedContent";

		public const string FollowedContent_ItemLink = "ItemLink";

		public const string FollowedContent_LibraryLink = "LibraryLink";

		public const string FollowedContent_SiteId = "SiteId";

		public const string FollowedContent_WebId = "WebId";

		public const string FollowedContent_ListId = "ListId";

		public const string FollowedContent_ItemId = "ItemId";

		public const string MySiteRedirect = "MySiteRedirect";

		public const string HybridProfile_Sid = "Sid";

		public const string HybridProfile_UserPrincipalName = "UPN";

		public const string HybridProfile_Email = "Email";

		public const string HybridProfile_SipAddress = "SipAddress";

		public const string HybridProfile_SourceVersion = "SourceVersion";

		public const string NoRedirect = "NoRedirect";
	}

	public class QueryStringValues
	{
		public class Mode
		{
			public const string Edit = "Edit";

			public const string View = "View";
		}

		public class ProfileType
		{
			public const string User = "User";

			[Obsolete("This field is no longer supported.")]
			public const string Organization = "Organization";
		}

		public class NoRedirect
		{
			public const string Yes = "Yes";
		}

		public class HybridProfileSourceVersion
		{
			public const string SP15 = "SP15";

			public const string SP16 = "SP16";
		}
	}

	public class HttpContextItems
	{
		public const string HiddenDataAccessObject = "HiddenDataAccessObject";

		public const string IsRenderingDesignTime = "IsRenderingDesignTime";
	}

	public class InputFormCssClassNames
	{
		public const string NarrowTextField = "ms-input";

		public const string WideTextField = "ms-long";

		public const string DropDownList = "ms-long";

		public const string ListBox = "ms-long";

		public const string InputFormButtonAtBottom = "";
	}

	public class JScript
	{
		public const string HrefPlaceHolder = "#";
	}

	public class JScriptOnClickHandlers
	{
		public const string HelpLinkOnClick = "window.open('{0}','STSHELP','scrollbars=yes,resizable=yes,fullscreen=no,channelmode=no,status=no,toolbar=no,menubar=no,location=no,directories=no,width=200,height=571')";
	}

	public class IndexScopes
	{
		public const string DefaultIndex = "$$$default$$$";
	}

	public class DefaultIconSize
	{
		public const string SmallIcon = "16px";

		public const string LargeIcon = "32px";
	}

	public class CookieKeys
	{
		public const string LastVisitedSitePage = "SPSLastVisitedSitePage";

		public const string LastVisitedCatID = "SPSLastVisitedCatID";
	}

	public class ProxyCommand
	{
		public const string RenderOneCategory = "OneCat";

		public const string RenderOneCategoryAsXml = "OneCatAsXml";

		public const string RenderActionMenu = "ActionMenu";
	}

	public class RegexStringValidation
	{
		public const string InvalidUserNameChars = "/\\\\:\\[\\]|<>+=;,?*\"@";

		public const string InvalidDomainNameChars = "/\\\\:\\[\\]|<>+=;,?*\"@()~!#$%\\^&";

		public const string InvalidNTUserNameChars = "/\\\\:\\[\\]|<>+=;,?*\"@\\s";

		public const string InvalidPortalDisplayNameChars = "<>";

		public const string InvalidPortalNameChars = "\\\\/:*?\"<>|";

		public const string ValidServerNameChars = "-a-zA-Z0-9_";

		public const string EmailPattern = "\r\n\t\t\t\t\t#start of string\r\n\t\t\t\t\t^\r\n\t\t\t\t\t#email must be in <username>@<server>.<domain> or <username>@<server> form\r\n\t\t\t\t\t(\r\n\t\t\t\t\t\t#<username>@<server>.<domain> form\r\n\t\t\t\t\t\t((?<username>[^@]+)@(?<server>[^.@]+)\\.(?<domain>[^@]+))\r\n\t\t\t\t\t\t#or\r\n\t\t\t\t\t\t|\r\n\t\t\t\t\t\t#<username>@<server> form\r\n\t\t\t\t\t\t((?<username>[^@]+)@(?<server>[^.@]+))\r\n\t\t\t\t\t)\r\n\t\t\t\t\t#end of string\r\n\t\t\t\t\t$";

		public const string NtDomainNameUserNamePattern = "\r\n\t\t\t\t\t#start of string\r\n\t\t\t\t\t^\r\n\t\t\t\t\t#must be in <domain>\\<username> form\r\n\t\t\t\t\t(?<domain>[^\\\\]+)\\\\(?<username>[^\\\\]+)\r\n\t\t\t\t\t#end of string\r\n\t\t\t\t\t$";

		public const string SQLServerNamePattern = "\r\n\t\t\t\t\t#start of string\r\n\t\t\t\t\t^\r\n\t\t\t\t\t#must be in <server>\\<sqlinstance> or <server> form\r\n\t\t\t\t\t(\r\n\t\t\t\t\t\t#<server>\\<sqlinstance> form\r\n\t\t\t\t\t\t((?<server>[^\\\\]+)\\\\(?<sqlinstance>[^\\\\]+))\r\n\t\t\t\t\t\t#or \r\n\t\t\t\t\t\t|\r\n\t\t\t\t\t\t# <server> form\r\n\t\t\t\t\t\t(?<server>[^\\\\]+)\r\n\t\t\t\t\t)\r\n\t\t\t\t\t#end of string\r\n\t\t\t\t\t$";

		public const string UrlMappingNamePattern = "\r\n\t\t\t\t\t(\r\n\t\t\t\t\t\t#non-space characters followed by spaces\r\n\t\t\t\t\t\t(?<server>\\S+)\\s+\r\n\t\t\t\t\t\t#or\r\n\t\t\t\t\t\t|\r\n\t\t\t\t\t\t#non-sapce characters followed by end of string\r\n\t\t\t\t\t\t(?<server>\\S+)$\r\n\t\t\t\t\t)";
	}

	public class PortalTemplates
	{
		public const string SPS = "SPS";

		public const string SPSPERS = "SPSPERS";

		public const string SPSMSITE = "SPSMSITE";

		public const string SPSTOC = "SPSTOC";

		public const string SPSTOPIC = "SPSTOPIC";

		public const string SPSNEWS = "SPSNEWS";

		public const string SPSNHOME = "SPSNHOME";

		public const string SPSSITES = "SPSSITES";

		public const string SPSBWEB = "SPSBWEB";

		public const string SPSCOMMU = "SPSCOMMU";

		public const string SPSInheritParent = "SPSInheritParent";

		public const string SPSMSITEHOST = "SPSMSITEHOST";
	}

	private Strings()
	{
	}

	public static string Truncate(string strOrg, int nLength)
	{
		if (strOrg == null)
		{
			return strOrg;
		}
		if (strOrg.Length > nLength)
		{
			strOrg = strOrg.Substring(0, nLength);
		}
		return strOrg;
	}
}
