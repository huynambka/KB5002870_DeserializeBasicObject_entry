using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Publishing.WebControls;

internal static class ConsoleUtilities
{
	internal const string JavascriptHead = "javascript:";

	internal const string MailToHead = "mailto:";

	internal const string NewsHead = "news:";

	internal const string AlreadyCheckedOutError = "AlreadyCheckedOut";

	internal const string NoUpdatesOnGetError = "NoUpdatesOnGetRequest";

	internal const string NoBackToEditMode = "NoBackButtonToEditMode";

	internal const string EditModeLockedByWorkflow = "EditModeLockedByWorkflow";

	internal const string PagePreview = "PagePreview";

	internal const string AuthoringError = "AuthoringError";

	internal const string PageView = "PageView";

	internal const string SharedView = "Shared";

	internal const string PersonalView = "Personal";

	internal const string WPModeFormFieldId = "MSOWebPartPage_Shared";

	internal const string WPModeFormFieldShared = "1";

	internal const string WPModeFormFieldUser = "0";

	internal const string CurrentConsoleError = "CurrentConsoleError";

	internal const string CurrentConsoleMessage = "CurrentConsoleMessage";

	internal const string CurrentConsoleReminder = "CurrentConsoleReminder";

	internal const string FormContextField = "MSOAuthoringConsole_FormContext";

	internal const string WorkflowEditContextField = "MSOAC_EditDuringWorkflow";

	internal const string WssHiddenField = "owshiddenversion";

	internal const string AnchorId = "_anchor";

	internal const string DiffAnchorId = "_diffanchor";

	internal const string DisplayModeKey = "DisplayMode";

	internal const string ControlModeKey = "ControlMode";

	internal const string ToolPaneViewKey = "ToolPaneView";

	internal const string DisplayModeValueDisplay = "Display";

	internal const string DisplayModeValueDesign = "Design";

	internal const string ControlModeValueEdit = "Edit";

	internal const string ControlModeValueDisplay = "Display";

	internal const string WebResource = "WebResource.axd";

	internal const string WssJavascriptSwitchToDesignModeTrue = "1";

	internal const string WssJavascriptSwitchToDesignModeFalse = "0";

	internal const string CmsJavascriptSwitchToFormEditModeTrue = "1";

	internal const string CmsJavascriptSwitchToFormEditModeFalse = "0";

	internal const PersonalizationScope DefaultScope = PersonalizationScope.Shared;

	internal const int MenuTruncateLength = 41;

	internal const string CheckoutPawnIdSuffix = "ConsoleCheckoutPawn";

	public static SPListItem ContextualListItem
	{
		get
		{
			try
			{
				SPListItem listItem = SPContext.Current.ListItem;
				object value = default(object);
				if (listItem != null && ((!SPContext.Current.GetValueFromPageData("ID", ref value)) ? ((SPItem)listItem).ID : Convert.ToInt32(value, CultureInfo.InvariantCulture)) == 0)
				{
					return null;
				}
				return listItem;
			}
			catch (SPException)
			{
				return null;
			}
		}
	}

	public static ICachedListItem ContextualListItemCached
	{
		get
		{
			try
			{
				ICachedObjectFactory objectFactory = CacheManagerFactory.GetManagerForContextSite().ObjectFactory;
				if (string.IsNullOrEmpty(SPContext.Current.ListItemServerRelativeUrl) || objectFactory == null)
				{
					return null;
				}
				ICachedListItem cachedListItem = objectFactory.CreateListItemFromUrl(SPContext.Current.ListItemServerRelativeUrl, SPContext.Current.Web, enableCheckedOutItem: true);
				if (cachedListItem != null && cachedListItem.ListItemId != 0)
				{
					return cachedListItem;
				}
				return null;
			}
			catch (SPException)
			{
				return null;
			}
		}
	}

	public static ICachedArea ContextualAreaCached
	{
		get
		{
			try
			{
				PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(ContextualWeb);
				if (publishingWeb != null)
				{
					ICachedObjectFactory objectFactory = CacheManagerFactory.GetManagerForContextSite().ObjectFactory;
					return objectFactory.CreateObject(publishingWeb);
				}
				return null;
			}
			catch (SPException)
			{
				return null;
			}
		}
	}

	public static SPFile ContextualFile
	{
		get
		{
			try
			{
				SPListItem contextualListItem = ContextualListItem;
				if (contextualListItem != null)
				{
					return SPContext.Current.File;
				}
				return null;
			}
			catch (SPException)
			{
				return null;
			}
		}
	}

	public static SPList ContextualList => SPContext.GetContext(HttpContext.Current).List;

	public static SPWeb ContextualWeb => SPContext.GetContext(HttpContext.Current).Web;

	public static SPSite ContextualSite => SPContext.GetContext(HttpContext.Current).Site;

	public static SPUser ContextualUser => ContextualWeb.CurrentUser;

	public static string DefaultPageUrl => getDefaultPageUrl(webRelative: false);

	public static string WebRelativeDefaultPageUrl => getDefaultPageUrl(webRelative: true);

	public static SPControlMode FormContextMode
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return PageUtility.FormContextMode;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			PageUtility.FormContextMode = value;
		}
	}

	public static string DeadLink => "javascript:";

	public static bool CheckPermissions(SPBasePermissions permission)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (SPContext.Current.ContextPageInfo != null && SPContext.Current.ContextPageInfo.BasePermissions.HasValue)
		{
			SPBasePermissions value = SPContext.Current.ContextPageInfo.BasePermissions.Value;
			return (SPBasePermissions)(value & permission) == permission;
		}
		return false;
	}

	public static PersonalizationScope ContextualPersonalizationScope(Page currentPage)
	{
		WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(currentPage);
		return currentWebPartManager.Personalization.Scope;
	}

	public static bool IsFormPage(Page page)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		bool flag = CommonUtilities.IsLayoutsUrl(CommonUtilities.CurrentUri.AbsolutePath);
		SPWebPartManager val = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(page);
		bool result = val != null && ((WebPartManager)(object)val).WebParts != null && ((WebPartManager)(object)val).WebParts.Count == 1 && ((WebPartManager)(object)val).WebParts[0] is ListFormWebPart;
		if (!flag)
		{
			return result;
		}
		return true;
	}

	public static bool IsMasterPageGalleryUrlForSite()
	{
		return IsMasterPageGalleryUrlForSite(CommonUtilities.CurrentUri);
	}

	private static bool IsMasterPageGalleryUrlForSite(Uri uri)
	{
		ICachedArea rootArea = CacheManagerFactory.GetManagerForContextSite().ObjectFactory.RootArea;
		string value = CommonUtilities.ConcatUrls(rootArea.Url, "_catalogs/masterpage");
		return uri.PathAndQuery.StartsWith(value, StringComparison.OrdinalIgnoreCase);
	}

	private static string getDefaultPageUrl(bool webRelative)
	{
		PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(ContextualWeb);
		ICacheManager manager = CacheManagerFactory.GetManager(ContextualSite);
		ICachedObjectFactory objectFactory = manager.ObjectFactory;
		ICachedArea cachedArea = objectFactory.CreateObject(publishingWeb);
		if (publishingWeb != null)
		{
			if (webRelative)
			{
				if (cachedArea != null && !string.IsNullOrEmpty(cachedArea.DefaultPageUrl))
				{
					return cachedArea.DefaultPageUrl;
				}
			}
			else if (!string.IsNullOrEmpty(publishingWeb.Url))
			{
				if (cachedArea != null && !string.IsNullOrEmpty(cachedArea.DefaultPageUrl))
				{
					return publishingWeb.Url + "/" + cachedArea.DefaultPageUrl;
				}
				return publishingWeb.Url;
			}
		}
		return string.Empty;
	}

	public static SPControlMode GetContextualFormModeFromPostedForm()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		SPControlMode val = (SPControlMode)0;
		if (HttpContext.Current != null)
		{
			HttpRequest request = HttpContext.Current.Request;
			if (IsDocLibListItem())
			{
				val = (SPControlMode)((!(request.Form.Get("MSOAuthoringConsole_FormContext") == "1")) ? 1 : 2);
			}
			if ((int)val == 1 && request.QueryString.Get("ControlMode") == "Edit")
			{
				val = (SPControlMode)2;
			}
		}
		return val;
	}

	public static bool AllowEditingDuringRunningWorkflow()
	{
		bool result = false;
		HttpContext current = HttpContext.Current;
		if (current != null)
		{
			result = current.Request.Form.Get("MSOAC_EditDuringWorkflow") == "1";
		}
		return result;
	}

	public static void CancelWorkflowAppropriately(SPWorkflow workflow, SPSite site)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		bool flag = false;
		try
		{
			Guid guid = new Guid("a938eabe-8db1-45b9-87cb-b930728afe10");
			foreach (SPWorkflowModification item in (SPBaseCollection)workflow.Modifications)
			{
				SPWorkflowModification val = item;
				if (object.Equals(val.TypeId, guid))
				{
					SPWorkflowManager workflowManager = site.WorkflowManager;
					workflowManager.ModifyWorkflow(workflow, val, (string)null);
					flag = true;
					break;
				}
			}
			ULS.SendTraceTag(947155763u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Simple cancellation on workflow: {0} for item: {1} ", workflow.AssociationId.ToString(), workflow.ParentItem.Url);
		}
		catch (ArgumentNullException)
		{
			flag = false;
		}
		catch (ArgumentException)
		{
			flag = false;
		}
		catch (SPException)
		{
			flag = false;
		}
		if (!flag)
		{
			SPWorkflowManager.CancelWorkflow(workflow);
			ULS.SendTraceTag(947155764u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "SPWorkflowManager.CancelWorkflow(), full cancellation on workflow: {0} for item: {1} ", workflow.AssociationId.ToString(), workflow.ParentItem.Url);
		}
	}

	public static bool IsCurrentlyInSomeEditMode(Page page)
	{
		return PageUtility.IsPageCurrentlyInSomeEditMode(page);
	}

	public static SPControlMode GetContextualControlMode(Page currentPage)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return PageUtility.GetContextualControlMode(currentPage);
	}

	internal static bool IsJavascriptUrl(string url)
	{
		return url.StartsWith("javascript:".ToUpperInvariant(), StringComparison.OrdinalIgnoreCase);
	}

	internal static bool IsMailtoUrl(string url)
	{
		return url.StartsWith("mailto:".ToUpperInvariant(), StringComparison.OrdinalIgnoreCase);
	}

	internal static bool IsNewsUrl(string url)
	{
		return url.StartsWith("news:".ToUpperInvariant(), StringComparison.OrdinalIgnoreCase);
	}

	internal static bool IsWebResourceUrl(string url)
	{
		return url.ToUpperInvariant().Contains("WebResource.axd".ToUpperInvariant());
	}

	internal static bool IsNewVariationSourceAvailable(ICachedPage cp)
	{
		if (cp != null && cp.CurrentSourcePageVersion != cp.ReconciledSourcePageVersion)
		{
			return true;
		}
		return false;
	}

	internal static bool IsVariationTargetPageAvailableToBeCreated(ICachedPage cp)
	{
		bool result = false;
		if (cp != null && cp.IsMarkedAsInVariationSourceHierarchy)
		{
			CachedVariationSettings cachedVariationSettings = CachedVariationSettings.CreateVariationSettings(ContextualSite);
			PublishingPage publishingPage = PublishingPage.GetPublishingPage(ContextualListItem);
			StringCollection variationPageUrls = publishingPage.VariationPageUrls;
			if (variationPageUrls.Count < checked(cachedVariationSettings.SpawnedLabels.Count - 1) && !cachedVariationSettings.UserConfiguredEnableAutoSpawn)
			{
				result = true;
			}
		}
		return result;
	}

	public static string WebPartModeSwitchingJavascript(Page currentPage, bool switchToDesign)
	{
		if (switchToDesign)
		{
			return WebPartOpenToolPaneJavascript(currentPage, 1);
		}
		return WebPartOpenToolPaneJavascript(currentPage, 0);
	}

	public static string WebPartOpenToolPaneJavascript(Page currentPage, int toolPaneID)
	{
		return WebPartOpenToolPaneJavascript(currentPage, toolPaneID, showWebPartDesignModeOnly: false);
	}

	public static string WebPartOpenToolPaneJavascript(Page currentPage, int toolPaneID, bool showWebPartDesignModeOnly)
	{
		if (currentPage != null)
		{
			HtmlForm form = currentPage.Form;
			if (form == null)
			{
				return "javascript:";
			}
			string name = form.Name;
			bool flag = 0 != toolPaneID;
			string encodedJavascriptValue = (flag ? "1" : "0");
			string encodedJavascriptValue2 = (flag ? "1" : "0");
			string encodedJavascriptValue3 = toolPaneID.ToString(CultureInfo.InvariantCulture);
			string text = SetFormFieldInJavascript(name, "MSOLayout_InDesignMode", encodedJavascriptValue);
			if (!showWebPartDesignModeOnly)
			{
				text += SetFormFieldInJavascript(name, "MSOAuthoringConsole_FormContext", encodedJavascriptValue2);
			}
			string encodedJavascriptValue4 = ((!flag) ? ("'" + WebPartManager.BrowseDisplayMode.Name + "'") : ("'" + WebPartManager.DesignDisplayMode.Name + "'"));
			text += SetFormFieldInJavascript(name, "MSOSPWebPartManager_DisplayModeName", encodedJavascriptValue4);
			if (1 != toolPaneID)
			{
				text += SetFormFieldInJavascript(name, "MSOTlPn_View", encodedJavascriptValue3);
			}
			return text;
		}
		return "javascript:";
	}

	internal static string SetFormFieldInJavascript(string formName, string fieldName, string encodedJavascriptValue)
	{
		return string.Format(CultureInfo.InvariantCulture, "if (document.forms['{0}']['{1}'] != null) document.forms['{0}']['{1}'].value = {2};", new object[3]
		{
			SPHttpUtility.EcmaScriptStringLiteralEncode(formName),
			fieldName,
			encodedJavascriptValue
		});
	}

	internal static string GetPageCheckedOutMessage(SPFile checkoutFile)
	{
		SPUser val = null;
		string userName = string.Empty;
		try
		{
			val = checkoutFile.CheckedOutByUser;
		}
		catch (SPException)
		{
			userName = CommonUtilities.GetCheckoutUserName(checkoutFile);
		}
		if (val != null)
		{
			return GetPageCheckedOutMessage(((SPPrincipal)val).LoginName, ((SPPrincipal)val).Name, val.Email);
		}
		return GetPageCheckedOutMessage(null, userName, null);
	}

	internal static string GetPageCheckedOutMessage(string userLoginName, string userName, string userEmail)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		string empty = string.Empty;
		ICachedListItem contextualListItemCached = ContextualListItemCached;
		if (contextualListItemCached != null)
		{
			string text = string.Empty;
			if ((int)contextualListItemCached.Level == 2)
			{
				text = ((!contextualListItemCached.ModerationStatusHasValue || (int)contextualListItemCached.ModerationStatus != 4) ? Resources.GetString((SPUtility.ContextCompatibilityLevel >= 15) ? "MessagePageCheckedOutToOtherUser15" : "MessagePageCheckedOutToOtherUser") : Resources.GetString("WarningPageCheckedOutWhileScheduled"));
			}
			else if ((int)contextualListItemCached.Level == 1)
			{
				text = Resources.GetString((SPUtility.ContextCompatibilityLevel >= 15) ? "MessagePageCheckedOutToOtherUser15" : "MessagePageCheckedOutToOtherUserPublishedVersion");
			}
			if (!string.IsNullOrEmpty(text))
			{
				if (string.IsNullOrEmpty(userName) && !string.IsNullOrEmpty(userLoginName))
				{
					userName = userLoginName;
				}
				string text2 = ",type=smtp";
				string text3 = string.Empty;
				if (!string.IsNullOrEmpty(userEmail))
				{
					text3 = SPHttpUtility.NoEncode(GetUserPawnMarkup(userEmail, "ConsoleCheckoutPawn" + text2));
				}
				return string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncode(text), new object[2]
				{
					SPHttpUtility.HtmlEncode(userName),
					text3
				});
			}
		}
		return empty;
	}

	internal static bool DoesUserHavePageListPermissions(SPBasePermissions permissionsToCheck)
	{
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(947549234u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "DoesUserHavePageListPermissions - Entering method.");
		SPWeb contextualWeb = ContextualWeb;
		if (contextualWeb == null)
		{
			ULS.SendTraceTag(947549235u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "DoesUserHavePageListPermissions - Current web is null.");
			return false;
		}
		if (!PublishingWeb.IsPublishingWeb(contextualWeb))
		{
			return false;
		}
		bool result = false;
		try
		{
			ULS.SendTraceTag(947549236u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "DoesUserHavePageListPermissions - Looking for list in Cache, fetching web.");
			ICacheManager manager = CacheManagerFactory.GetManager(ContextualSite);
			bool flag = false;
			string areaId = CachedAreaUtils.GetAreaId(contextualWeb);
			ICachedArea cachedArea = manager.ObjectFactory.TryGetObject<ICachedArea>(areaId);
			ULS.SendTraceTag(947549237u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "DoesUserHavePageListPermissions - Looked up web in cache.");
			if (cachedArea != null)
			{
				ICachedList cachedList = null;
				try
				{
					ULS.SendTraceTag(947549238u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "DoesUserHavePageListPermissions - looking for list in cache.");
					cachedList = cachedArea.GetChildListByGuid(cachedArea.PagesListId);
					ULS.SendTraceTag(947549239u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "DoesUserHavePageListPermissions - lookup for list completed.");
				}
				catch (SPException)
				{
					ULS.SendTraceTag(947549240u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "DoesUserHavePageListPermissions - lookup for list failed.");
				}
				if (cachedList != null)
				{
					ULS.SendTraceTag(947549241u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "DoesUserHavePageListPermissions - Checking permissions.");
					result = cachedList.UserHasRights(contextualWeb, permissionsToCheck);
					ULS.SendTraceTag(947549281u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "DoesUserHavePageListPermissions - Permissions checked.");
					flag = true;
				}
				else
				{
					ULS.SendTraceTag(947354232u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "Pages list cache permission check failed.  Pages list with this URL is missing: {0}", areaId + "/" + cachedArea.PagesListName);
				}
			}
			if (!flag)
			{
				ULS.SendTraceTag(947549282u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "DoesUserHavePageListPermissions - Did not find list in cache.");
				PublishingWeb publishingWeb = PublishingWeb.GetPublishingWeb(contextualWeb);
				SPList val = null;
				try
				{
					ULS.SendTraceTag(947549283u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "DoesUserHavePageListPermissions - Fetching pages list from web.");
					val = publishingWeb.PagesList;
				}
				catch (SPException)
				{
					ULS.SendTraceTag(947549284u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "DoesUserHavePageListPermissions - Couldn't find pages list in web.");
				}
				if (val != null)
				{
					result = ((SPSecurableObject)val).DoesUserHavePermissions(permissionsToCheck);
				}
				else
				{
					result = false;
					ULS.SendTraceTag(947354233u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Unexpected, "Pages list permission check failed.  The PublishingWeb.PagesList is not valid on web {0}", contextualWeb.Url);
				}
			}
		}
		catch (UnauthorizedAccessException)
		{
			result = false;
		}
		return result;
	}

	internal static string GeneratePageDetailsHyperlinkOpenTag(ICachedListItem myListItem, Page myPage, string cssClass, string controlId)
	{
		string text = SiteAdminUrls.GetUrl(SiteAdminPages.PageVersionInfo) + "?FileName=" + SPHttpUtility.UrlKeyValueEncode(myListItem.FileServerRelativePath.DecodedUrl) + "&PageView=" + SPHttpUtility.UrlKeyValueEncode((ContextualPersonalizationScope(myPage) == PersonalizationScope.Shared) ? "Shared" : "Personal");
		return "<a href=\"#\" id=\"" + HttpEncodingUtility.HtmlAttributeEncode(controlId + "_anchor") + "\" onclick=\"window.commonShowModalDialog('" + SPHttpUtility.UrlPathEncode(text, true, true) + "', 'dialogHeight: 380px; status: no; scroll: no; help: no', null, null)\" class=\"" + HttpEncodingUtility.HtmlAttributeEncode(cssClass) + "\" title=\"" + SPHttpUtility.HtmlEncode(Resources.GetFormattedString("ConsoleShowVersionInformationTooltip")) + "\">";
	}

	internal static string GeneratePageDetailsHyperlinkCloseTag()
	{
		return "</a>";
	}

	internal static string GenerateReminderAnchorTag(ConsoleNode node, Page page)
	{
		node.Page = page;
		string navigateUrl = node.NavigateUrl;
		if (IsJavascriptUrl(node.NavigateUrl))
		{
			string navigateUrl2 = navigateUrl + ";HideServerGeneratedMessage();";
			return GenerateActionAnchorTag(navigateUrl2, node.Text);
		}
		return GenerateActionAnchorTag(navigateUrl, node.Text);
	}

	internal static string GenerateActionAnchorTag(string navigateUrl, string displayText)
	{
		if (IsJavascriptUrl(navigateUrl))
		{
			return "<a href=\"#\" onClick=\"" + HttpEncodingUtility.HtmlAttributeEncode(navigateUrl) + "\">" + SPHttpUtility.HtmlEncode(displayText) + "</a>";
		}
		return "<a href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(navigateUrl, true, true)) + "\">" + SPHttpUtility.HtmlEncode(displayText) + "</a>";
	}

	internal static string GenerateActionAnchorTag(ConsoleNode node, Page page)
	{
		node.Page = page;
		return GenerateActionAnchorTag(node.NavigateUrl, node.Text);
	}

	internal static DateTime GetPageStartPublishDate(PublishingPage myPage, SPFile myFile)
	{
		if (myPage == null || myFile == null)
		{
			return DateTime.MinValue;
		}
		return GetPageStartPublishDate(myPage.StartDate, myFile.TimeLastModified);
	}

	internal static DateTime GetPageStartPublishDate(ICachedPage myPage)
	{
		if (myPage == null)
		{
			return DateTime.MinValue;
		}
		return GetPageStartPublishDate(myPage.StartDate, myPage.LastModifiedDate);
	}

	internal static DateTime GetPageStartPublishDate(DateTime startDate, DateTime lastModifiedDate)
	{
		if (!(startDate == ScheduledItem.ImmediateDate))
		{
			return startDate;
		}
		return lastModifiedDate;
	}

	internal static string GetPageStartPublishDateText(ICachedPage myPage)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		if (myPage == null)
		{
			return SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Resources.GetFormattedString("PageDetailsNoPublishDate"));
		}
		try
		{
			if ((int)myPage.Level == 1)
			{
				DateTime pageStartPublishDate = GetPageStartPublishDate(myPage);
				return SPHttpUtility.HtmlEncode(SPUtility.FormatDate(ContextualWeb, CorrectDate(pageStartPublishDate.ToLocalTime()), (SPDateFormat)0));
			}
			if (myPage.StartDate == DateTime.MinValue)
			{
				return SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Resources.GetFormattedString("PageDetailsNoPublishDate"));
			}
			if (ScheduledItem.IsImmediateStartDate(myPage.StartDate))
			{
				return SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Resources.GetFormattedString("PageDetailsPublishImmediately"));
			}
			return SPHttpUtility.HtmlEncode(SPUtility.FormatDate(ContextualWeb, CorrectDate(myPage.StartDate.ToLocalTime()), (SPDateFormat)0));
		}
		catch (ArgumentException)
		{
			return SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(Resources.GetFormattedString("PageDetailsNoPublishDate"));
		}
	}

	internal static void ShowError(Exception e, ConsoleError myError)
	{
		ConsoleError consoleError = null;
		consoleError = ((myError == null) ? new ConsoleError(e.Message) : myError);
		SetCurrentError(consoleError);
	}

	internal static ConsoleError GetCurrentError()
	{
		HttpContext current = HttpContext.Current;
		return current.Items["CurrentConsoleError"] as ConsoleError;
	}

	internal static ConsoleMessage GetCurrentMessage()
	{
		HttpContext current = HttpContext.Current;
		return current.Items["CurrentConsoleMessage"] as ConsoleMessage;
	}

	internal static ConsoleReminder GetCurrentReminder()
	{
		HttpContext current = HttpContext.Current;
		return current.Items["CurrentConsoleReminder"] as ConsoleReminder;
	}

	internal static void SetCurrentError(ConsoleError currentError)
	{
		HttpContext current = HttpContext.Current;
		current.Items["CurrentConsoleError"] = currentError;
	}

	internal static void SetCurrentMessage(ConsoleMessage currentMessage)
	{
		HttpContext current = HttpContext.Current;
		current.Items["CurrentConsoleMessage"] = currentMessage;
	}

	internal static void SetCurrentReminder(ConsoleReminder currentReminder)
	{
		HttpContext current = HttpContext.Current;
		current.Items["CurrentConsoleReminder"] = currentReminder;
	}

	internal static DateTime CorrectDate(DateTime dt)
	{
		if (dt != DateTime.MinValue)
		{
			return dt.ToUniversalTime();
		}
		return dt;
	}

	internal static bool GetIsSchedulingInformationValid()
	{
		bool result = true;
		string isSchedulingStateValidMessage = GetIsSchedulingStateValidMessage();
		if (!string.IsNullOrEmpty(isSchedulingStateValidMessage))
		{
			ShowError(null, new ConsoleError(SPHttpUtility.HtmlEncode(isSchedulingStateValidMessage)));
			result = false;
		}
		return result;
	}

	internal static string GetIsSchedulingStateValidMessage()
	{
		string result = null;
		ICachedListItem contextualListItemCached = ContextualListItemCached;
		if (contextualListItemCached != null && contextualListItemCached.IsScheduledItem)
		{
			if (contextualListItemCached.EndDate <= DateTime.UtcNow)
			{
				result = Resources.GetString("ErrorCannotPublishWithStaleEndDate");
			}
			else if (contextualListItemCached.EndDate <= contextualListItemCached.StartDate)
			{
				result = Resources.GetString("ErrorCannotPublishWithEndDatePriorToStart");
			}
		}
		return result;
	}

	internal static bool VerifyScheduledState()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		bool result = true;
		if (ScheduledItem.GetIsSchedulingEnabledOnList(ContextualList))
		{
			ICachedListItem contextualListItemCached = ContextualListItemCached;
			if (contextualListItemCached.IsScheduledItem && contextualListItemCached.ModerationStatusHasValue && (int)contextualListItemCached.ModerationStatus == 4 && contextualListItemCached.StartDate.AddMinutes(5.0) < DateTime.UtcNow)
			{
				ShowError(null, new ConsoleError(SPHttpUtility.HtmlEncode(Resources.GetString("ErrorSchedulingHasFailed"))));
				result = false;
			}
		}
		return result;
	}

	internal static string GetListItemVersion(SPListItem item)
	{
		if (item != null)
		{
			string text = "0";
			try
			{
				if (((SPItem)item)["owshiddenversion"] != null)
				{
					text = ((SPItem)item)["owshiddenversion"].ToString();
					ULS.SendTraceTag(913798968u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Got List Item Version = {0}, ListItem: {1}", text, item.Name);
				}
				return text;
			}
			catch (NullReferenceException)
			{
				ULS.SendTraceTag(913274164u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Got List Item Version nonexistent, ListItem: {0}", item.Name);
				return "0";
			}
		}
		ULS.SendTraceTag(913274165u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Got List Item Version, but item was null.");
		return string.Empty;
	}

	internal static string GetListItemVersion(ICachedListItem item)
	{
		if (item != null)
		{
			string text = "0";
			try
			{
				if (item["owshiddenversion"] != null)
				{
					text = item["owshiddenversion"].ToString();
					ULS.SendTraceTag(947549285u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Got List Item Version = {0}, ListItem: {1}", text, item.Title);
				}
				return text;
			}
			catch (NullReferenceException)
			{
				ULS.SendTraceTag(947549286u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Got List Item Version nonexistent, ListItem: {0}", item.Title);
				return "0";
			}
		}
		ULS.SendTraceTag(947549287u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Got List Item Version, but item was null.");
		return string.Empty;
	}

	internal static string GetRecordHoldStatusMessage(ICachedPage page)
	{
		string result = string.Empty;
		if (page != null)
		{
			if (page.IsOnHold)
			{
				if (page.IsLocked)
				{
					result = Resources.GetString("ConsoleMessageHoldBlocksEditAndDelete");
				}
				else if (page.IsDeleteBlocked)
				{
					result = Resources.GetString("ConsoleMessageHoldBlocksDelete");
				}
			}
			else if (page.IsRecord)
			{
				if (page.IsLocked)
				{
					result = Resources.GetString("ConsoleMessageRecordBlocksEditAndDelete");
				}
				else if (page.IsDeleteBlocked)
				{
					result = Resources.GetString("ConsoleMessageRecordBlocksDelete");
				}
			}
		}
		return result;
	}

	internal static void CleanRedirect(string url)
	{
		CleanRedirect(url, encodeUrl: true);
	}

	internal static void CleanRedirect(string url, bool encodeUrl)
	{
		CleanRedirect(url, encodeUrl, endResponse: false);
	}

	internal static void CleanRedirect(string url, bool encodeUrl, bool endResponse)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (url != null && url.Length > 0)
		{
			SPRedirectFlags val = (SPRedirectFlags)0;
			if (!endResponse)
			{
				val = (SPRedirectFlags)(val | 0x20);
			}
			if (!encodeUrl)
			{
				val = (SPRedirectFlags)(val | 0x40);
			}
			SPUtility.Redirect(RemoveAuthoringErrors(CleanDisplayModeUrl(url)), val, HttpContext.Current);
		}
		else
		{
			ULS.SendTraceTag(1718235761u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "CleanRedirect request to a null/empty URL.");
		}
	}

	internal static bool IsCheckedOutByOtherUser(SPFile file)
	{
		if (file == null)
		{
			return false;
		}
		SPUser val = null;
		try
		{
			val = file.CheckedOutByUser;
		}
		catch (SPException)
		{
			return true;
		}
		if (val != null)
		{
			return ((SPMember)val).ID != ((SPMember)ContextualUser).ID;
		}
		return false;
	}

	internal static bool IsCheckedOutByOtherUser()
	{
		return IsCheckedOutByOtherUser(ContextualListItemCached);
	}

	internal static bool IsCheckedOutByOtherUser(ICachedListItem item)
	{
		if (item == null || !item.IsCheckedOut)
		{
			return false;
		}
		return !IsCheckedOutToCurrentUser(item);
	}

	internal static bool IsCheckedOutToCurrentUser(SPFile file)
	{
		if (file == null)
		{
			return false;
		}
		SPUser val = null;
		bool catchAccessDeniedException = ContextualSite.CatchAccessDeniedException;
		try
		{
			ContextualSite.CatchAccessDeniedException = false;
			val = file.CheckedOutByUser;
		}
		catch (SPException)
		{
			return false;
		}
		catch (UnauthorizedAccessException)
		{
			return false;
		}
		finally
		{
			ContextualSite.CatchAccessDeniedException = catchAccessDeniedException;
		}
		if (val != null && ContextualUser != null)
		{
			return ((SPMember)val).ID == ((SPMember)ContextualUser).ID;
		}
		return false;
	}

	internal static bool IsCheckedOutToCurrentUser(ICachedListItem item)
	{
		if (item == null)
		{
			return false;
		}
		if (ContextualUser != null)
		{
			return item.CheckedOutByUserId == ((SPMember)ContextualUser).ID;
		}
		return false;
	}

	internal static bool IsCheckedOutToCurrentUser()
	{
		return IsCheckedOutToCurrentUser(ContextualListItemCached);
	}

	internal static bool IsDocLibListItem()
	{
		if (SPContext.Current.ListItem != null)
		{
			return SPContext.Current.ItemId != 0;
		}
		return false;
	}

	internal static bool IsNewListItem()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		if (SPContext.Current.ListItem != null && SPContext.Current.FormContext != null)
		{
			return (int)SPContext.Current.FormContext.FormMode == 3;
		}
		return false;
	}

	internal static bool IsDocLibListItem(ICachedListItem item)
	{
		if (item != null)
		{
			return item.ListItemId != 0;
		}
		return false;
	}

	internal static string RemoveAuthoringErrors(string url)
	{
		return RemoveQueryStringParameter(url, "AuthoringError");
	}

	internal static string RemoveQueryStringParameter(string url, string paramName)
	{
		string[] array = url.Split('?');
		string text = array[0];
		string text2 = string.Empty;
		if (array.Length > 1)
		{
			text2 = array[1];
		}
		string[] array2 = text2.Split('&');
		StringBuilder stringBuilder = new StringBuilder();
		string[] array3 = array2;
		foreach (string text3 in array3)
		{
			if (!text3.StartsWith(paramName + "=", StringComparison.OrdinalIgnoreCase) && text3.Length != 0)
			{
				stringBuilder.Append(text3 + "&");
			}
		}
		string text4 = stringBuilder.ToString().TrimEnd('&');
		if (text4.Length != 0)
		{
			text = text + "?" + text4;
		}
		return text;
	}

	internal static string AddQueryStringParameterToUrl(string url, string paramName, string paramValue)
	{
		string text = SPHttpUtility.UrlKeyValueEncode(paramName) + "=" + SPHttpUtility.UrlKeyValueEncode(paramValue);
		string[] array = url.Split('?');
		string text2 = array[0];
		string text3 = string.Empty;
		if (array.Length > 1)
		{
			text3 = array[1];
		}
		if (text3.Length == 0)
		{
			return url + "?" + text;
		}
		if (!text3.Contains(paramName))
		{
			return url + "&" + text;
		}
		string[] array2 = text3.Split('&');
		StringBuilder stringBuilder = new StringBuilder();
		string[] array3 = array2;
		foreach (string text4 in array3)
		{
			if (!text4.StartsWith(paramName + "=", StringComparison.OrdinalIgnoreCase) && text4.Length != 0)
			{
				stringBuilder.Append(text4 + "&");
			}
		}
		stringBuilder.Append(text);
		return text2 + "?" + stringBuilder.ToString();
	}

	internal static string DesignModeUrl(string url)
	{
		string url2 = AddQueryStringParameterToUrl(url, "ControlMode", "Edit");
		return AddQueryStringParameterToUrl(url2, "DisplayMode", "Design");
	}

	internal static string CleanDisplayModeUrl(string url)
	{
		string text = "DisplayMode";
		string text2 = "ToolPaneView";
		string text3 = "ControlMode";
		string[] array = url.Split('?');
		string text4 = array[0];
		string text5 = string.Empty;
		if (array.Length > 1)
		{
			text5 = array[1];
		}
		string[] array2 = text5.Split('&');
		StringBuilder stringBuilder = new StringBuilder();
		string[] array3 = array2;
		foreach (string text6 in array3)
		{
			if (!text6.StartsWith(text + "=", StringComparison.OrdinalIgnoreCase) && !text6.StartsWith(text2 + "=", StringComparison.OrdinalIgnoreCase) && !text6.StartsWith(text3 + "=", StringComparison.OrdinalIgnoreCase) && text6.Length != 0)
			{
				stringBuilder.Append(text6 + "&");
			}
		}
		if (stringBuilder.ToString().Length != 0)
		{
			text4 = text4 + "?" + stringBuilder.ToString();
		}
		return text4;
	}

	internal static string PreviewUrl(Uri url)
	{
		return AddQueryStringParameterToUrl(RemoveAuthoringErrors(CleanDisplayModeUrl(url.PathAndQuery)), "PagePreview", "true");
	}

	internal static string RemoveAllQueryStringParameters(string url)
	{
		return url.Split('?')[0].Split('#')[0];
	}

	internal static string GetUserPawnMarkup(string sipAddress, string suffix)
	{
		return "<span><img border=\"0\" height=\"12\" width=\"12\" src=\"/_layouts/images/imnhdr.gif\" onload=\"IMNRC('" + SPHttpUtility.EcmaScriptStringLiteralEncode(sipAddress) + "')\" ShowOfflinePawn=\"1\" alt=\"\" id=\"MWP_pawn_" + suffix + "\"/></span>";
	}

	internal static PersonalizationScope GetPersonalizationScopeFromCurrentPage()
	{
		PersonalizationScope personalizationScope = GetPersonalizationScopeFromCurrentFormFields();
		if (personalizationScope == PersonalizationScope.Shared)
		{
			personalizationScope = GetPersonalizationScopeFromCurrentQueryString();
		}
		return personalizationScope;
	}

	private static PersonalizationScope GetPersonalizationScopeFromCurrentFormFields()
	{
		string text = HttpContext.Current.Request.Form.Get("MSOWebPartPage_Shared");
		if (text == "0")
		{
			return PersonalizationScope.User;
		}
		if (text == "1")
		{
			return PersonalizationScope.Shared;
		}
		return PersonalizationScope.Shared;
	}

	internal static PersonalizationScope GetPersonalizationScopeFromCurrentQueryString()
	{
		return GetScopeFromString(SPHttpUtility.UrlKeyValueDecode(HttpContext.Current.Request.QueryString.Get("PageView")));
	}

	private static PersonalizationScope GetScopeFromString(string scopeParameter)
	{
		if (scopeParameter == "Personal")
		{
			return PersonalizationScope.User;
		}
		if (scopeParameter == "Shared")
		{
			return PersonalizationScope.Shared;
		}
		return PersonalizationScope.Shared;
	}

	internal static void InitializeFormMode(Page page)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(page);
		if (currentWebPartManager != null && currentWebPartManager.Personalization.Scope == PersonalizationScope.Shared)
		{
			FormContextMode = GetContextualFormModeFromPostedForm();
		}
	}
}
