using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Configuration;
using System.Web.Mobile;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.MobileControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Utilities;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SPMobileUtility
{
	public const string MobileContextHttpHanderPrefix = "HttpHandlerSPMobileContext";

	public const string MobileErrorHttpHander = "HttpHandlerSPMobileErrorText";

	public const string MobileAppRootDirectoryName = "mobile_applicationrootdirectory";

	public const string MobilePaginationWeightName = "mobile_paginationweight";

	public const string SPMobileCookieName = "mobile";

	public const string MobileRedirectId = "F41CC668-37E5-4743-B4A8-74D1DB3FD8A4";

	public const string Redirect303Key = "requires303Redirect";

	public const string DBCSQueryStringEncodingKey = "preferredDBCSQueryStringEncoding";

	internal const string ViewportMetaTagKey = "requiresViewportMetaTag";

	internal const string SupportsFileUpload = "supportsFileUploadForSharePointMobile";

	internal const string SupportsTouchScreen = "supportsTouchScreen";

	internal const string ResponseCacheDisabledKey = "responseCacheDisabled";

	internal const string TelephoneNumberDetectionDisabledKey = "telephoneNumberDetectionDisabled";

	internal const string RedirectionHandling = "requiresPostRedirectionHandling";

	internal const string RedirectQueryStringVariable = "__redir";

	internal const string RedirectQueryStringValue = "1";

	internal const string PageFirstRowString = "PageFirstRow";

	internal const int ListPaginationValue = 20;

	public const string ListIdUrlKey = "List";

	public const string ViewIdUrlKey = "View";

	public const string ItemIdUrlKey = "ID";

	internal const string ViewModeUrlKey = "ViewMode";

	internal const string MobileUrlKey = "Mobile";

	internal const string DocumentUrlKey = "Doc";

	internal const string FilterFieldUrlKey = "FilterField";

	internal const string FilterValueUrlKey = "FilterValue";

	internal const string ParentIdUrlKey = "ParentId";

	internal const string CurrentPageUrlKey = "CurrentPage";

	public const string TitleSuffixName = "Title";

	public const string ContentsSuffixName = "Contents";

	public const string NavigationSuffixName = "Navigation";

	public const string RedirectSuffixName = "Redirect";

	internal const string PeoplePickerFormId = "__Mobile_PeoplePickerForm";

	internal const string StandardFormId = "__Mobile_StandardForm";

	internal const string PeopleSearchInputPaneId = "__Mobile_PeopleSearchInput";

	internal const string PeopleSearchOutputPaneId = "__Mobile_PeopleSearchOutput";

	internal const string FileUploadControlId = "__Mobile_FileUpload";

	internal const string PeopleOnlyFieldKey = "IsPeopleOnlyField";

	internal const string TargetControlIdKey = "TargetControlId";

	internal const string SelectionGroupKey = "SelectionGroup";

	internal const string PeopleSearchResultKey = "PeopleSearchResult";

	internal const string SelectedUserFieldValueKey = "PickedUpUserValue";

	internal const string FolderImg = "mblviewfolder.gif";

	internal const string BulletImg = "mbllistbullet.gif";

	public const string DefaultFileName = "default.aspx";

	public const string HomePageFileName = "mbllists.aspx";

	public const string ViewFileName = "view.aspx";

	public const string NewFormFileName = "newform.aspx";

	public const string EditFormFileName = "editform.aspx";

	public const string DispFormFileName = "dispform.aspx";

	public const string ErrorPageFileName = "mblerror.aspx";

	public const string DeletePageFileName = "delete.aspx";

	public const string LoginPageFileName = "mbllogin.aspx";

	public const string AdvLogOnPageFileName = "authn_form.aspx";

	public const string MultiLogOnFileName = "mblmultilogin.aspx";

	public const string AdvMultiLogOnPageFileName = "authn_dispatch.aspx";

	public const string LogoutPageFileName = "mbllogout.aspx";

	public const string AdvLogOffPageFileName = "authn_signout.aspx";

	internal const string AccessDeniedFileName = "mbldenied.aspx";

	internal const string AdvAccessDeniedFileName = "authn_denied.aspx";

	internal const string ViewFilterFileName = "viewfilter.aspx";

	internal const string UploadPageFileName = "upload.aspx";

	internal const string NotificationPageFileName = "mblnotification.aspx";

	public const string EventDateFieldName = "EventDate";

	public const string EndDateFieldName = "EndDate";

	public const string RecurrenceFieldName = "fRecurrence";

	public const string AllDayEventFieldName = "fAllDayEvent";

	public const string EventTypeName = "EventType";

	public const string ParentIdFieldName = "MasterSeriesItemID";

	internal const string ThumbnailUrlFieldName = "EncodedAbsThumbnailUrl";

	public const string UrlPrefix = "http://";

	[Obsolete("Use SPUtility.ContextLayoutsFolder")]
	public const string LayoutsDirectoryName = "_layouts";

	public const string DefaultStringName = "Default";

	public const string AccessKeyAttrName = "AccessKey";

	public const string InvalidValueString = "#VALUE!";

	public const string OpenwaveId = "Phone.com";

	public const string DocomoId = "i-mode";

	public const string NokiaId = "Nokia";

	public const string JphoneId = "J-Phone";

	public const string OperaId = "Opera";

	public const string HtmlId = "html32";

	public const string ChtmlId = "chtml10";

	public const string XhtmlId = "xhtml-mp";

	public const string WmlId = "wml11";

	internal const string MissingLinkClassName = "ms-missinglink";

	internal const string CheckMobileRedirKey = "NU_CheckMobileRedir";

	private const string MarkupNoBreakSpace = "&nbsp;";

	private const string UnicodeNoBreakSpace = "\u00a0";

	private const string zeroWidthSpace = "\u200b";

	public const string SPMobileByPassKey = "mbypass";

	private static readonly Regex IOSVersionRegex = new Regex("CPU OS (\\d+)");

	internal static List<string> WikiLinkClasses = new List<string> { "ms-wikilink", "ms-missinglink" };

	private static readonly string[] MobileClientUserAgentIdentifiers = new string[4] { "OfficeMobile", "Office Mobile", "Office Mobile Web Access", "iOS My Office" };

	private static readonly string[] MobileDeviceUserAgentIdentifiers = new string[5] { "ipad", "iphone", "ipod", "andriod", "windows phone" };

	private static List<string> SupportedComputedFields = new List<string>
	{
		"LinkFilename", "LinkFilenameNoMenu", "NameOrTitle", "URLwMenu", "LinkTitle", "LinkTitleNoMenu", "LinkCheckedOutTitle", "LinkDiscussionTitle", "BodyAndMore", "PersonViewMinimal",
		"RefTitle", "RefDetail"
	};

	private static string CurrentPageQueryRegexString = "[?&]CurrentPage=([0-9]{1,})";

	private static string UnsupportedPhoneNumber = "^(([0-9]+)|([^.]*\\.[^.]*))$";

	internal static string EmailRegexString = "^([\\w-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$";

	internal static readonly Guid siteDesignerFeatureGuid = new Guid("63DE505E-E5AB-422d-909A-09609FD40CC8");

	internal static string WikiPageFileName
	{
		get
		{
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				return "mblwiki.aspx";
			}
			return "mblwikia.aspx";
		}
	}

	public static string DefaultStyleSheetTemplatePath => "~/" + SPUtility.ContextControlTemplatesFolder + "/MobileDefaultStyleSheets.ascx";

	internal static string ItemMobileRecurrentIcon => "/" + SPUtility.ContextLayoutsFolder + "/images/mblrecurrence.gif";

	internal static string ItemMobileRecurrentExceptionIcon => "/" + SPUtility.ContextLayoutsFolder + "/images/recurEx.gif";

	public static int MaximumImageSize => GetWebConfigValueAsInt("mobile_maximumimagesize_kilobyte");

	internal static string GetViewFileNameForVersion(int compatibilityLevel)
	{
		if (compatibilityLevel < 15)
		{
			return "view.aspx";
		}
		return "viewa.aspx";
	}

	internal static string GetHomePageFileNameForVersion(int compatibilityLevel)
	{
		if (compatibilityLevel < 15)
		{
			return "mbllists.aspx";
		}
		return "mbllistsa.aspx";
	}

	internal static string GetDispFormFileNameForVersion(int compatibilityLevel)
	{
		if (compatibilityLevel < 15)
		{
			return "dispform.aspx";
		}
		return "dispforma.aspx";
	}

	internal static string GetEditFormFileNameForVersion(int compatibilityLevel)
	{
		if (compatibilityLevel < 15)
		{
			return "editform.aspx";
		}
		return "editforma.aspx";
	}

	internal static string GetNewFormFileNameForVersion(int compatibilityLevel)
	{
		if (compatibilityLevel < 15)
		{
			return "newform.aspx";
		}
		return "newforma.aspx";
	}

	internal static string GetErrorPageFileNameForVersion(int compatibilityLevel)
	{
		if (compatibilityLevel < 15)
		{
			return "mblerror.aspx";
		}
		return "mblerrora.aspx";
	}

	public static bool IsViewFieldExcluded(SPField field)
	{
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		if (field.Type == SPFieldType.Attachments || field.Type == SPFieldType.CrossProjectLink || field.Type == SPFieldType.Recurrence || (field.Type == SPFieldType.Boolean && field.InternalName == "Confidential") || (field.Type == SPFieldType.Computed && !IsSupportedComputedField(field)))
		{
			return true;
		}
		return false;
	}

	internal static bool IsSupportedComputedField(SPField field)
	{
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		if (field.Type == SPFieldType.Computed)
		{
			return SupportedComputedFields.Contains(field.InternalName);
		}
		return false;
	}

	internal static bool IsValidViewForMobile(SPView view)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		SPList parentList = view.ParentList;
		if (parentList == null)
		{
			return false;
		}
		bool flag = parentList.EnableModeration && view.ModerationType != null && view.ModerationType.Length != 0;
		if (view.PersonalView || view.EditorModified || flag)
		{
			return false;
		}
		bool flag2 = parentList.BaseTemplate != SPListTemplateType.ListTemplateCatalog && parentList.BaseTemplate != SPListTemplateType.WebTemplateCatalog && parentList.BaseTemplate != SPListTemplateType.WebPartCatalog && parentList.BaseTemplate != SPListTemplateType.MasterPageCatalog && parentList.BaseTemplate != SPListTemplateType.DataConnectionLibrary && parentList.BaseTemplate != SPListTemplateType.WorkflowHistory && parentList.BaseTemplate != SPListTemplateType.DiscussionBoard;
		bool result = view.Type == "HTML" || view.Type == "RECURRENCE" || view.Type == "CALENDAR";
		if (flag2)
		{
			return result;
		}
		return false;
	}

	internal static bool SupportsMobileViewEdit(SPView view)
	{
		if (!view.ReadOnlyView)
		{
			return IsValidViewForMobile(view);
		}
		return false;
	}

	public static string GenerateInternalUrl(string url)
	{
		if (HttpContext.Current == null)
		{
			return string.Empty;
		}
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		return GenerateInternalUrl(url, contextWeb);
	}

	internal static string GenerateInternalUrl(string url, SPWeb web)
	{
		if (url == null)
		{
			throw new ArgumentNullException("url");
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		string webRelativeUrlFromUrl = web.GetWebRelativeUrlFromUrl(url, includeQueryString: false, canonicalizeUrl: false);
		return SPHttpUtility.UrlPathEncode(web.Url + '/' + webRelativeUrlFromUrl, allowHashParameter: true, encodeUnicodeCharacters: true);
	}

	internal static string UpdateQueryVariable(Uri targetUrl, string queryKey, string value)
	{
		return UpdateQueryVariable(targetUrl, new KeyValuePair<string, string>[1]
		{
			new KeyValuePair<string, string>(queryKey, value)
		});
	}

	internal static string UpdateQueryVariable(Uri targetUrl, KeyValuePair<string, string>[] queryVariables)
	{
		string text = string.Empty;
		if (!string.IsNullOrEmpty(targetUrl.Query) && targetUrl.Query.Length > 0)
		{
			text = targetUrl.Query.Substring(1);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] array = text.Split('&');
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			string[] array3 = text2.Split('=');
			if (!string.IsNullOrEmpty(array3[0]))
			{
				dictionary[array3[0]] = ((array3.Length > 1) ? array3[1] : string.Empty);
			}
		}
		for (int j = 0; j < queryVariables.Length; j++)
		{
			KeyValuePair<string, string> keyValuePair = queryVariables[j];
			dictionary[keyValuePair.Key] = keyValuePair.Value;
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			stringBuilder.Append(flag ? "?" : "&");
			flag = false;
			stringBuilder.Append(item.Key).Append("=").Append(item.Value);
		}
		return Path.GetFileName(targetUrl.LocalPath) + stringBuilder.ToString();
	}

	public static string GenerateExternalUri(Uri uri)
	{
		if (uri == null)
		{
			throw new ArgumentNullException("uri");
		}
		string empty = string.Empty;
		if (uri.IsAbsoluteUri)
		{
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			if (contextWeb == null)
			{
				ULS.SendTraceTag(963016550u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileUtility.GenerateExternalUrl: %s is null.", contextWeb);
				throw new SPException(SPResource.GetString("NoWebException"));
			}
			empty = contextWeb.GetServerRelativeUrlFromUrl(uri.AbsoluteUri, includeQueryString: true, canonicalizeUrl: false);
		}
		else
		{
			empty = uri.OriginalString;
		}
		return GenerateExternalUrl(empty);
	}

	internal static string GenerateExternalUrl(string url)
	{
		SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(HttpContext.Current);
		if (null == contextWebApplication)
		{
			return string.Empty;
		}
		return GenerateExternalUrl(url, contextWebApplication);
	}

	internal static string GenerateExternalUrl(string url, SPWebApplication webApplication)
	{
		if (url == null)
		{
			throw new ArgumentNullException("url");
		}
		if (!IsExternalUrlZoneDefined(webApplication) || null == webApplication.AlternateUrls)
		{
			return string.Empty;
		}
		SPAlternateUrl responseUrl = webApplication.AlternateUrls.GetResponseUrl(webApplication.ExternalUrlZone.Value, withFallback: true);
		if (responseUrl == null)
		{
			ULS.SendTraceTag(963016551u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileUtility.GenerateExternalUrl: %s is null.", responseUrl);
			throw new SPException(SPResource.GetString("AlternateUrlForCrossFirewallAccessNotDefined"));
		}
		return SPHttpUtility.UrlPathEncode(responseUrl.IncomingUrl + url, allowHashParameter: true, encodeUnicodeCharacters: true);
	}

	internal static bool IsExternalUrlZoneDefined(SPWebApplication webApplication)
	{
		if (null == webApplication)
		{
			throw new ArgumentNullException("webApplication");
		}
		return webApplication.ExternalUrlZone.HasValue;
	}

	internal static int GetRowLimit(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		return GetMobileConfigValueAsInt(web, "mobile_viewitemnumberlimit");
	}

	[Obsolete("Use SPMobileUtility.GetAppRootDirName() instead.")]
	public static string GetAppRootDirName(SPWeb web)
	{
		string key = "mobile_applicationrootdirectory";
		string text = GetMobileConfigValue(web, key);
		if (string.IsNullOrEmpty(text))
		{
			text = SPUtility.GetLayoutsFolder(web.Site) + "/mobile/";
		}
		return text;
	}

	public static string GetAppRootDirName()
	{
		string key = "mobile_applicationrootdirectory";
		string text = GetWebConfigValue(key);
		if (string.IsNullOrEmpty(text))
		{
			text = SPUtility.ContextLayoutsFolder + "/mobile/";
		}
		return text;
	}

	public static string GetApplicationPath()
	{
		SPContext context = SPContext.GetContext(HttpContext.Current);
		return GetApplicationPath(context.Web);
	}

	public static string GetApplicationPath(SPWeb web)
	{
		if (web == null)
		{
			return string.Empty;
		}
		return web.Url + "/" + GetAppRootDirName();
	}

	public static string GetShortApplicationPath()
	{
		SPContext context = SPContext.GetContext(HttpContext.Current);
		return GetShortApplicationPath(context.Web);
	}

	public static string GetShortApplicationPath(SPWeb web)
	{
		if (web != null)
		{
			Guid featureId = new Guid("F41CC668-37E5-4743-B4A8-74D1DB3FD8A4");
			if (web.Features != null && web.Features[featureId] != null)
			{
				return SPHttpUtility.UrlPathEncode(web.Url + "/m/", allowHashParameter: true, encodeUnicodeCharacters: true);
			}
		}
		return null;
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal static string GetControlIdFromHiddenVariables(MobilePage mobilePage)
	{
		if (mobilePage == null)
		{
			throw new ArgumentNullException("mobilePage");
		}
		return mobilePage.HiddenVariables["TargetControlId"] as string;
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal static string GetPickedUpUserValue(MobilePage mobilePage)
	{
		if (mobilePage == null)
		{
			throw new ArgumentNullException("mobilePage");
		}
		string key = "PickedUpUserValue";
		return mobilePage.HiddenVariables[key] as string;
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal static void InsertAsFirstListItem(Microsoft.SharePoint.MobileControls.SPMobileSelectionList list, string itemText, string itemValue, int itemTextLimit)
	{
		MobileListItem mobileListItem = new MobileListItem();
		mobileListItem.Text = GetEllipsisString(itemText, itemTextLimit);
		mobileListItem.Value = itemValue;
		MobileListItem mobileListItem2 = mobileListItem;
		if (list.Items.Contains(mobileListItem2))
		{
			list.Items.Remove(mobileListItem2);
		}
		mobileListItem2.Selected = true;
		list.Items.Insert(0, mobileListItem2);
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal static void InsertAsFirstUserItem(Microsoft.SharePoint.MobileControls.SPMobileSelectionList list, string userFieldValue, int itemTextLimit)
	{
		string text = ExtractUserName(userFieldValue);
		if (!string.IsNullOrEmpty(text))
		{
			InsertAsFirstListItem(list, text, userFieldValue, itemTextLimit);
		}
	}

	internal static string ExtractUserName(string userFieldValue)
	{
		if (!string.IsNullOrEmpty(userFieldValue))
		{
			string text = ";#";
			StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries;
			string[] array = userFieldValue.Split(new string[1] { text }, options);
			if (array.Length == 2)
			{
				return array[1];
			}
		}
		return string.Empty;
	}

	internal static Control FindFieldControl(string id, ControlCollection roots)
	{
		Control control = null;
		foreach (Control root in roots)
		{
			if (root.Controls != null && root.Controls.Count > 0)
			{
				control = FindFieldControl(id, root);
				if (control != null)
				{
					break;
				}
			}
		}
		return control;
	}

	internal static Control FindFieldControl(string id, Control parent)
	{
		if (string.IsNullOrEmpty(id) || parent == null)
		{
			return null;
		}
		Control control = null;
		foreach (Control control2 in parent.Controls)
		{
			if (control2.ID != null && control2.ID.StartsWith(id, StringComparison.OrdinalIgnoreCase))
			{
				control = control2;
				break;
			}
			if (control2.Controls != null && control2.Controls.Count > 0)
			{
				control = FindFieldControl(id, control2);
				if (control != null)
				{
					break;
				}
			}
		}
		return control;
	}

	internal static Control FindControl(string id, Control parent)
	{
		if (string.IsNullOrEmpty(id) || parent == null)
		{
			return null;
		}
		Control control = null;
		foreach (Control control2 in parent.Controls)
		{
			if (id.Equals(control2.ID))
			{
				control = control2;
				break;
			}
			if (control2.Controls != null && control2.Controls.Count > 0)
			{
				control = FindControl(id, control2);
				if (control != null)
				{
					break;
				}
			}
		}
		return control;
	}

	[Obsolete("Use SPList.MobileDefaultView instead.")]
	public static SPView GetMobileDefaultView(SPList list)
	{
		if (list == null)
		{
			return null;
		}
		SPView result = null;
		foreach (SPView lightweightView in list.LightweightViews)
		{
			if (lightweightView.MobileDefaultView)
			{
				result = lightweightView;
				break;
			}
		}
		return result;
	}

	public static bool IsViewExcluded(SPView view, SPContext context)
	{
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		SPList parentList = view.ParentList;
		if (parentList == null || view.Hidden || !view.MobileView || string.IsNullOrEmpty(view.Title))
		{
			return true;
		}
		if (parentList.ContentTypesEnabled)
		{
			SPContentTypeId contentTypeId = view.ContentTypeId;
			if (contentTypeId.Equals(SPBuiltInContentTypeId.System))
			{
				return false;
			}
			if (contentTypeId.Equals(SPBuiltInContentTypeId.RootOfList))
			{
				return context.MobileContext.IsInSubFolder;
			}
			return !contentTypeId.Equals(context.ViewContext.FolderContentTypeId);
		}
		return false;
	}

	[Obsolete("Do not use this method since it is deprecated.")]
	public static SPView GetFirstMobileView(SPList list)
	{
		if (list == null)
		{
			return null;
		}
		SPView result = null;
		foreach (SPView lightweightView in list.LightweightViews)
		{
			if (lightweightView.MobileView)
			{
				result = lightweightView;
				break;
			}
		}
		return result;
	}

	[Obsolete("Use SPMobileUtility.GetMobileViewFromList instead.")]
	public static SPView GetValidMobileView(SPList list)
	{
		if (list == null)
		{
			return null;
		}
		SPView sPView = GetMobileDefaultView(list);
		if (sPView == null)
		{
			sPView = GetFirstMobileView(list);
		}
		return sPView;
	}

	public static SPView GetMobileViewFromList(SPList list)
	{
		return GetMobileViewFromList(list, SPContext.Current);
	}

	public static SPView GetMobileViewFromList(SPList list, SPContext context)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (list.ContentTypesEnabled)
		{
			SPContentTypeId folderContentTypeId = context.ViewContext.FolderContentTypeId;
			return list.LightweightViews.GetMobileDefaultViewForContentType(folderContentTypeId);
		}
		SPView mobileDefaultView = list.MobileDefaultView;
		if (mobileDefaultView == null)
		{
			return null;
		}
		if (!IsViewExcluded(mobileDefaultView, context))
		{
			return mobileDefaultView;
		}
		return GetFirstValidMobileView(list, context);
	}

	private static SPView GetFirstValidMobileView(SPList list, SPContext context)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		foreach (SPView lightweightView in list.LightweightViews)
		{
			if (!IsViewExcluded(lightweightView, context))
			{
				return lightweightView;
			}
		}
		return null;
	}

	public static string GetViewUrl(SPList list)
	{
		SPView mobileViewFromList = GetMobileViewFromList(list, SPContext.Current);
		if (mobileViewFromList != null)
		{
			return GetViewUrl(list, mobileViewFromList);
		}
		return string.Empty;
	}

	public static string GetViewUrl(SPList list, SPView view)
	{
		SPContext context = SPContext.GetContext(HttpContext.Current);
		return GetViewUrl(list, view, context, null);
	}

	public static string GetViewUrl(SPList list, SPView view, SPFolder folder)
	{
		SPContext context = SPContext.GetContext(HttpContext.Current);
		return GetViewUrl(list, view, context, folder);
	}

	public static string GetViewUrl(SPList list, SPView view, SPContext context, SPFolder folder)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		string text = GetMobileViewPageUrl(list, view, context.Web);
		SPFolder sPFolder = folder;
		if (sPFolder == null && context != null && context.MobileContext != null)
		{
			sPFolder = context.MobileContext.CurrentFolder;
		}
		if (sPFolder != null && ((context != null) & (context.MobileContext != null)))
		{
			string rootFolderUrl = context.MobileContext.RootFolderUrl;
			if (!string.IsNullOrEmpty(rootFolderUrl) && !SPUtility.StsEndsWith(rootFolderUrl, sPFolder.Url))
			{
				text = AppendRootFolderQueryString(text, sPFolder.ServerRelativeUrl);
			}
		}
		return text;
	}

	internal static List<ISPCalendarItem> GetCalendarItem(SPView view, string strDate, string strUserId)
	{
		DefaultCalendarListAccessor defaultCalendarListAccessor = new DefaultCalendarListAccessor(view);
		Dictionary<string, string> entityParameter = CalendarListAccessor.GetEntityParameter(view.ParentList, strUserId);
		IEnumerable<ISPCalendarItem> collection = defaultCalendarListAccessor.Retrieve(strDate, "day", entityParameter);
		return new List<ISPCalendarItem>(collection);
	}

	internal static ExpandedCalendarItem CreateExpandedCalendarItem(ISPCalendarItem calendarItem)
	{
		ExpandedCalendarItem expandedCalendarItem = new ExpandedCalendarItem();
		expandedCalendarItem["Id"] = calendarItem.ItemID;
		expandedCalendarItem["EventDate"] = calendarItem.StartDate;
		expandedCalendarItem["EndDate"] = calendarItem.EndDate;
		expandedCalendarItem["Title"] = calendarItem.Title;
		expandedCalendarItem["Location"] = calendarItem.Location;
		expandedCalendarItem["fAllDayEvent"] = calendarItem.IsAllDayEvent;
		expandedCalendarItem["fRecurrence"] = calendarItem.IsRecurrence;
		expandedCalendarItem["fRecurrenceException"] = calendarItem.IsRecurrenceException;
		return expandedCalendarItem;
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal static void AddDefaultSeparator(ControlCollection controls)
	{
		if (controls == null)
		{
			throw new ArgumentNullException("controls");
		}
		if (controls.Count > 0)
		{
			ITemplate templateByName = SPControlTemplateManager.GetTemplateByName("MobileDefaultSeparator");
			Microsoft.SharePoint.MobileControls.SPMobileControlContainer sPMobileControlContainer = new Microsoft.SharePoint.MobileControls.SPMobileControlContainer();
			templateByName.InstantiateIn(sPMobileControlContainer);
			controls.Add(sPMobileControlContainer);
		}
	}

	internal static string GetPageUrl(string pageFileName, SPWeb web)
	{
		if (string.IsNullOrEmpty(pageFileName) || web == null)
		{
			return string.Empty;
		}
		string urlToEncode = GetApplicationPath(web) + pageFileName;
		return SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter: true, encodeUnicodeCharacters: true);
	}

	internal static string GetUrlWithListId(string pageFileName, SPList list)
	{
		if (string.IsNullOrEmpty(pageFileName) || list == null)
		{
			return string.Empty;
		}
		string pageUrl = GetPageUrl(pageFileName, list.ParentWeb);
		return AppendListQueryString(pageUrl, list.ID);
	}

	internal static string AppendListItemId(string url, SPListItem item, SPContext context)
	{
		string itemId = GetItemId(item, context);
		return AppendItemQueryString(url, itemId);
	}

	internal static string AppendViewModeQueryString(string url, Microsoft.SharePoint.MobileControls.SPMobilePageViewMode pageViewMode)
	{
		string key = "ViewMode";
		string keyValue = pageViewMode.ToString();
		return AppendQueryString(url, key, keyValue);
	}

	public static string GetFormUrl(PAGETYPE pagetype)
	{
		SPContext context = SPContext.GetContext(HttpContext.Current);
		return GetFormUrl(context, pagetype);
	}

	public static string GetFormUrl(SPContext context, PAGETYPE pagetype)
	{
		if (context != null && context.MobileContext != null)
		{
			SPView view = context.MobileContext.View;
			SPItem item = ((pagetype == PAGETYPE.PAGE_EDITFORM || pagetype == PAGETYPE.PAGE_DISPLAYFORM) ? context.Item : null);
			return GetFormUrl(view, null, item, context, pagetype);
		}
		return string.Empty;
	}

	public static string GetFormUrl(SPView view, SPItem item, SPContext context, PAGETYPE pagetype)
	{
		return GetFormUrl(view, null, item, context, pagetype);
	}

	public static string GetFormUrl(SPView view, SPList list, SPItem item, SPContext context, PAGETYPE pagetype)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		list = list ?? view.ParentList;
		SPContentType contentType = list.ContentTypes[0];
		if (item is SPListItem { ContentType: not null } sPListItem)
		{
			contentType = sPListItem.ContentType;
		}
		string empty = string.Empty;
		string serverRelativeFormPath = GetServerRelativeFormPath(contentType, pagetype, context.Web);
		if (string.IsNullOrEmpty(serverRelativeFormPath))
		{
			return string.Empty;
		}
		empty = context.Site.MakeFullUrl(serverRelativeFormPath);
		empty = SPHttpUtility.UrlPathEncode(empty, allowHashParameter: true, encodeUnicodeCharacters: true);
		empty = AppendListQueryString(empty, list.ID);
		if (view != null)
		{
			empty = AppendViewQueryString(empty, view.ID);
		}
		SPFolder currentFolder = context.MobileContext.CurrentFolder;
		if (context.MobileContext.IsInSubFolder && currentFolder != null)
		{
			empty = AppendRootFolderQueryString(empty, currentFolder.ServerRelativeUrl);
		}
		if (pagetype == PAGETYPE.PAGE_EDITFORM || pagetype == PAGETYPE.PAGE_DISPLAYFORM)
		{
			string itemId = GetItemId(item, context);
			empty = AppendItemQueryString(empty, itemId);
		}
		return empty;
	}

	internal static string GetFullFormPath(SPContentType contentType, PAGETYPE pagetype, SPWeb web)
	{
		string serverRelativeFormPath = GetServerRelativeFormPath(contentType, pagetype, web);
		if (string.IsNullOrEmpty(serverRelativeFormPath))
		{
			return string.Empty;
		}
		return SPHttpUtility.UrlPathEncode(web.Site.MakeFullUrl(serverRelativeFormPath), allowHashParameter: true, encodeUnicodeCharacters: true);
	}

	internal static string GetServerRelativeFormPath(SPContentType contentType, PAGETYPE pagetype, SPWeb web)
	{
		if (contentType == null)
		{
			throw new ArgumentNullException("contentType");
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		string result = string.Empty;
		switch (pagetype)
		{
		case PAGETYPE.PAGE_NEWFORM:
			result = contentType.MobileNewFormUrl;
			result = ((!string.IsNullOrEmpty(result)) ? contentType.Web.GetServerRelativeUrlFromUrl(result) : contentType.ParentList.MobileDefaultNewFormUrl);
			break;
		case PAGETYPE.PAGE_EDITFORM:
			result = contentType.MobileEditFormUrl;
			result = ((!string.IsNullOrEmpty(result)) ? contentType.Web.GetServerRelativeUrlFromUrl(result) : contentType.ParentList.MobileDefaultEditFormUrl);
			break;
		case PAGETYPE.PAGE_DISPLAYFORM:
			result = contentType.MobileDisplayFormUrl;
			result = ((!string.IsNullOrEmpty(result)) ? contentType.Web.GetServerRelativeUrlFromUrl(result) : contentType.ParentList.MobileDefaultDisplayFormUrl);
			break;
		}
		return result;
	}

	internal static bool NeedRecurrenceId(SPItem item, SPContext context)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.List == null || context.List.BaseTemplate != SPListTemplateType.Events)
		{
			return false;
		}
		if (IsExceptionItem(item))
		{
			return false;
		}
		bool flag = false;
		if (context.ViewContext != null && context.ViewContext.View != null)
		{
			flag = context.ViewContext.View.RecurrenceRowset;
		}
		string fieldName = "fRecurrence";
		bool booleanFieldValue = GetBooleanFieldValue(item, fieldName);
		string fieldName2 = "MasterSeriesItemID";
		bool flag2 = IsValidField(item, fieldName2);
		if (flag && booleanFieldValue)
		{
			return !flag2;
		}
		return false;
	}

	internal static bool IsExceptionItem(SPItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		string fieldName = "MasterSeriesItemID";
		bool flag = IsValidField(item, fieldName);
		bool flag2 = IsValidField(item, "EventType");
		if (flag && flag2)
		{
			if (4 != (int)item["EventType"])
			{
				return 3 == (int)item["EventType"];
			}
			return true;
		}
		return false;
	}

	internal static string GenerateRecurrenceId(string itemId, DateTime dt, SPTimeZone timeZone, bool allDay)
	{
		if (string.IsNullOrEmpty(itemId) || timeZone == null)
		{
			return string.Empty;
		}
		DateTime dtValue = dt;
		if (!allDay)
		{
			dtValue = timeZone.LocalTimeToUTC(dt);
		}
		string text = SPUtility.CreateISO8601DateTimeFromSystemDateTime(dtValue);
		return itemId + ".0." + text;
	}

	internal static SPRecurrenceEventType GetRecurrenceEventType(SPItem item)
	{
		string fieldName = "EventType";
		if (IsValidField(item, fieldName))
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			return (SPRecurrenceEventType)Convert.ToInt32(item[fieldName], invariantCulture);
		}
		return SPRecurrenceEventType.Event_None;
	}

	public static bool IsValidField(SPItem item, string fieldName)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (fieldName == null)
		{
			throw new ArgumentNullException("fieldName");
		}
		try
		{
			return item[fieldName] != null;
		}
		catch (ArgumentException)
		{
		}
		return false;
	}

	public static bool IsValidTemplateName(string templateName)
	{
		if (!string.IsNullOrEmpty(templateName) && SPControlTemplateManager.GetTemplateByName(templateName) != null)
		{
			return true;
		}
		return false;
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal static void InstantiateSeparatorTemplate(string templateName, ControlCollection controls, bool weightless)
	{
		if (controls == null)
		{
			throw new ArgumentNullException("controls");
		}
		ITemplate template = ((!string.IsNullOrEmpty(templateName)) ? SPControlTemplateManager.GetTemplateByName(templateName) : null);
		if (template != null)
		{
			Microsoft.SharePoint.MobileControls.SPMobileControlContainer sPMobileControlContainer = new Microsoft.SharePoint.MobileControls.SPMobileControlContainer();
			sPMobileControlContainer.Weightless = weightless;
			Microsoft.SharePoint.MobileControls.SPMobileControlContainer sPMobileControlContainer2 = sPMobileControlContainer;
			template.InstantiateIn(sPMobileControlContainer2);
			controls.Add(sPMobileControlContainer2);
		}
	}

	internal static void InstantiateSeparatorTemplateAdv(string templateName, ControlCollection controls)
	{
		if (controls == null)
		{
			throw new ArgumentNullException("controls");
		}
		ITemplate template = ((!string.IsNullOrEmpty(templateName)) ? SPControlTemplateManager.GetTemplateByName(templateName) : null);
		if (template != null)
		{
			Microsoft.SharePoint.Mobile.WebControls.SPMobileControlContainer sPMobileControlContainer = new Microsoft.SharePoint.Mobile.WebControls.SPMobileControlContainer();
			template.InstantiateIn(sPMobileControlContainer);
			controls.Add(sPMobileControlContainer);
		}
	}

	public static bool GetBooleanFieldValue(SPItem item, string fieldName)
	{
		if (IsValidField(item, fieldName))
		{
			bool result = false;
			object obj = item[fieldName];
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string value = Convert.ToString(obj, invariantCulture);
			if (bool.TryParse(value, out result))
			{
				return result;
			}
		}
		return false;
	}

	internal static IList<SPList> GetLists(SPWeb web, SPListTemplateType listType, int count)
	{
		int num = 0;
		List<SPList> list = null;
		if (web != null && count > 0)
		{
			list = new List<SPList>();
			foreach (SPList list2 in web.Lists)
			{
				if (num < count)
				{
					if (list2.BaseTemplate == listType)
					{
						list.Add(list2);
						num++;
					}
					continue;
				}
				break;
			}
		}
		return list;
	}

	internal static SPList GetList(SPWeb web, SPListTemplateType listType)
	{
		IList<SPList> lists = GetLists(web, listType, 1);
		if (lists != null && lists.Count > 0)
		{
			return lists[0];
		}
		return null;
	}

	internal static SPList GetListFromCache(SPMobileContext context, SPListTemplateType listType)
	{
		SPListCollection cachedListCollection = GetCachedListCollection(context);
		if (cachedListCollection != null)
		{
			foreach (SPList item in cachedListCollection)
			{
				if (item.BaseTemplate == listType)
				{
					return item;
				}
			}
		}
		return null;
	}

	private static SPListCollection GetCachedListCollection(SPMobileContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return context.CachedListCollection;
	}

	internal static string GetBdcIdentity(SPItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return Convert.ToString(item["BdcIdentity"], CultureInfo.InvariantCulture);
	}

	public static string GetItemId(SPItem item, SPContext context)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (item is SPListItem sPListItem && sPListItem.ParentList.HasExternalDataSource)
		{
			return GetBdcIdentity(item);
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string text = Convert.ToString(item.ID, invariantCulture);
		if (NeedRecurrenceId(item, context) && context.RegionalSettings != null)
		{
			object value = item["EventDate"];
			DateTime dt = Convert.ToDateTime(value, invariantCulture);
			string fieldName = "fAllDayEvent";
			bool booleanFieldValue = GetBooleanFieldValue(item, fieldName);
			SPTimeZone timeZone = context.RegionalSettings.TimeZone;
			return GenerateRecurrenceId(text, dt, timeZone, booleanFieldValue);
		}
		return text;
	}

	internal static string GetViewId()
	{
		string urlKey = "View";
		return GetUrlKeyValue(HttpContext.Current, urlKey);
	}

	internal static string GetSourceQueryString()
	{
		return GetUrlKeyValue(HttpContext.Current, "Source");
	}

	internal static Microsoft.SharePoint.MobileControls.SPMobilePageViewMode GetViewMode()
	{
		string urlKey = "ViewMode";
		string urlKeyValue = GetUrlKeyValue(HttpContext.Current, urlKey);
		if (!string.IsNullOrEmpty(urlKeyValue))
		{
			if (SPUtility.StsCompareStrings(urlKeyValue, Microsoft.SharePoint.MobileControls.SPMobilePageViewMode.Detail.ToString()))
			{
				return Microsoft.SharePoint.MobileControls.SPMobilePageViewMode.Detail;
			}
			if (SPUtility.StsCompareStrings(urlKeyValue, Microsoft.SharePoint.MobileControls.SPMobilePageViewMode.Thumbnail.ToString()))
			{
				return Microsoft.SharePoint.MobileControls.SPMobilePageViewMode.Thumbnail;
			}
		}
		return Microsoft.SharePoint.MobileControls.SPMobilePageViewMode.Simple;
	}

	internal static string GetFilterFieldQueryString()
	{
		return GetUrlKeyValue(HttpContext.Current, "FilterField");
	}

	internal static string GetFilterValueQueryString()
	{
		return GetUrlKeyValue(HttpContext.Current, "FilterValue");
	}

	internal static string GetParentIdQueryString()
	{
		return GetUrlKeyValue(HttpContext.Current, "ParentId");
	}

	internal static string GetViewIdQueryString()
	{
		return GetUrlKeyValue(HttpContext.Current, "View");
	}

	internal static int GetCurrentPageNumber()
	{
		return GetUrlKeyValueAsInt(HttpContext.Current, "CurrentPage");
	}

	public static string GetUrlKeyValue(HttpContext context, string urlKey)
	{
		if (context != null && SPRequestParameterUtility.IsNotNull(context.Request))
		{
			return SPRequestParameterUtility.GetValue<string>(context.Request, urlKey);
		}
		return string.Empty;
	}

	public static int GetUrlKeyValueAsInt(HttpContext context, string urlKey)
	{
		string urlKeyValue = GetUrlKeyValue(context, urlKey);
		if (!string.IsNullOrEmpty(urlKeyValue))
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			NumberStyles style = NumberStyles.None;
			int result = 0;
			if (int.TryParse(urlKeyValue, style, invariantCulture, out result))
			{
				return result;
			}
		}
		return -1;
	}

	public static string GetNewFormUrl()
	{
		SPContext context = SPContext.GetContext(HttpContext.Current);
		return GetNewFormUrl(context);
	}

	public static string GetNewFormUrl(SPContext context)
	{
		if (context != null && context.MobileContext != null)
		{
			return GetNewFormUrl(context.MobileContext.View, context);
		}
		return string.Empty;
	}

	public static string GetNewFormUrl(SPView view, SPContext context)
	{
		return GetFormUrl(view, null, null, context, PAGETYPE.PAGE_NEWFORM);
	}

	public static string GetEditFormUrl()
	{
		SPContext context = SPContext.GetContext(HttpContext.Current);
		return GetEditFormUrl(context);
	}

	public static string GetEditFormUrl(SPContext context)
	{
		if (context == null || context.MobileContext == null)
		{
			return string.Empty;
		}
		return GetEditFormUrl(context.MobileContext.View, context.Item, context);
	}

	public static string GetEditFormUrl(SPView view, SPItem item, SPContext context)
	{
		return GetFormUrl(view, null, item, context, PAGETYPE.PAGE_EDITFORM);
	}

	public static string GetDispFormUrl()
	{
		SPContext context = SPContext.GetContext(HttpContext.Current);
		return GetDispFormUrl(context);
	}

	public static string GetDispFormUrl(SPContext context)
	{
		if (context == null || context.MobileContext == null)
		{
			return string.Empty;
		}
		return GetDispFormUrl(context.MobileContext.View, context.Item, context);
	}

	public static string GetDispFormUrl(SPView view, SPItem item, SPContext context)
	{
		return GetFormUrl(view, null, item, context, PAGETYPE.PAGE_DISPLAYFORM);
	}

	public static string GetDispFormUrl(SPListItem listItem)
	{
		SPContext context = SPContext.GetContext(HttpContext.Current);
		return GetFormUrl(null, listItem.ParentList, listItem, context, PAGETYPE.PAGE_DISPLAYFORM);
	}

	public static string GetMobileConfigValue(SPWeb web, string key)
	{
		string text = GetWebPropertyValue(web, key);
		if (string.IsNullOrEmpty(text))
		{
			text = GetWebConfigValue(key);
		}
		return text;
	}

	public static int GetMobileConfigValueAsInt(SPWeb web, string key)
	{
		string mobileConfigValue = GetMobileConfigValue(web, key);
		NumberStyles style = NumberStyles.AllowLeadingSign;
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		int result = 0;
		if (int.TryParse(mobileConfigValue, style, invariantCulture, out result))
		{
			return result;
		}
		return 0;
	}

	public static string GetWebConfigValue(string key)
	{
		string empty = string.Empty;
		try
		{
			empty = ConfigurationManager.AppSettings[key];
			if (!string.IsNullOrEmpty(empty))
			{
				empty = empty.Trim();
			}
		}
		catch (ArgumentOutOfRangeException)
		{
			empty = string.Empty;
		}
		catch (NotSupportedException)
		{
			empty = string.Empty;
		}
		return empty;
	}

	internal static int GetWebConfigValueAsInt(string key)
	{
		string webConfigValue = GetWebConfigValue(key);
		NumberStyles style = NumberStyles.AllowLeadingSign;
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		int result = 0;
		if (int.TryParse(webConfigValue, style, invariantCulture, out result))
		{
			return result;
		}
		return 0;
	}

	public static string GetWebPropertyValue(SPWeb web, string key)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (key == null)
		{
			throw new ArgumentNullException("key");
		}
		if (web.AllProperties == null)
		{
			return string.Empty;
		}
		string text = string.Empty;
		if (web.AllProperties.ContainsKey(key))
		{
			text = web.AllProperties[key] as string;
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Trim();
			}
		}
		return text;
	}

	public static string GetEllipsisString(string source, int length)
	{
		string symbol = SPResource.GetString("MobileEllipsisSymbol");
		return GetEllipsisString(source, length, symbol);
	}

	public static string GetEllipsisString(string source, int length, string symbol)
	{
		string result = source;
		if (source != null && length > 0 && source.Length > length)
		{
			result = source.Substring(0, length) + symbol;
		}
		return result;
	}

	public static string GetErrorMessage(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		string text = context.Items["HttpHandlerSPMobileErrorText"] as string;
		return text ?? string.Empty;
	}

	public static void SetErrorMessage(HttpContext context, string message)
	{
		if (context != null)
		{
			context.Items["HttpHandlerSPMobileErrorText"] = message;
		}
	}

	public static DateOptions GetDateOptions(SPContext context, SPCalendarType calendar)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		SPRegionalSettings regionalSettings = context.RegionalSettings;
		if (regionalSettings == null)
		{
			return null;
		}
		int localeId = (int)regionalSettings.LocaleId;
		string workWeek = SPUtility.BitsToString(regionalSettings.WorkDays, 7);
		int firstDayOfWeek = (int)regionalSettings.FirstDayOfWeek;
		int adjustHijriDays = regionalSettings.AdjustHijriDays;
		if (calendar == SPCalendarType.None)
		{
			SPCalendarType calendarType = (SPCalendarType)regionalSettings.CalendarType;
		}
		SPTimeZone timeZone = regionalSettings.TimeZone;
		DateTime utcNow = DateTime.UtcNow;
		TimeSpan timeSpan = timeZone.UTCToLocalTime(utcNow).Subtract(utcNow);
		return new DateOptions(localeId.ToString(CultureInfo.InvariantCulture), calendar, workWeek, (firstDayOfWeek >= 0) ? firstDayOfWeek.ToString(CultureInfo.InvariantCulture) : null, adjustHijriDays.ToString(CultureInfo.InvariantCulture), (timeZone.ID >= 0) ? timeSpan.ToString() : null, null);
	}

	internal static SPContentType GetDefaultContentType(SPList list)
	{
		if (list != null && list.Fields != null && list.ContentTypes != null && list.ContentTypes.Count > 0)
		{
			SPField fieldById = list.Fields.GetFieldById(SPBuiltInFieldId.ContentType, bThrowException: false);
			if (fieldById != null)
			{
				object defaultValueTyped = fieldById.DefaultValueTyped;
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string text = Convert.ToString(defaultValueTyped, invariantCulture);
				if (!string.IsNullOrEmpty(text))
				{
					return list.ContentTypes[text];
				}
				return list.ContentTypes[0];
			}
		}
		return null;
	}

	private static bool IsForceDesktopRequest(HttpContext context)
	{
		string userAgent = context.Request.UserAgent;
		if (userAgent.IndexOf("iPad", StringComparison.OrdinalIgnoreCase) != -1)
		{
			Match match = IOSVersionRegex.Match(userAgent);
			if (match.Success && int.TryParse(match.Groups[1].Value, out var result))
			{
				return result >= 5;
			}
			return false;
		}
		if (userAgent.IndexOf("Android", StringComparison.OrdinalIgnoreCase) != -1)
		{
			return userAgent.IndexOf("Mobile", StringComparison.OrdinalIgnoreCase) == -1;
		}
		return false;
	}

	private static bool IsAjaxDeltaRequest(HttpContext context)
	{
		if (IsMobileMDSNavigationBugFixEnabled() && context != null && context.Request != null && context.Request.UrlReferrer != null && DeltaPage.IsMDSUrl(context.Request.UrlReferrer.AbsolutePath) && SPRequestParameterUtility.QueryStringEquals(context.Request, "AjaxDelta", "1", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	internal static bool IsMobileRequest(HttpContext context, bool bExcludeIPad)
	{
		if (context == null)
		{
			return false;
		}
		string userAgent = context.Request.UserAgent;
		if (string.IsNullOrEmpty(userAgent))
		{
			return false;
		}
		string text = (bExcludeIPad ? "" : "ipad|");
		Regex regex = new Regex(text + "ipod|iphone|android|windows phone|wpdesktop");
		return regex.IsMatch(userAgent.ToLowerInvariant());
	}

	public static bool IsMobilePageRequest(HttpContext context, HttpCapabilitiesBase capabilities)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (capabilities == null)
		{
			throw new ArgumentNullException("capabilities");
		}
		string text = SPRequestParameterUtility.GetValue<string>(context.Request, "Mobile");
		int num = 0;
		if (text == null)
		{
			text = GetSPMobileCookieValue(context, "mobile");
		}
		if (text == "0")
		{
			num = 0;
			SetSPMobileCookieValue(context, "0", isDelete: false);
		}
		else if (text == "1" || (text != "0" && AutoRedirectionEnabled(capabilities) && !IsForceDesktopRequest(context)))
		{
			num = 1;
			if (text == "1")
			{
				SetSPMobileCookieValue(context, "1", isDelete: false);
			}
		}
		return num == 1;
	}

	public static bool ShouldRenderInMobileContext(HttpContext context, HttpCapabilitiesBase capabilities, SPWeb contextWeb)
	{
		bool flag = IsMobilePageRequest(context, capabilities);
		if (!flag)
		{
			flag = SPTouchAppHelper.IsClientSupportedByTouchApp(context, contextWeb);
		}
		if (flag)
		{
			flag = !SPMobileShouldBeBypassedForCurrentRequest();
		}
		return flag;
	}

	public static string GetSPMobileCookieValue(HttpContext context, string cookieName)
	{
		return context.Request.Cookies[cookieName]?.Value;
	}

	public static void SetSPMobileCookieValue(HttpContext context, string value, bool isDelete)
	{
		HttpCookie httpCookie = context.Request.Cookies["mobile"];
		if (httpCookie != null)
		{
			if (isDelete)
			{
				httpCookie.Expires = DateTime.Now.AddDays(-1.0);
				context.Response.Cookies.Set(httpCookie);
			}
			else if (httpCookie.Value != value)
			{
				httpCookie.Value = value;
				context.Response.Cookies.Set(httpCookie);
			}
			return;
		}
		HttpCookie httpCookie2 = new HttpCookie("mobile", value);
		if (!SPFarm.CheckFlag((ServerDebugFlags)114))
		{
			Uri contextUri = SPAlternateUrl.ContextUri;
			if (contextUri != null && string.Equals(Uri.UriSchemeHttps, contextUri.Scheme, StringComparison.OrdinalIgnoreCase))
			{
				httpCookie2.Secure = true;
			}
		}
		else if (context.Request.IsSecureConnection)
		{
			httpCookie2.Secure = true;
		}
		SPUtility.MarkCookieAsShareable(httpCookie2, isShareable: true);
		context.Response.Cookies.Add(httpCookie2);
	}

	internal static bool AutoRedirectionEnabled(HttpCapabilitiesBase capabilities)
	{
		if (capabilities == null)
		{
			throw new ArgumentNullException("capabilities");
		}
		return capabilities.IsMobileDevice;
	}

	internal static bool IsIExplorer(HttpCapabilitiesBase capabilities)
	{
		if (capabilities == null)
		{
			throw new ArgumentNullException("capabilities");
		}
		return capabilities.Browser.Contains("IE");
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal static bool RequiresViewportMetaTag(MobileCapabilities mobileCap)
	{
		return false;
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal static bool TelephoneNumberDetectionDisabled(MobileCapabilities mobileCap)
	{
		return false;
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal static bool ResponseCacheDisabled(MobileCapabilities mobileCap)
	{
		return false;
	}

	internal static string UrlEncodeUnicode(string filename)
	{
		string oldValue = HttpUtility.UrlEncodeUnicode(" ");
		string newValue = "%20";
		string text = HttpUtility.UrlEncodeUnicode(filename);
		return text.Replace(oldValue, newValue);
	}

	internal static string UrlDecodeUnicode(string filename)
	{
		return HttpUtility.UrlDecode(filename);
	}

	public static string UrlKeyValueEncode(string str)
	{
		bool useUnicode = false;
		return UrlKeyValueEncode(str, useUnicode);
	}

	internal static string UrlKeyValueEncode(string str, bool useUnicode)
	{
		if (string.IsNullOrEmpty(str))
		{
			throw new ArgumentNullException("str");
		}
		if (!useUnicode)
		{
			return SPHttpUtility.UrlKeyValueEncode(str);
		}
		return UrlEncodeUnicode(str);
	}

	public static bool Redirect(string url, SPRedirectFlags flags, HttpContext context)
	{
		return Redirect(url, flags, context, null);
	}

	private static string ApplyRedirectQueryStringIfRequired(HttpContext context, string url)
	{
		if (context.Request == null || context.Request.Browser["requiresPostRedirectionHandling"] != "true")
		{
			return url;
		}
		if (HttpContext.Current.Handler is Page { IsPostBack: false })
		{
			return url;
		}
		int num = url.IndexOf("__redir=1", StringComparison.Ordinal);
		if (num == -1)
		{
			num = url.IndexOf('?');
			url = ((num < 0) ? (url + "?__redir=1") : url.Insert(num + 1, "__redir=1&"));
		}
		return url;
	}

	public static bool Redirect(string url, SPRedirectFlags flags, HttpContext context, string queryStrings)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		string urlRedirect = null;
		bool flag = SPUtility.DetermineRedirectUrl(url, flags, context, queryStrings, out urlRedirect);
		if (!flag)
		{
			return false;
		}
		bool flag2 = SPRedirectFlags.DoNotEndResponse == (flags & SPRedirectFlags.DoNotEndResponse);
		context.Response.Clear();
		urlRedirect = ApplyRedirectQueryStringIfRequired(context, urlRedirect);
		context.Response.RedirectLocation = urlRedirect;
		try
		{
			HttpBrowserCapabilities browser = context.Request.Browser;
			context.Response.StatusCode = (Use303Redirect(browser) ? 303 : 302);
			if (!flag2)
			{
				context.Response.End();
			}
		}
		catch (HttpException)
		{
		}
		catch (ThreadAbortException)
		{
		}
		return flag;
	}

	public static bool IsFileUploadSupported(HttpCapabilitiesBase capabilities)
	{
		return true;
	}

	internal static bool Use303Redirect(HttpBrowserCapabilities capabilities)
	{
		return false;
	}

	public static string UrlKeyValueDecode(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return string.Empty;
		}
		HttpContext current = HttpContext.Current;
		if (current == null || current.Request == null || current.Request.Browser == null)
		{
			return str;
		}
		return SPHttpUtility.UrlKeyValueDecode(str);
	}

	internal static SPTimeZone GetCurrentTimeZone(HttpContext context)
	{
		SPContext context2 = SPContext.GetContext(context);
		if (context2 != null && context2.RegionalSettings != null)
		{
			return context2.RegionalSettings.TimeZone;
		}
		return null;
	}

	internal static string EncodePathAndQueryStrings(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException("url");
		}
		string urlToEncode = SPHttpUtility.UrlPathDecode(url, allowHashParameter: true);
		urlToEncode = SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter: true, encodeUnicodeCharacters: true);
		return EncodeQueryStrings(urlToEncode);
	}

	public static string EncodeQueryStrings(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException("url");
		}
		int num = url.IndexOf("?", StringComparison.Ordinal);
		if (num == -1)
		{
			return url;
		}
		string text = url.Substring(0, num);
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(url.Substring(num));
		if (nameValueCollection != null)
		{
			string[] allKeys = nameValueCollection.AllKeys;
			foreach (string text2 in allKeys)
			{
				text = AppendQueryString(text, text2, nameValueCollection[text2]);
			}
		}
		return text;
	}

	internal static string AppendListQueryString(string url, Guid listGuid)
	{
		if (Guid.Empty.Equals(listGuid))
		{
			return url;
		}
		string key = "List";
		string keyValue = Convert.ToString(listGuid, CultureInfo.InvariantCulture);
		return AppendQueryString(url, key, keyValue);
	}

	internal static string AppendViewQueryString(string url, Guid viewGuid)
	{
		if (Guid.Empty.Equals(viewGuid))
		{
			return url;
		}
		string key = "View";
		string keyValue = Convert.ToString(viewGuid, CultureInfo.InvariantCulture);
		return AppendQueryString(url, key, keyValue);
	}

	internal static string AppendItemQueryString(string url, string itemId)
	{
		return AppendQueryString(url, "ID", itemId);
	}

	internal static string AppendRootFolderQueryString(string url, string rootFolder)
	{
		return AppendQueryString(url, "RootFolder", rootFolder);
	}

	internal static string AppendUrlQueryString(string url, string pageUrl)
	{
		string webPartPageUrlKey = WebPartMobileUtility.WebPartPageUrlKey;
		return AppendQueryString(url, webPartPageUrlKey, pageUrl);
	}

	public static string AppendSourceQueryString(string url, string sourceUrl)
	{
		return AppendQueryString(url, "Source", sourceUrl);
	}

	internal static string AppendSourceQueryString(string url, string sourceUrl, int pageNumber)
	{
		Regex regex = new Regex(CurrentPageQueryRegexString);
		string url2 = regex.Replace(sourceUrl, string.Empty);
		url2 = AppendCurrentPageQueryString(url2, pageNumber);
		return AppendQueryString(url, "Source", url2);
	}

	public static string AppendMobileQueryString(string url, bool redirectToMobilePage)
	{
		string key = "Mobile";
		string keyValue = (redirectToMobilePage ? "1" : "0");
		return AppendQueryString(url, key, keyValue);
	}

	internal static string TryAppendMobileQueryString(string url, bool redirectToMobilePage)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException("url");
		}
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb == null)
		{
			ULS.SendTraceTag(1681422437u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileUtility.TryAppendMobileQueryString(): %s is null.", contextWeb);
			throw new SPException(SPResource.GetString("NoWebException"));
		}
		if (SPUtility.RedirectValidate(url, contextWeb))
		{
			string uriString = contextWeb.Site.Url + '/' + url;
			List<string> list = SPUtility.ExtractQueryStringKeys(new Uri(uriString));
			if (!list.Contains("Mobile", StringComparer.OrdinalIgnoreCase))
			{
				url = AppendMobileQueryString(url, redirectToMobilePage);
				if (!list.Contains("Source") && GetViewerForTheFile(url) != null)
				{
					url = AppendSourceQueryString(url, GetCurrentUrl());
				}
			}
		}
		return url;
	}

	private static string TryAppendMobileQueryStringToAnchorTag(string anchorTag, bool isMobile)
	{
		if (string.IsNullOrEmpty(anchorTag))
		{
			throw new ArgumentNullException("anchorTag");
		}
		if (anchorTag.StartsWith("<a ", StringComparison.OrdinalIgnoreCase))
		{
			bool flag = false;
			int num = 0;
			string[] array = anchorTag.Split(new char[1] { '"' }, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (flag)
				{
					string newValue = TryAppendMobileQueryString(text, isMobile);
					return anchorTag.Replace(text, newValue);
				}
				if (text.EndsWith(" href=", StringComparison.OrdinalIgnoreCase))
				{
					string text2 = ((num > 0) ? array[num - 1] : string.Empty);
					if (!text2.EndsWith("=", StringComparison.Ordinal))
					{
						flag = true;
					}
				}
				num++;
			}
		}
		return anchorTag;
	}

	internal static string AppendFilterFieldQueryString(string url, string filterField)
	{
		string key = "FilterField";
		return AppendQueryString(url, key, filterField);
	}

	internal static string AppendFilterValueQueryString(string url, string filterValue)
	{
		string key = "FilterValue";
		return AppendQueryString(url, key, filterValue);
	}

	internal static string TryAppendFilterQueryStringsFromCurrentUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException("url");
		}
		string filterFieldQueryString = GetFilterFieldQueryString();
		if (string.IsNullOrEmpty(filterFieldQueryString))
		{
			return url;
		}
		string filterValueQueryString = GetFilterValueQueryString();
		string url2 = AppendFilterFieldQueryString(url, filterFieldQueryString);
		return AppendFilterValueQueryString(url2, filterValueQueryString);
	}

	internal static string TryAppendParentIdQueryStringsFromCurrentUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException("url");
		}
		string parentIdQueryString = GetParentIdQueryString();
		if (string.IsNullOrEmpty(parentIdQueryString))
		{
			return url;
		}
		return AppendQueryString(url, "ParentId", parentIdQueryString);
	}

	internal static string AppendCurrentPageQueryString(string url, int pageNumber)
	{
		if (pageNumber <= 0)
		{
			throw new ArgumentOutOfRangeException("pageNumber");
		}
		string key = "CurrentPage";
		string keyValue = Convert.ToString(pageNumber, CultureInfo.InvariantCulture);
		return AppendQueryString(url, key, keyValue);
	}

	internal static string AppendKeywordQueryString(string url, string keyword)
	{
		string key = "keyword";
		return AppendQueryString(url, key, keyword);
	}

	internal static string AppendRequestQueryStrings(string url)
	{
		HttpContext current = HttpContext.Current;
		if (string.IsNullOrEmpty(url) || current == null || current.Request == null)
		{
			return url;
		}
		NameValueCollection queryString = current.Request.QueryString;
		if (queryString == null)
		{
			return url;
		}
		List<string> list = SPUtility.ExtractQueryStringKeys(new Uri(url));
		list.Add("Mobile");
		string text = url;
		string[] allKeys = queryString.AllKeys;
		foreach (string text2 in allKeys)
		{
			if (!list.Contains(text2))
			{
				text = AppendQueryString(text, text2, queryString[text2]);
			}
		}
		return text;
	}

	internal static string AppendQueryString(string url, string key, string keyValue)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentException("url");
		}
		if (string.IsNullOrEmpty(keyValue))
		{
			return url;
		}
		string urlAppendSymbol = GetUrlAppendSymbol(url);
		return url + urlAppendSymbol + key + "=" + UrlKeyValueEncode(keyValue);
	}

	internal static string GetUrlAppendSymbol(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return string.Empty;
		}
		string text = "?";
		if (url.IndexOf(text, StringComparison.Ordinal) != -1)
		{
			text = "&";
		}
		return text;
	}

	internal static string GetCurrentUrl()
	{
		HttpContext current = HttpContext.Current;
		if (current == null || current.Request == null)
		{
			return string.Empty;
		}
		return current.Request.RawUrl;
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	public static Link CreateFolderNavigation(string folderName, SPList list, SPView view, SPFolder currentFolder)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		Link link = null;
		SPFolder subFolder = GetSubFolder(folderName, currentFolder);
		if (subFolder != null)
		{
			link = new Link();
			link.NavigateUrl = GetViewUrl(list, view, subFolder);
			link.Text = folderName;
		}
		return link;
	}

	internal static SPFolder GetSubFolder(string folderName, SPFolder currentFolder)
	{
		if (string.IsNullOrEmpty(folderName))
		{
			throw new ArgumentException();
		}
		if (currentFolder == null)
		{
			throw new ArgumentNullException("currentFolder");
		}
		foreach (SPFolder subFolder in currentFolder.SubFolders)
		{
			if (subFolder != null && subFolder.Name.Equals(folderName))
			{
				return subFolder;
			}
		}
		return null;
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal static void ApplyEllipsisRenderingOnText(ref Link targetLink, int textLengthLimit)
	{
		if (targetLink == null)
		{
			throw new ArgumentNullException("targetLink");
		}
		if (!string.IsNullOrEmpty(targetLink.Text))
		{
			targetLink.Text = GetEllipsisString(targetLink.Text, textLengthLimit);
		}
	}

	internal static bool ContainsWikiText(SPListItem item)
	{
		SPField wikiField = GetWikiField(item);
		if (wikiField != null)
		{
			object value = item["WikiField"];
			string fieldValueAsText = wikiField.GetFieldValueAsText(value);
			string value2 = fieldValueAsText.Trim();
			return !string.IsNullOrEmpty(value2);
		}
		return false;
	}

	internal static bool ContainsWebPart(string pageUrl, SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		PersonalizationScope pageScope = GetPageScope(HttpContext.Current);
		SPLimitedWebPartManager limitedWebPartManager = web.GetLimitedWebPartManager(pageUrl, pageScope);
		if (limitedWebPartManager != null)
		{
			return limitedWebPartManager.WebParts.Count > 0;
		}
		return false;
	}

	internal static string GetWikiFieldValueAsHtml(SPListItem item)
	{
		SPField wikiField = GetWikiField(item);
		if (wikiField == null)
		{
			return null;
		}
		object value = item["WikiField"];
		return wikiField.GetFieldValueAsHtml(value);
	}

	internal static SPField GetWikiField(SPListItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return item.Fields.GetFieldByInternalName("WikiField", bThrowException: false);
	}

	internal static PersonalizationScope GetPageScope(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (SPWeb.PageViewFromUri(SPAlternateUrl.ContextUri, context) == PageView.Shared)
		{
			return PersonalizationScope.Shared;
		}
		return PersonalizationScope.User;
	}

	internal static string GetAbsoluteFileUrl(SPFile file, SPWeb web)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		string urlToEncode = web.Url + '/' + file.Url;
		return SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter: true, encodeUnicodeCharacters: true);
	}

	internal static string GetThumbnailUrl(SPListItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		SPContentTypeId sPContentTypeId = new SPContentTypeId("0x010102");
		if (sPContentTypeId == item.ContentType.Id || sPContentTypeId.IsParentOf(item.ContentType.Id))
		{
			object value = item.GetValue("EncodedAbsThumbnailUrl", bThrowException: false);
			if (value != null)
			{
				string urlToDecode = Convert.ToString(value, CultureInfo.InvariantCulture);
				urlToDecode = SPHttpUtility.UrlPathDecode(urlToDecode, allowHashParameter: true);
				return SPHttpUtility.UrlPathEncode(urlToDecode, allowHashParameter: true, encodeUnicodeCharacters: true);
			}
		}
		return string.Empty;
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal static void CreateImageChildControl(string text, string url, Alignment alignment, ControlCollection controls)
	{
		if (string.IsNullOrEmpty(url))
		{
			return;
		}
		if (controls == null)
		{
			throw new ArgumentNullException("controls");
		}
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb == null)
		{
			ULS.SendTraceTag(1647603569u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileUtility.CreateImageChildControl(): %s is null.", contextWeb);
			throw new SPException(SPResource.GetString("NoWebException"));
		}
		string text2 = string.Empty;
		try
		{
			SPListItem listItemFields = contextWeb.GetListItemFields(url, "EncodedAbsThumbnailUrl", "ContentTypeId");
			text2 = GetThumbnailUrl(listItemFields);
		}
		catch (FileNotFoundException)
		{
		}
		catch (ArgumentException)
		{
		}
		catch (SPException)
		{
		}
		if (!string.IsNullOrEmpty(text2))
		{
			controls.Add(new Microsoft.SharePoint.MobileControls.SPMobileImage
			{
				ImageUrl = text2,
				AlternateText = text,
				Alignment = alignment
			});
			return;
		}
		if (SPUrlUtility.IsUrlRelative(url))
		{
			url = contextWeb.Site.ServerUrl + '/' + url.TrimStart('/');
		}
		bool flag = false;
		int imageSizeFromUri = GetImageSizeFromUri(url);
		int maximumImageSize = MaximumImageSize;
		if (imageSizeFromUri > 0)
		{
			flag = maximumImageSize <= 0 || imageSizeFromUri <= maximumImageSize;
		}
		if (flag)
		{
			controls.Add(new Microsoft.SharePoint.MobileControls.SPMobileImage
			{
				ImageUrl = url,
				AlternateText = text,
				Alignment = alignment
			});
		}
		else
		{
			controls.Add(new Microsoft.SharePoint.MobileControls.SPMobileLink
			{
				NavigateUrl = url,
				Text = text,
				Alignment = alignment
			});
		}
	}

	public static int GetImageSizeFromUri(string imagePath)
	{
		if (string.IsNullOrEmpty(imagePath))
		{
			throw new ArgumentNullException("imagePath");
		}
		WebResponse webResponse = null;
		try
		{
			WebRequest webRequest = WebRequest.Create(new Uri(imagePath));
			if (SPContext.Current == null)
			{
				webRequest.UseDefaultCredentials = true;
			}
			webResponse = webRequest.GetResponse();
			return (int)(webResponse.ContentLength / 1024);
		}
		catch (WebException)
		{
		}
		catch (NotSupportedException)
		{
		}
		finally
		{
			webResponse?.Close();
		}
		return 0;
	}

	internal static SPField GetLookupField(SPFieldLookup field, SPWeb web)
	{
		return GetLookupList(field, web)?.Fields.GetFieldByInternalName(field.LookupField, bThrowException: false);
	}

	internal static SPList GetLookupList(SPFieldLookup field, SPWeb web)
	{
		SPWeb externalWeb = null;
		return SPUtility.GetLookupList(web, field, ref externalWeb);
	}

	private static SPWeb GetLookupWeb(SPFieldLookup field, SPWeb web)
	{
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (field.LookupWebId == web.ID)
		{
			return web;
		}
		SPWeb sPWeb = null;
		try
		{
			sPWeb = web.Site.AllWebs[field.LookupWebId];
		}
		catch (ArgumentException)
		{
		}
		finally
		{
			sPWeb?.Close();
		}
		return sPWeb;
	}

	internal static void HandleException(HttpContext context, string message)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		context.Response.Clear();
		SetErrorMessage(context, message);
		context.Server.Transfer(GetErrorPageVirtualPath());
	}

	private static string GetErrorPageVirtualPath()
	{
		string appRootDirName = GetAppRootDirName();
		string errorPageFileNameForVersion = GetErrorPageFileNameForVersion(SPUtility.ContextCompatibilityLevel);
		return SPHttpUtility.UrlPathEncode("~/" + appRootDirName + errorPageFileNameForVersion, allowHashParameter: true, encodeUnicodeCharacters: true);
	}

	internal static string GetAccessDeniedPageUrl(SPWeb web)
	{
		string pageFileName = "mbldenied.aspx";
		return GetPageUrl(pageFileName, web);
	}

	internal static string GetWelcomePageUrl(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (web.DoesUserHavePermissions(SPBasePermissions.BrowseDirectories))
		{
			return web.RootFolder.WelcomePage;
		}
		string welcomePage = string.Empty;
		Guid siteId = web.Site.ID;
		Guid webId = web.ID;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(siteId);
			using SPWeb sPWeb = sPSite.OpenWeb(webId);
			welcomePage = sPWeb.RootFolder.WelcomePage;
		});
		return welcomePage;
	}

	internal static string GetSetupPath(SPFile file)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		SPWeb web = file.Web;
		if (web.DoesUserHavePermissions(SPBasePermissions.BrowseDirectories))
		{
			return file.Properties["vti_setuppath"] as string;
		}
		string setupPath = string.Empty;
		Guid siteId = web.Site.ID;
		Guid webId = web.ID;
		Guid fileId = file.UniqueId;
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(siteId);
			using SPWeb sPWeb = sPSite.OpenWeb(webId);
			SPFile file2 = sPWeb.GetFile(fileId);
			setupPath = file2.Properties["vti_setuppath"] as string;
		});
		return setupPath;
	}

	internal static string GetMobileWelcomePageUrl(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (string.IsNullOrEmpty(web.Url))
		{
			return string.Empty;
		}
		string url = SPHttpUtility.UrlPathEncode(web.Url + '/', allowHashParameter: true, encodeUnicodeCharacters: true);
		return AppendMobileQueryString(url, redirectToMobilePage: true);
	}

	internal static string GetMobileDefaultUrl(SPWeb web)
	{
		string pageFileName = "default.aspx";
		return GetPageUrl(pageFileName, web);
	}

	internal static string GetMobileAttachmentUrl(string absolutePath, SPWeb web, HttpContext context)
	{
		return GetMobileWacPageUrl(web, absolutePath, context);
	}

	internal static bool IsWikiDocument(string absolutePath, SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPListItem listItemFields = web.GetListItemFields(absolutePath, "ContentTypeId", null);
		if (listItemFields != null)
		{
			return IsWikiDocumentTypeId(listItemFields.ContentTypeId);
		}
		return false;
	}

	private static bool IsWikiDocumentTypeId(SPContentTypeId id)
	{
		if (id != SPContentTypeId.Empty)
		{
			SPContentTypeId sPContentTypeId = new SPContentTypeId("0x010108");
			if (!sPContentTypeId.IsParentOf(id))
			{
				return sPContentTypeId == id;
			}
			return true;
		}
		return false;
	}

	private static bool IsWebPartPageTypeId(SPContentTypeId id)
	{
		if (id != SPContentTypeId.Empty)
		{
			SPContentTypeId sPContentTypeId = new SPContentTypeId("0x01010901");
			if (!sPContentTypeId.IsParentOf(id))
			{
				return sPContentTypeId == id;
			}
			return true;
		}
		return false;
	}

	internal static string GetMobileRootFileUrl(string webRootFileUrl, SPWeb web, HttpContext context)
	{
		string fileName = Path.GetFileName(webRootFileUrl);
		if (SPUtility.StsCompareStrings(fileName, "default.aspx"))
		{
			return GetMobileDefaultUrl(web);
		}
		string fileExtension = GetFileExtension(webRootFileUrl);
		if (!SPUtility.StsCompareStrings(fileExtension, "aspx"))
		{
			return GetMobileWacPageUrl(web, webRootFileUrl, context);
		}
		return GetMobileWebPartPageUrl(web, webRootFileUrl);
	}

	internal static string GetMobileFileUrl(string absolutePath, SPWeb web, HttpContext context)
	{
		SPListItem sPListItem = null;
		try
		{
			sPListItem = web.GetListItemFields(absolutePath, "ContentTypeId", null);
		}
		catch (ArgumentException)
		{
		}
		if (sPListItem == null)
		{
			string fileName = Path.GetFileName(absolutePath);
			if (SPUtility.StsCompareStrings(fileName, "default.aspx"))
			{
				SPFile file = web.GetFile(absolutePath);
				string setupPath = GetSetupPath(file);
				if (SPUtility.StsStartsWith(setupPath, "Features\\MobilityRedirect\\"))
				{
					return GetMobileDefaultUrl(web);
				}
			}
		}
		else
		{
			string text = sPListItem.ProgId ?? string.Empty;
			if (text.Equals("SharePoint.WebPartPage.Document"))
			{
				return GetMobileWebPartPageUrl(web, absolutePath);
			}
			SPContentTypeId contentTypeId = sPListItem.ContentTypeId;
			if (IsWikiDocumentTypeId(contentTypeId))
			{
				if (!SupportsRichText(HttpContext.Current))
				{
					return GetMobileWebPartPageUrl(web, absolutePath);
				}
				return GetMobileUrlForRichWiki(web, absolutePath);
			}
			if (IsWebPartPageTypeId(contentTypeId))
			{
				return GetMobileWebPartPageUrl(web, absolutePath);
			}
		}
		string fileExtension = GetFileExtension(absolutePath);
		if (!SPUtility.StsCompareStrings(fileExtension, "aspx"))
		{
			return GetMobileWacPageUrl(web, absolutePath, context);
		}
		string mobileListUrl = GetMobileListUrl(absolutePath, web);
		if (!string.IsNullOrEmpty(mobileListUrl))
		{
			return mobileListUrl;
		}
		return GetMobileWebPartPageUrl(web, absolutePath);
	}

	internal static bool SupportsRichText(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.Request != null)
		{
			HttpBrowserCapabilities browser = context.Request.Browser;
			if (!browser.PreferredRenderingType.Equals("html32"))
			{
				return browser.PreferredRenderingType.Equals("xhtml-mp");
			}
			return true;
		}
		return false;
	}

	public static bool SupportsTouchUserInterface(HttpContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.Request != null)
		{
			HttpBrowserCapabilities browser = context.Request.Browser;
			string str = browser["supportsTouchScreen"];
			return SPUtility.StsCompareStrings(str, bool.TrueString);
		}
		return false;
	}

	internal static string GetMobileListUrl(string absolutePath, SPWeb web)
	{
		SPView sPView = null;
		try
		{
			sPView = web.GetViewFromUrl(absolutePath);
		}
		catch (SPException)
		{
		}
		catch (ArgumentException)
		{
		}
		SPList sPList = null;
		try
		{
			sPList = ((sPView == null) ? web.GetList(absolutePath) : sPView.ParentList);
		}
		catch (SPException)
		{
		}
		catch (ArgumentException)
		{
		}
		catch (FileNotFoundException)
		{
		}
		string text = string.Empty;
		if (sPView != null && !sPView.Hidden)
		{
			if (!sPView.MobileView)
			{
				text = GetViewUrl(sPList);
			}
			if (string.IsNullOrEmpty(text))
			{
				text = GetMobileViewPageUrl(sPList, sPView, web);
			}
		}
		else if (sPList != null)
		{
			string url = SPHttpUtility.UrlPathDecode(absolutePath, allowHashParameter: true);
			string strUrl = string.Empty;
			SPContentType contentType = sPList.ContentTypes[0];
			if (IsNewFormUrl(url, contentType))
			{
				if (sPList.BaseType != SPBaseType.DocumentLibrary)
				{
					strUrl = GetServerRelativeFormPath(contentType, PAGETYPE.PAGE_NEWFORM, web);
				}
			}
			else if (IsDisplayFormUrl(url, contentType))
			{
				strUrl = GetServerRelativeFormPath(contentType, PAGETYPE.PAGE_DISPLAYFORM, web);
			}
			else
			{
				if (!IsEditFormUrl(url, contentType))
				{
					return string.Empty;
				}
				strUrl = GetServerRelativeFormPath(contentType, PAGETYPE.PAGE_EDITFORM, web);
			}
			text = SPHttpUtility.UrlPathEncode(web.Site.MakeFullUrl(strUrl), allowHashParameter: true, encodeUnicodeCharacters: true);
			text = AppendListQueryString(text, sPList.ID);
		}
		return text;
	}

	private static bool IsNewFormUrl(string url, SPContentType contentType)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException("url");
		}
		if (contentType == null)
		{
			throw new ArgumentNullException("contentType");
		}
		if (contentType.ParentList.DefaultNewFormUrl == null)
		{
			return false;
		}
		if (SPUtility.StsEndsWith(url, contentType.ParentList.DefaultNewFormUrl))
		{
			return true;
		}
		if (!string.IsNullOrEmpty(contentType.NewFormUrl))
		{
			return SPUtility.StsEndsWith(url, contentType.NewFormUrl);
		}
		return false;
	}

	private static bool IsDisplayFormUrl(string url, SPContentType contentType)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException("url");
		}
		if (contentType == null)
		{
			throw new ArgumentNullException("contentType");
		}
		if (contentType.ParentList.DefaultDisplayFormUrl == null)
		{
			return false;
		}
		if (SPUtility.StsEndsWith(url, contentType.ParentList.DefaultDisplayFormUrl))
		{
			return true;
		}
		if (!string.IsNullOrEmpty(contentType.DisplayFormUrl))
		{
			return SPUtility.StsEndsWith(url, contentType.DisplayFormUrl);
		}
		return false;
	}

	private static bool IsEditFormUrl(string url, SPContentType contentType)
	{
		if (string.IsNullOrEmpty(url))
		{
			throw new ArgumentNullException("url");
		}
		if (contentType == null)
		{
			throw new ArgumentNullException("contentType");
		}
		if (contentType.ParentList.DefaultEditFormUrl == null)
		{
			return false;
		}
		if (SPUtility.StsEndsWith(url, contentType.ParentList.DefaultEditFormUrl))
		{
			return true;
		}
		if (!string.IsNullOrEmpty(contentType.EditFormUrl))
		{
			return SPUtility.StsEndsWith(url, contentType.EditFormUrl);
		}
		return false;
	}

	internal static string GetMobileViewPageUrl(SPList list, SPView view, SPWeb web)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (view == null)
		{
			throw new ArgumentNullException("view");
		}
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		string url = SPHttpUtility.UrlPathEncode(web.Url + '/' + view.MobileUrl, allowHashParameter: true, encodeUnicodeCharacters: true);
		string url2 = AppendListQueryString(url, list.ID);
		return AppendViewQueryString(url2, view.ID);
	}

	private static string GetMobileUrlForRichWiki(SPWeb web, string wikiPageUrl)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (wikiPageUrl == null)
		{
			throw new ArgumentNullException("wikiPageUrl");
		}
		string pageUrl = GetPageUrl(WikiPageFileName, web);
		string pageUrl2 = SPHttpUtility.UrlPathDecode(wikiPageUrl, allowHashParameter: true);
		return AppendUrlQueryString(pageUrl, pageUrl2);
	}

	internal static string GetMobileUrlForTextOnlyWiki(SPListItem item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		string text = GetUrlWithListId(GetDispFormFileNameForVersion(SPUtility.ContextCompatibilityLevel), item.ParentList);
		string text2 = Convert.ToString(item.ID, CultureInfo.InvariantCulture);
		if (!string.IsNullOrEmpty(text2))
		{
			text = AppendItemQueryString(text, text2);
		}
		if (item.File != null && item.File.ParentFolder != null)
		{
			string serverRelativeUrl = item.File.ParentFolder.ServerRelativeUrl;
			text = AppendRootFolderQueryString(text, serverRelativeUrl);
		}
		return text;
	}

	private static string GetMobileWebPartPageUrl(SPWeb web, string absoluteUrl)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		string webPartSummaryViewPage = WebPartMobileUtility.WebPartSummaryViewPage;
		string pageUrl = GetPageUrl(webPartSummaryViewPage, web);
		if (!string.IsNullOrEmpty(absoluteUrl))
		{
			string pageUrl2 = SPHttpUtility.UrlPathDecode(absoluteUrl, allowHashParameter: true);
			return AppendUrlQueryString(pageUrl, pageUrl2);
		}
		return pageUrl;
	}

	private static bool IsSiteFeatureActivated(Guid featureId, SPContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.SiteFeatures != null)
		{
			return null != context.SiteFeatures[featureId];
		}
		return false;
	}

	private static string GetMobileWacPageUrl(SPWeb web, string fileUrl, HttpContext context)
	{
		string mobileDocumentViewerUrl = GetMobileDocumentViewerUrl(web, fileUrl, context);
		if (mobileDocumentViewerUrl != null)
		{
			return mobileDocumentViewerUrl;
		}
		string webRelativeUrlFromUrl = web.GetWebRelativeUrlFromUrl(fileUrl, includeQueryString: false, canonicalizeUrl: false);
		string urlToEncode = web.Url + '/' + webRelativeUrlFromUrl;
		return SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter: true, encodeUnicodeCharacters: true);
	}

	private static string GetMobileDocumentViewerUrl(SPWeb web, string fileUrl, HttpContext context)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		string userAgent = context.Request.UserAgent;
		if (IsOfficeMobileUserAgent(userAgent))
		{
			return null;
		}
		SPMobileDocumentViewer viewerForTheFile = GetViewerForTheFile(fileUrl);
		if (viewerForTheFile != null)
		{
			if (SPRequestParameterUtility.QueryStringEquals(context.Request, "NoRedirect", "true", StringComparison.OrdinalIgnoreCase))
			{
				return null;
			}
			if (SPWOPIHost.IsWOPIEnabled(viewerForTheFile.FileExtension, null, SPWOPIAction.MobileView))
			{
				string text = SPUtility.MapToServerFileRedirect(web, fileUrl, null, null, bForHtmlRender: false, -1);
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
			bool flag = !viewerForTheFile.FeatureId.Equals(Guid.Empty);
			SPContext context2 = SPContext.GetContext(HttpContext.Current);
			if (!flag || IsSiteFeatureActivated(viewerForTheFile.FeatureId, context2))
			{
				string keyValue = SPHttpUtility.UrlPathDecode(fileUrl, allowHashParameter: true);
				string text2 = GetSourceQueryString();
				if (string.IsNullOrEmpty(text2))
				{
					SPFile file = web.GetFile(fileUrl);
					if (file.Exists)
					{
						text2 = file.ParentFolder.ServerRelativeUrl;
					}
				}
				string urlToEncode = web.Url + viewerForTheFile.FilePath;
				urlToEncode = SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter: true, encodeUnicodeCharacters: true);
				urlToEncode = AppendQueryString(urlToEncode, viewerForTheFile.QueryId, keyValue);
				if (viewerForTheFile.AppendSourceUrl)
				{
					urlToEncode = AppendSourceQueryString(urlToEncode, text2);
				}
				return urlToEncode;
			}
		}
		return null;
	}

	private static bool IsOfficeMobileUserAgent(string userAgentString)
	{
		return MobileClientUserAgentIdentifiers.Any((string uaSubstr) => userAgentString.IndexOf(uaSubstr, StringComparison.Ordinal) > -1);
	}

	internal static SPMobileDocumentViewer GetViewerForTheFile(string fileUrl)
	{
		SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(HttpContext.Current);
		if (null == contextWebApplication)
		{
			ULS.SendTraceTag(1714845488u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileUtility.GetViewerForTheFile: %s is null.", contextWebApplication);
			throw new SPException(SPResource.GetString("NoWebAppException"));
		}
		string fileExtension = GetFileExtension(fileUrl);
		if (contextWebApplication.BlockedFileExtensions.Contains(fileExtension))
		{
			throw new SPException(SPResource.GetString("UploadFileBlocked"));
		}
		Dictionary<string, SPMobileDocumentViewer> dictionary = SPMobileDocumentViewer.InitializePluggableMobileViewers();
		SPMobileDocumentViewer value = null;
		dictionary.TryGetValue(fileExtension, out value);
		return value;
	}

	internal static string GetFileExtension(string fileUrl)
	{
		if (fileUrl == null)
		{
			throw new ArgumentNullException("fileUrl");
		}
		int num = fileUrl.IndexOf('?');
		if (num != -1)
		{
			fileUrl = fileUrl.Remove(num);
		}
		string text = Path.GetFileName(fileUrl);
		if (text.IndexOf('.') == -1)
		{
			return string.Empty;
		}
		num = text.IndexOf('?');
		if (num != -1)
		{
			text = text.Remove(num);
		}
		int num2 = text.LastIndexOf('.');
		return text.Substring(num2 + 1);
	}

	internal static string GetCorrespondedPcPageUrl(SPWeb web, string fileUrl)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (string.IsNullOrEmpty(fileUrl))
		{
			return string.Empty;
		}
		SPMobileRedirector correspondedPcPageUrl = GetCorrespondedPcPageUrl(fileUrl);
		if (correspondedPcPageUrl != null)
		{
			bool flag = !correspondedPcPageUrl.FeatureId.Equals(Guid.Empty);
			SPContext context = SPContext.GetContext(HttpContext.Current);
			if (!flag || IsSiteFeatureActivated(correspondedPcPageUrl.FeatureId, context))
			{
				string text = GetSourceQueryString();
				if (string.IsNullOrEmpty(text))
				{
					SPFile file = web.GetFile(fileUrl);
					if (file.Exists)
					{
						text = file.ParentFolder.ServerRelativeUrl;
					}
				}
				string urlToEncode = web.Url + correspondedPcPageUrl.FilePath;
				switch (correspondedPcPageUrl.QueryId)
				{
				case "mobile":
					if (text != null)
					{
						urlToEncode = text;
					}
					break;
				case "doc":
					urlToEncode = web.Url + "/";
					break;
				}
				return SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter: true, encodeUnicodeCharacters: true);
			}
		}
		return string.Empty;
	}

	internal static SPMobileRedirector GetCorrespondedPcPageUrl(string fileUrl)
	{
		SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(HttpContext.Current);
		if (null == contextWebApplication)
		{
			ULS.SendTraceTag(144259u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileUtility.GetCorrespondedPcPageUrl: %s is null.", contextWebApplication);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebAppException"));
		}
		string pageName = GetPageName(fileUrl);
		Dictionary<string, SPMobileRedirector> dictionary = SPMobileRedirector.InitializePluggableMobilePages();
		dictionary.TryGetValue(pageName, out var value);
		return value;
	}

	internal static string GetPageName(string fileUrl)
	{
		if (string.IsNullOrEmpty(fileUrl))
		{
			throw new ArgumentNullException("fileUrl");
		}
		fileUrl = SPUtility.StsUrlValidation(fileUrl);
		int num = fileUrl.IndexOf('?');
		if (num != -1)
		{
			fileUrl = fileUrl.Remove(num);
		}
		string fileName = Path.GetFileName(fileUrl);
		if (fileName.IndexOf('.') == -1)
		{
			return string.Empty;
		}
		return fileName;
	}

	internal static SPFile UploadFile(SPWeb web, string FolderServerRelativeUrl, HtmlInputFile inputFile)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (string.IsNullOrEmpty(FolderServerRelativeUrl))
		{
			throw new ArgumentNullException("FolderServerRelativeUrl");
		}
		SPFolder folder = web.GetFolder(FolderServerRelativeUrl);
		if (folder == null)
		{
			throw new ArgumentNullException("CurrentFolder");
		}
		HttpPostedFile postedFile = inputFile.PostedFile;
		string fileName = Path.GetFileName(postedFile.FileName);
		string strUrl = FolderServerRelativeUrl + "/" + fileName;
		SPFile file = web.GetFile(strUrl);
		if (file != null && file.Exists)
		{
			throw new SPException(SPResource.GetString("FileAlreadyExistsError", file.Name, file.ModifiedBy, file.TimeLastModified));
		}
		file = folder.Files.AddStreamInternal(fileName, postedFile.InputStream, null, bIsMigrate: false, bIsPublish: false, bcheckRequiredProps: true, bAutoCheckoutOnInvalidData: true, bForceCreateVersion: false, null, null, null, DateTime.MinValue, DateTime.MinValue, null, string.Empty, bOverwrite: false, null, null, bSyncUpdate: false, out var virusCheckStatus, out var virusCheckMessage, out var _);
		SPVirusReportStatus sPVirusReportStatus = SPVirusReportStatus.Clean;
		switch (virusCheckStatus)
		{
		case SPVirusCheckStatus.Cleaned:
			sPVirusReportStatus = SPVirusReportStatus.UploadCleaned;
			break;
		case SPVirusCheckStatus.Timeout:
			sPVirusReportStatus = SPVirusReportStatus.Timeout;
			break;
		default:
			sPVirusReportStatus = SPVirusReportStatus.UploadInfected;
			break;
		case SPVirusCheckStatus.Clean:
			break;
		}
		if (sPVirusReportStatus != SPVirusReportStatus.Clean)
		{
			throw new SPException(virusCheckMessage);
		}
		return file;
	}

	internal static string ExtractWikiRedirectKeyword(string wikiLinkId)
	{
		if (string.IsNullOrEmpty(wikiLinkId))
		{
			throw new ArgumentNullException("wikiLinkId");
		}
		string[] array = wikiLinkId.Split(new char[1] { ':' }, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length == 3)
		{
			return array[1];
		}
		return string.Empty;
	}

	internal static string TryConvertToBoldTag(string html)
	{
		Regex regex = new Regex("^<strong>(?<text>[^<]*)</strong>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
		Match match = regex.Match(html);
		if (!match.Success)
		{
			return html;
		}
		string value = match.Groups["text"].Value;
		return "<b>" + value + "</b>";
	}

	internal static string TryConvertToItalicTag(string html)
	{
		Regex regex = new Regex("^<em>(?<text>[^<]*)</em>", RegexOptions.IgnoreCase | RegexOptions.Singleline);
		Match match = regex.Match(html);
		if (!match.Success)
		{
			return html;
		}
		string value = match.Groups["text"].Value;
		return "<i>" + value + "</i>";
	}

	internal static string TryToUpdateUrlForWikiLink(string html)
	{
		if (string.IsNullOrEmpty(html))
		{
			return html;
		}
		Match match = SPWikiUtility.RegexWikiLinkV4Match.Match(html);
		if (!match.Success)
		{
			return html;
		}
		string value = match.Groups["idData"].Value;
		string value2 = match.Groups["url"].Value;
		if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(value2))
		{
			string text = ExtractWikiRedirectKeyword(value);
			if (!SPUtility.StsCompareStrings(text, "File"))
			{
				Regex regex = new Regex("href *= *\"([^\"]*)\"");
				string replacement = "href=\"" + CreateWikiPageLink(SPContext.Current.Web.Url, text, value2) + "\"";
				return regex.Replace(html, replacement);
			}
		}
		return html;
	}

	internal static string TryReplaceHrefValue(string html, string newHrefValue)
	{
		Regex regex = new Regex("href *= *\"([^\"]*)\"");
		string replacement = "href=\"" + newHrefValue + "\"";
		return regex.Replace(html, replacement);
	}

	internal static string CreateWikiPageLink(string url, string wikiRedirectKeyword, string hrefUrl)
	{
		if (string.IsNullOrEmpty(wikiRedirectKeyword) || string.IsNullOrEmpty(hrefUrl))
		{
			return null;
		}
		string valueToDecode = SPHttpUtility.UrlPathDecode(hrefUrl, allowHashParameter: true);
		valueToDecode = SPHttpUtility.HtmlDecode(valueToDecode);
		string urlToEncode = url + "/" + SPUtility.ContextLayoutsFolder + "/WikiRedirect.aspx";
		urlToEncode = SPHttpUtility.UrlPathEncode(urlToEncode, allowHashParameter: true, encodeUnicodeCharacters: true);
		urlToEncode = AppendUrlQueryString(urlToEncode, valueToDecode);
		return AppendKeywordQueryString(urlToEncode, wikiRedirectKeyword);
	}

	internal static string ConvertSimpleHtmlToMobileText(string html)
	{
		if (string.IsNullOrEmpty(html))
		{
			return html;
		}
		StringBuilder stringBuilder = new StringBuilder();
		int currentPosition = 0;
		int num = 0;
		while (currentPosition < html.Length)
		{
			char c = html[currentPosition];
			if (c == '<')
			{
				int num2 = currentPosition - num;
				if (num2 > 0)
				{
					stringBuilder.Append(html.Substring(num, num2));
				}
			}
			if (c == '<')
			{
				string text = SPHttpUtility.ProceedToEndOfTag(html, new List<string> { "a", "p", "strong", "em", "b", "i" }, ref currentPosition);
				if (!string.IsNullOrEmpty(text))
				{
					text = TryToUpdateUrlForWikiLink(text);
					text = TryConvertToBoldTag(text);
					text = TryConvertToItalicTag(text);
					stringBuilder.Append(TryAppendMobileQueryStringToAnchorTag(text, isMobile: true));
				}
				num = currentPosition;
			}
			else
			{
				currentPosition++;
			}
		}
		stringBuilder.Append(html.Substring(num));
		return stringBuilder.ToString();
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal static MobileControl CreatePhoneCallControl(string phoneNumber, int textLimit)
	{
		if (string.IsNullOrEmpty(phoneNumber))
		{
			throw new ArgumentNullException("phoneNumber");
		}
		if (!Regex.IsMatch(phoneNumber, UnsupportedPhoneNumber))
		{
			try
			{
				PhoneCall phoneCall = new PhoneCall();
				phoneCall.PhoneNumber = phoneNumber;
				return phoneCall;
			}
			catch (ArgumentException)
			{
			}
		}
		phoneNumber = Regex.Replace(phoneNumber, "\r\n", string.Empty);
		Microsoft.SharePoint.MobileControls.SPMobileLabel sPMobileLabel = new Microsoft.SharePoint.MobileControls.SPMobileLabel();
		sPMobileLabel.Text = GetEllipsisString(phoneNumber, textLimit);
		return sPMobileLabel;
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	internal static MobileControl CreateMailToControl(string emailAddress, MobileCapabilities capability)
	{
		if (string.IsNullOrEmpty(emailAddress))
		{
			throw new ArgumentNullException("emailAddress");
		}
		if (!Regex.IsMatch(emailAddress, EmailRegexString))
		{
			Microsoft.SharePoint.MobileControls.SPMobileLabel sPMobileLabel = new Microsoft.SharePoint.MobileControls.SPMobileLabel();
			sPMobileLabel.Text = emailAddress;
			return sPMobileLabel;
		}
		string text = "mailto:";
		string urlAttributeToEncode = SPHttpUtility.UrlPathEncode(text + emailAddress, allowHashParameter: true, encodeUnicodeCharacters: true);
		Microsoft.SharePoint.MobileControls.SPMobileLink sPMobileLink = new Microsoft.SharePoint.MobileControls.SPMobileLink();
		sPMobileLink.Text = emailAddress;
		sPMobileLink.NavigateUrl = SPHttpUtility.HtmlUrlAttributeEncode(urlAttributeToEncode);
		return sPMobileLink;
	}

	internal static string ReplaceUnsupportedCharacter(string source)
	{
		if (string.IsNullOrEmpty(source))
		{
			return source;
		}
		source = Regex.Replace(source, "\u00a0", "&nbsp;");
		return Regex.Replace(source, "\u200b", string.Empty);
	}

	internal static Microsoft.SharePoint.MobileControls.SPMobileTextDirection GetPageDirection()
	{
		if (!CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
		{
			return Microsoft.SharePoint.MobileControls.SPMobileTextDirection.Ltr;
		}
		return Microsoft.SharePoint.MobileControls.SPMobileTextDirection.Rtl;
	}

	internal static Microsoft.SharePoint.MobileControls.SPMobileTextDirection GetFieldDirection(SPList list, SPField field)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		Microsoft.SharePoint.MobileControls.SPMobileTextDirection result = Microsoft.SharePoint.MobileControls.SPMobileTextDirection.None;
		if (!string.IsNullOrEmpty(field.Direction) && !field.Direction.Equals("none", StringComparison.OrdinalIgnoreCase))
		{
			result = GetTextDirection(field.Direction);
		}
		else if (!string.IsNullOrEmpty(list.Direction) && !list.Direction.Equals("none", StringComparison.OrdinalIgnoreCase))
		{
			result = GetTextDirection(list.Direction);
		}
		return result;
	}

	internal static Microsoft.SharePoint.MobileControls.SPMobileTextDirection GetTextDirection(string direction)
	{
		if (string.IsNullOrEmpty(direction))
		{
			throw new ArgumentNullException("direction");
		}
		Microsoft.SharePoint.MobileControls.SPMobileTextDirection result = Microsoft.SharePoint.MobileControls.SPMobileTextDirection.None;
		switch (direction.ToUpperInvariant())
		{
		case "NONE":
			result = Microsoft.SharePoint.MobileControls.SPMobileTextDirection.None;
			break;
		case "LTR":
			result = Microsoft.SharePoint.MobileControls.SPMobileTextDirection.Ltr;
			break;
		case "RTL":
			result = Microsoft.SharePoint.MobileControls.SPMobileTextDirection.Rtl;
			break;
		case "PAGE":
			result = Microsoft.SharePoint.MobileControls.SPMobileTextDirection.Page;
			break;
		}
		return result;
	}

	public static SPIisSettings GetIisSettings(HttpContext context)
	{
		SPIisSettings result = null;
		SPSite contextSite = SPControl.GetContextSite(context);
		if (contextSite != null)
		{
			result = contextSite.IisSettings;
		}
		else if (context != null)
		{
			result = SPClaimProviderManager.GetSettingsForContext(SPAlternateUrl.ContextUri);
		}
		return result;
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	public static SelectionList CreateLogOnSelector(HttpContext context)
	{
		SelectionList selectionList = new SelectionList();
		SPIisSettings iisSettings = GetIisSettings(context);
		if (iisSettings.ClaimsAuthenticationProviders != null)
		{
			foreach (SPAuthenticationProvider claimsAuthenticationProvider in iisSettings.ClaimsAuthenticationProviders)
			{
				MobileListItem mobileListItem = new MobileListItem(claimsAuthenticationProvider.DisplayName, claimsAuthenticationProvider.Name);
				if (claimsAuthenticationProvider.Name.Equals("Forms"))
				{
					mobileListItem.Selected = true;
				}
				selectionList.Items.Add(mobileListItem);
			}
		}
		if (selectionList.Items.Count > 0 && selectionList.SelectedIndex == -1)
		{
			selectionList.SelectedIndex = 0;
		}
		return selectionList;
	}

	public static SPAuthenticationProvider GetClaimsAuthenticationProvider(string provider, HttpContext context)
	{
		if (string.IsNullOrEmpty(provider))
		{
			throw new ArgumentNullException(provider);
		}
		SPIisSettings iisSettings = GetIisSettings(context);
		if (iisSettings.ClaimsAuthenticationProviders != null)
		{
			return iisSettings.GetClaimsAuthenticationProvider(provider);
		}
		return null;
	}

	public static void RemoveWssAuthCookies()
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			return;
		}
		string value = string.Empty;
		if (current.Request.Browser["supportsEmptyStringInCookieValue"] == "false")
		{
			value = "NoCookie";
		}
		HttpCookie httpCookie = current.Request.Cookies[SPSecurity.CookieWssKeepSessionAuthenticated];
		if (httpCookie != null)
		{
			httpCookie.Value = value;
			if (!SPFarm.CheckFlag((ServerDebugFlags)114))
			{
				Uri contextUri = SPAlternateUrl.ContextUri;
				if (contextUri != null && string.Equals(Uri.UriSchemeHttps, contextUri.Scheme, StringComparison.OrdinalIgnoreCase))
				{
					httpCookie.Secure = true;
				}
				httpCookie.HttpOnly = true;
			}
			current.Response.Cookies.Remove(SPSecurity.CookieWssKeepSessionAuthenticated);
			current.Response.Cookies.Add(httpCookie);
		}
		HttpCookie httpCookie2 = current.Request.Cookies[SPSecurity.CookieWssKeepAuthenticated];
		if (httpCookie2 == null)
		{
			return;
		}
		httpCookie2.Value = value;
		httpCookie2.Expires = new DateTime(1970, 1, 1);
		if (!SPFarm.CheckFlag((ServerDebugFlags)114))
		{
			Uri contextUri2 = SPAlternateUrl.ContextUri;
			if (contextUri2 != null && string.Equals(Uri.UriSchemeHttps, contextUri2.Scheme, StringComparison.OrdinalIgnoreCase))
			{
				httpCookie2.Secure = true;
			}
			httpCookie2.HttpOnly = true;
		}
		current.Response.Cookies.Remove(SPSecurity.CookieWssKeepAuthenticated);
		current.Response.Cookies.Add(httpCookie2);
	}

	internal static bool SPMobileShouldBeBypassedForCurrentRequest()
	{
		if (SPUtility.ContextCompatibilityLevel < 15)
		{
			SPFeature sPFeature = SPContext.Current.Web.Features[siteDesignerFeatureGuid];
			if (sPFeature != null)
			{
				return true;
			}
			return false;
		}
		if (SPUtility.IsAppWebUrl1(SPAlternateUrl.ContextUri, verifyAppDomain: true))
		{
			return true;
		}
		HttpContext current = HttpContext.Current;
		SPWeb contextWeb = SPControl.GetContextWeb(current);
		if (contextWeb == null)
		{
			return false;
		}
		if (SPRequestParameterUtility.QueryStringEquals(current.Request, "mbypass", "1", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		bool flag = null != contextWeb.Features[FeatureIds.MBrowserRedirect];
		if (!flag)
		{
			return string.IsNullOrEmpty(SPTouchAppHelper.GetTouchAppUrl(contextWeb, current.Request));
		}
		if (flag)
		{
			SetSPMobileCookieValue(current, "1", isDelete: false);
			return false;
		}
		SetSPMobileCookieValue(current, "-1", isDelete: true);
		return true;
	}

	public static bool IsAutoMobileBrowserRedirectActive()
	{
		return IsAutoMobileBrowserRedirectActive(SPControl.GetContextWeb(HttpContext.Current));
	}

	internal static bool IsAutoMobileBrowserRedirectActive(SPWeb web)
	{
		return null != web.Features[FeatureIds.MBrowserRedirect];
	}

	internal static string GetXmlValue(XmlNode node, string name)
	{
		string result = null;
		if (node == null || string.IsNullOrEmpty(name))
		{
			return result;
		}
		try
		{
			result = node.Attributes[name].Value;
		}
		catch (NullReferenceException)
		{
		}
		return result;
	}

	internal static XmlDocument LoadMobileDocViewerXml(string filepath)
	{
		XmlDocument xmlDoc = new XmlDocument();
		SecurityContext.RunAsProcess(delegate
		{
			using FileStream inStream = File.OpenRead(filepath);
			xmlDoc.Load(inStream);
		});
		return xmlDoc;
	}

	internal static string AppendViewModeQueryString(string url, Microsoft.SharePoint.Mobile.WebControls.SPMobilePageViewMode pageViewMode)
	{
		string key = "ViewMode";
		string keyValue = pageViewMode.ToString();
		return AppendQueryString(url, key, keyValue);
	}

	internal static bool FCCheckResultProcess(FCCheckControl fccControl, Page Page, HttpContext Context)
	{
		FCCResultValue result = fccControl.Result;
		switch (result.Action)
		{
		case FCCAction.PushFCCJavaScript:
		{
			bool flag = AutoRedirectionEnabled(Context.Request.Browser);
			if ((!flag || (flag && (IsForceDesktopRequest(Context) || IsAjaxDeltaRequest(Context)))) && SPContext.Current.Web != null && SPContext.Current.Web.EnableMinimalDownload)
			{
				fccControl.ProcessPushFCCJavaScript(Context, Page, fSetDefaultCookie: false);
			}
			else
			{
				fccControl.ProcessPushFCCJavaScript(Context, Page);
			}
			return true;
		}
		case FCCAction.RedirectDirectly:
			Redirect(result.RediretUrl, SPRedirectFlags.DoNotEncodeUrl, Context);
			return true;
		default:
			return false;
		}
	}

	internal static void CreateImageChildControlAdv(string text, string url, ControlCollection controls)
	{
		if (string.IsNullOrEmpty(url))
		{
			return;
		}
		if (controls == null)
		{
			throw new ArgumentNullException("controls");
		}
		SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
		if (contextWeb == null)
		{
			ULS.SendTraceTag(811342u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileUtility.CreateImageChildControl(): %s is null.", contextWeb);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebException"));
		}
		string text2 = string.Empty;
		try
		{
			SPListItem listItemFields = contextWeb.GetListItemFields(url, "EncodedAbsThumbnailUrl", "ContentTypeId");
			text2 = GetThumbnailUrl(listItemFields);
		}
		catch (FileNotFoundException)
		{
		}
		catch (ArgumentException)
		{
		}
		catch (SPException)
		{
		}
		if (!string.IsNullOrEmpty(text2))
		{
			controls.Add(new Microsoft.SharePoint.Mobile.WebControls.SPMobileImage
			{
				ImageUrl = text2,
				AlternateText = text
			});
			return;
		}
		if (SPUrlUtility.IsUrlRelative(url))
		{
			url = contextWeb.Site.ServerUrl + '/' + url.TrimStart('/');
		}
		HyperLink hyperLink = new HyperLink();
		hyperLink.NavigateUrl = url;
		Microsoft.SharePoint.Mobile.WebControls.SPMobileImage sPMobileImage = new Microsoft.SharePoint.Mobile.WebControls.SPMobileImage();
		sPMobileImage.ImageUrl = url;
		sPMobileImage.AlternateText = text;
		sPMobileImage.CssClass = "mb-wp-image";
		hyperLink.Controls.Add(sPMobileImage);
		controls.Add(hyperLink);
	}

	internal static string GetMobileIconUrl(string fileName)
	{
		switch (GetFileExtension(fileName).ToUpperInvariant())
		{
		case "DOC":
		case "DOCM":
		case "DOCX":
		case "DOT":
		case "DOTM":
		case "DOTX":
		case "MHT":
		case "MHTML":
			return "/" + SPUtility.ContextLayoutsFolder + "/images/mb_word.png";
		case "POT":
		case "POTM":
		case "POTX":
		case "PPA":
		case "PPAM":
		case "PPS":
		case "PPSM":
		case "PPSX":
		case "PPT":
		case "PPTM":
		case "PPTX":
			return "/" + SPUtility.ContextLayoutsFolder + "/images/mb_ppt.png";
		case "ODC":
		case "XLA":
		case "XLAM":
		case "XLS":
		case "XLSB":
		case "XLSM":
		case "XLSX":
		case "XLT":
		case "XLTB":
		case "XLTM":
		case "XLTX":
			return "/" + SPUtility.ContextLayoutsFolder + "/images/mb_excel.png";
		case "ONE":
		case "ONEPKG":
		case "ONETOC2":
			return "/" + SPUtility.ContextLayoutsFolder + "/images/mb_onenote.png";
		case "ASP":
		case "ASPX":
		case "HTM":
		case "HTML":
			return "/" + SPUtility.ContextLayoutsFolder + "/images/mb_page.png";
		case "XML":
			return "/" + SPUtility.ContextLayoutsFolder + "/images/mb_xml.png";
		case "BMP":
		case "DIB":
		case "GIF":
		case "JFIF":
		case "JIF":
		case "JPG":
		case "JPE":
		case "JPEG":
		case "PNG":
		case "TIF":
		case "TIFF":
			return "/" + SPUtility.ContextLayoutsFolder + "/images/mb_picture.png";
		case "TXT":
			return "/" + SPUtility.ContextLayoutsFolder + "/images/mb_text.png";
		case "AVI":
		case "WMV":
			return "/" + SPUtility.ContextLayoutsFolder + "/images/mb_video.png";
		case "WAV":
		case "WMA":
		case "MP3":
			return "/" + SPUtility.ContextLayoutsFolder + "/images/mb_audio.png";
		default:
			return "/" + SPUtility.ContextLayoutsFolder + "/images/mb_file.png";
		}
	}

	internal static string GetCurrentUserName(HttpContext Context)
	{
		string text = HttpContext.Current.User.Identity.Name;
		IIdentity identity = HttpContext.Current.User.Identity;
		IClaimsIdentity val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		if (val != null)
		{
			text = val.GetDisplayName();
		}
		else
		{
			string fullNameFromLogin = SPUtility.GetFullNameFromLogin(SPControl.GetContextSite(Context), text);
			if (!string.IsNullOrEmpty(fullNameFromLogin))
			{
				text = fullNameFromLogin;
			}
		}
		return text;
	}

	internal static bool IsMobileShellNavBarEnabled()
	{
		bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MobileShellNavBar);
		bool result = SPFarm.Local.InitializationSettings.ContainsKey("TenantXP_ShellEndpointAddress");
		if (flag)
		{
			return result;
		}
		return false;
	}

	internal static void RegisterV1AppBarFiles(Control ctrl, Page page)
	{
		CssRegistration.Register("mblappbar.css");
		CssRegistration.Register("mblsuitenav.css");
		ScriptLink.RegisterScriptAfterUI(ctrl, page, "mblappbar.js", localizable: false, defer: false);
		ScriptLink.RegisterScriptAfterUI(ctrl, page, "mblsuitenav.js", localizable: false, defer: false);
	}

	internal static bool IsMobileMDSNavigationBugFixEnabled()
	{
		if (SPContext.Current != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MobileMDSNavigationBugFix);
		}
		return false;
	}
}
