using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Permissions;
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
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002182 RID: 8578
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public static class SPMobileUtility
	{
		// Token: 0x1700649B RID: 25755
		// (get) Token: 0x0601504C RID: 86092 RVA: 0x0081A081 File Offset: 0x00818281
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

		// Token: 0x0601504D RID: 86093 RVA: 0x0081A097 File Offset: 0x00818297
		internal static string GetViewFileNameForVersion(int compatibilityLevel)
		{
			if (compatibilityLevel < 15)
			{
				return "view.aspx";
			}
			return "viewa.aspx";
		}

		// Token: 0x0601504E RID: 86094 RVA: 0x0081A0A9 File Offset: 0x008182A9
		internal static string GetHomePageFileNameForVersion(int compatibilityLevel)
		{
			if (compatibilityLevel < 15)
			{
				return "mbllists.aspx";
			}
			return "mbllistsa.aspx";
		}

		// Token: 0x0601504F RID: 86095 RVA: 0x0081A0BB File Offset: 0x008182BB
		internal static string GetDispFormFileNameForVersion(int compatibilityLevel)
		{
			if (compatibilityLevel < 15)
			{
				return "dispform.aspx";
			}
			return "dispforma.aspx";
		}

		// Token: 0x06015050 RID: 86096 RVA: 0x0081A0CD File Offset: 0x008182CD
		internal static string GetEditFormFileNameForVersion(int compatibilityLevel)
		{
			if (compatibilityLevel < 15)
			{
				return "editform.aspx";
			}
			return "editforma.aspx";
		}

		// Token: 0x06015051 RID: 86097 RVA: 0x0081A0DF File Offset: 0x008182DF
		internal static string GetNewFormFileNameForVersion(int compatibilityLevel)
		{
			if (compatibilityLevel < 15)
			{
				return "newform.aspx";
			}
			return "newforma.aspx";
		}

		// Token: 0x06015052 RID: 86098 RVA: 0x0081A0F1 File Offset: 0x008182F1
		internal static string GetErrorPageFileNameForVersion(int compatibilityLevel)
		{
			if (compatibilityLevel < 15)
			{
				return "mblerror.aspx";
			}
			return "mblerrora.aspx";
		}

		// Token: 0x06015053 RID: 86099 RVA: 0x0081A104 File Offset: 0x00818304
		public static bool IsViewFieldExcluded(SPField field)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			return field.Type == SPFieldType.Attachments || field.Type == SPFieldType.CrossProjectLink || field.Type == SPFieldType.Recurrence || (field.Type == SPFieldType.Boolean && field.InternalName == "Confidential") || (field.Type == SPFieldType.Computed && !SPMobileUtility.IsSupportedComputedField(field));
		}

		// Token: 0x06015054 RID: 86100 RVA: 0x0081A16D File Offset: 0x0081836D
		internal static bool IsSupportedComputedField(SPField field)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			return field.Type == SPFieldType.Computed && SPMobileUtility.SupportedComputedFields.Contains(field.InternalName);
		}

		// Token: 0x06015055 RID: 86101 RVA: 0x0081A19C File Offset: 0x0081839C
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
			bool flag3 = view.Type == "HTML" || view.Type == "RECURRENCE" || view.Type == "CALENDAR";
			return flag2 && flag3;
		}

		// Token: 0x06015056 RID: 86102 RVA: 0x0081A291 File Offset: 0x00818491
		internal static bool SupportsMobileViewEdit(SPView view)
		{
			return !view.ReadOnlyView && SPMobileUtility.IsValidViewForMobile(view);
		}

		// Token: 0x06015057 RID: 86103 RVA: 0x0081A2A4 File Offset: 0x008184A4
		public static string GenerateInternalUrl(string url)
		{
			if (HttpContext.Current == null)
			{
				return string.Empty;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			return SPMobileUtility.GenerateInternalUrl(url, contextWeb);
		}

		// Token: 0x06015058 RID: 86104 RVA: 0x0081A2D0 File Offset: 0x008184D0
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
			string webRelativeUrlFromUrl = web.GetWebRelativeUrlFromUrl(url, false, false);
			return SPHttpUtility.UrlPathEncode(web.Url + '/' + webRelativeUrlFromUrl, true, true);
		}

		// Token: 0x06015059 RID: 86105 RVA: 0x0081A320 File Offset: 0x00818520
		internal static string UpdateQueryVariable(Uri targetUrl, string queryKey, string value)
		{
			return SPMobileUtility.UpdateQueryVariable(targetUrl, new KeyValuePair<string, string>[]
			{
				new KeyValuePair<string, string>(queryKey, value)
			});
		}

		// Token: 0x0601505A RID: 86106 RVA: 0x0081A350 File Offset: 0x00818550
		internal static string UpdateQueryVariable(Uri targetUrl, KeyValuePair<string, string>[] queryVariables)
		{
			string text = string.Empty;
			if (!string.IsNullOrEmpty(targetUrl.Query) && targetUrl.Query.Length > 0)
			{
				text = targetUrl.Query.Substring(1);
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string[] array = text.Split(new char[] { '&' });
			foreach (string text2 in array)
			{
				string[] array3 = text2.Split(new char[] { '=' });
				if (!string.IsNullOrEmpty(array3[0]))
				{
					dictionary[array3[0]] = ((array3.Length > 1) ? array3[1] : string.Empty);
				}
			}
			foreach (KeyValuePair<string, string> keyValuePair in queryVariables)
			{
				dictionary[keyValuePair.Key] = keyValuePair.Value;
			}
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (KeyValuePair<string, string> keyValuePair2 in dictionary)
			{
				stringBuilder.Append(flag ? "?" : "&");
				flag = false;
				stringBuilder.Append(keyValuePair2.Key).Append("=").Append(keyValuePair2.Value);
			}
			return Path.GetFileName(targetUrl.LocalPath) + stringBuilder.ToString();
		}

		// Token: 0x0601505B RID: 86107 RVA: 0x0081A4DC File Offset: 0x008186DC
		public static string GenerateExternalUri(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			string text = string.Empty;
			if (uri.IsAbsoluteUri)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
				if (contextWeb == null)
				{
					ULS.SendTraceTag(963016550U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileUtility.GenerateExternalUrl: %s is null.", new object[] { contextWeb });
					throw new SPException(SPResource.GetString("NoWebException", new object[0]));
				}
				text = contextWeb.GetServerRelativeUrlFromUrl(uri.AbsoluteUri, true, false);
			}
			else
			{
				text = uri.OriginalString;
			}
			return SPMobileUtility.GenerateExternalUrl(text);
		}

		// Token: 0x0601505C RID: 86108 RVA: 0x0081A570 File Offset: 0x00818770
		internal static string GenerateExternalUrl(string url)
		{
			SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(HttpContext.Current);
			if (null == contextWebApplication)
			{
				return string.Empty;
			}
			return SPMobileUtility.GenerateExternalUrl(url, contextWebApplication);
		}

		// Token: 0x0601505D RID: 86109 RVA: 0x0081A5A0 File Offset: 0x008187A0
		internal static string GenerateExternalUrl(string url, SPWebApplication webApplication)
		{
			if (url == null)
			{
				throw new ArgumentNullException("url");
			}
			if (!SPMobileUtility.IsExternalUrlZoneDefined(webApplication) || null == webApplication.AlternateUrls)
			{
				return string.Empty;
			}
			SPAlternateUrl responseUrl = webApplication.AlternateUrls.GetResponseUrl(webApplication.ExternalUrlZone.Value, true);
			if (responseUrl == null)
			{
				ULS.SendTraceTag(963016551U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileUtility.GenerateExternalUrl: %s is null.", new object[] { responseUrl });
				throw new SPException(SPResource.GetString("AlternateUrlForCrossFirewallAccessNotDefined", new object[0]));
			}
			return SPHttpUtility.UrlPathEncode(responseUrl.IncomingUrl + url, true, true);
		}

		// Token: 0x0601505E RID: 86110 RVA: 0x0081A640 File Offset: 0x00818840
		internal static bool IsExternalUrlZoneDefined(SPWebApplication webApplication)
		{
			if (null == webApplication)
			{
				throw new ArgumentNullException("webApplication");
			}
			return webApplication.ExternalUrlZone != null;
		}

		// Token: 0x0601505F RID: 86111 RVA: 0x0081A66F File Offset: 0x0081886F
		internal static int GetRowLimit(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			return SPMobileUtility.GetMobileConfigValueAsInt(web, "mobile_viewitemnumberlimit");
		}

		// Token: 0x1700649C RID: 25756
		// (get) Token: 0x06015060 RID: 86112 RVA: 0x0081A68A File Offset: 0x0081888A
		public static string DefaultStyleSheetTemplatePath
		{
			get
			{
				return "~/" + SPUtility.ContextControlTemplatesFolder + "/MobileDefaultStyleSheets.ascx";
			}
		}

		// Token: 0x06015061 RID: 86113 RVA: 0x0081A6A0 File Offset: 0x008188A0
		[Obsolete("Use SPMobileUtility.GetAppRootDirName() instead.")]
		public static string GetAppRootDirName(SPWeb web)
		{
			string text = "mobile_applicationrootdirectory";
			string text2 = SPMobileUtility.GetMobileConfigValue(web, text);
			if (string.IsNullOrEmpty(text2))
			{
				text2 = SPUtility.GetLayoutsFolder(web.Site) + "/mobile/";
			}
			return text2;
		}

		// Token: 0x06015062 RID: 86114 RVA: 0x0081A6DC File Offset: 0x008188DC
		public static string GetAppRootDirName()
		{
			string text = "mobile_applicationrootdirectory";
			string text2 = SPMobileUtility.GetWebConfigValue(text);
			if (string.IsNullOrEmpty(text2))
			{
				text2 = SPUtility.ContextLayoutsFolder + "/mobile/";
			}
			return text2;
		}

		// Token: 0x06015063 RID: 86115 RVA: 0x0081A710 File Offset: 0x00818910
		public static string GetApplicationPath()
		{
			SPContext context = SPContext.GetContext(HttpContext.Current);
			return SPMobileUtility.GetApplicationPath(context.Web);
		}

		// Token: 0x06015064 RID: 86116 RVA: 0x0081A733 File Offset: 0x00818933
		public static string GetApplicationPath(SPWeb web)
		{
			if (web == null)
			{
				return string.Empty;
			}
			return web.Url + "/" + SPMobileUtility.GetAppRootDirName();
		}

		// Token: 0x06015065 RID: 86117 RVA: 0x0081A754 File Offset: 0x00818954
		public static string GetShortApplicationPath()
		{
			SPContext context = SPContext.GetContext(HttpContext.Current);
			return SPMobileUtility.GetShortApplicationPath(context.Web);
		}

		// Token: 0x06015066 RID: 86118 RVA: 0x0081A778 File Offset: 0x00818978
		public static string GetShortApplicationPath(SPWeb web)
		{
			if (web != null)
			{
				Guid guid = new Guid("F41CC668-37E5-4743-B4A8-74D1DB3FD8A4");
				if (web.Features != null && web.Features[guid] != null)
				{
					return SPHttpUtility.UrlPathEncode(web.Url + "/m/", true, true);
				}
			}
			return null;
		}

		// Token: 0x06015067 RID: 86119 RVA: 0x0081A7C3 File Offset: 0x008189C3
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		internal static string GetControlIdFromHiddenVariables(MobilePage mobilePage)
		{
			if (mobilePage == null)
			{
				throw new ArgumentNullException("mobilePage");
			}
			return mobilePage.HiddenVariables["TargetControlId"] as string;
		}

		// Token: 0x06015068 RID: 86120 RVA: 0x0081A7E8 File Offset: 0x008189E8
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		internal static string GetPickedUpUserValue(MobilePage mobilePage)
		{
			if (mobilePage == null)
			{
				throw new ArgumentNullException("mobilePage");
			}
			string text = "PickedUpUserValue";
			return mobilePage.HiddenVariables[text] as string;
		}

		// Token: 0x06015069 RID: 86121 RVA: 0x0081A81C File Offset: 0x00818A1C
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		internal static void InsertAsFirstListItem(Microsoft.SharePoint.MobileControls.SPMobileSelectionList list, string itemText, string itemValue, int itemTextLimit)
		{
			MobileListItem mobileListItem = new MobileListItem
			{
				Text = SPMobileUtility.GetEllipsisString(itemText, itemTextLimit),
				Value = itemValue
			};
			if (list.Items.Contains(mobileListItem))
			{
				list.Items.Remove(mobileListItem);
			}
			mobileListItem.Selected = true;
			list.Items.Insert(0, mobileListItem);
		}

		// Token: 0x0601506A RID: 86122 RVA: 0x0081A874 File Offset: 0x00818A74
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		internal static void InsertAsFirstUserItem(Microsoft.SharePoint.MobileControls.SPMobileSelectionList list, string userFieldValue, int itemTextLimit)
		{
			string text = SPMobileUtility.ExtractUserName(userFieldValue);
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			SPMobileUtility.InsertAsFirstListItem(list, text, userFieldValue, itemTextLimit);
		}

		// Token: 0x0601506B RID: 86123 RVA: 0x0081A89C File Offset: 0x00818A9C
		internal static string ExtractUserName(string userFieldValue)
		{
			if (!string.IsNullOrEmpty(userFieldValue))
			{
				string text = ";#";
				StringSplitOptions stringSplitOptions = StringSplitOptions.RemoveEmptyEntries;
				string[] array = userFieldValue.Split(new string[] { text }, stringSplitOptions);
				if (array.Length == 2)
				{
					return array[1];
				}
			}
			return string.Empty;
		}

		// Token: 0x0601506C RID: 86124 RVA: 0x0081A8DC File Offset: 0x00818ADC
		internal static Control FindFieldControl(string id, ControlCollection roots)
		{
			Control control = null;
			foreach (object obj in roots)
			{
				Control control2 = (Control)obj;
				if (control2.Controls != null && control2.Controls.Count > 0)
				{
					control = SPMobileUtility.FindFieldControl(id, control2);
					if (control != null)
					{
						break;
					}
				}
			}
			return control;
		}

		// Token: 0x0601506D RID: 86125 RVA: 0x0081A950 File Offset: 0x00818B50
		internal static Control FindFieldControl(string id, Control parent)
		{
			if (string.IsNullOrEmpty(id) || parent == null)
			{
				return null;
			}
			Control control = null;
			foreach (object obj in parent.Controls)
			{
				Control control2 = (Control)obj;
				if (control2.ID != null && control2.ID.StartsWith(id, StringComparison.OrdinalIgnoreCase))
				{
					control = control2;
					break;
				}
				if (control2.Controls != null && control2.Controls.Count > 0)
				{
					control = SPMobileUtility.FindFieldControl(id, control2);
					if (control != null)
					{
						break;
					}
				}
			}
			return control;
		}

		// Token: 0x0601506E RID: 86126 RVA: 0x0081A9F0 File Offset: 0x00818BF0
		internal static Control FindControl(string id, Control parent)
		{
			if (string.IsNullOrEmpty(id) || parent == null)
			{
				return null;
			}
			Control control = null;
			foreach (object obj in parent.Controls)
			{
				Control control2 = (Control)obj;
				if (id.Equals(control2.ID))
				{
					control = control2;
					break;
				}
				if (control2.Controls != null && control2.Controls.Count > 0)
				{
					control = SPMobileUtility.FindControl(id, control2);
					if (control != null)
					{
						break;
					}
				}
			}
			return control;
		}

		// Token: 0x0601506F RID: 86127 RVA: 0x0081AA88 File Offset: 0x00818C88
		[Obsolete("Use SPList.MobileDefaultView instead.")]
		public static SPView GetMobileDefaultView(SPList list)
		{
			if (list == null)
			{
				return null;
			}
			SPView spview = null;
			foreach (object obj in list.LightweightViews)
			{
				SPView spview2 = (SPView)obj;
				if (spview2.MobileDefaultView)
				{
					spview = spview2;
					break;
				}
			}
			return spview;
		}

		// Token: 0x06015070 RID: 86128 RVA: 0x0081AAF0 File Offset: 0x00818CF0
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
			if (!parentList.ContentTypesEnabled)
			{
				return false;
			}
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

		// Token: 0x06015071 RID: 86129 RVA: 0x0081ABB4 File Offset: 0x00818DB4
		[Obsolete("Do not use this method since it is deprecated.")]
		public static SPView GetFirstMobileView(SPList list)
		{
			if (list == null)
			{
				return null;
			}
			SPView spview = null;
			foreach (object obj in list.LightweightViews)
			{
				SPView spview2 = (SPView)obj;
				if (spview2.MobileView)
				{
					spview = spview2;
					break;
				}
			}
			return spview;
		}

		// Token: 0x06015072 RID: 86130 RVA: 0x0081AC1C File Offset: 0x00818E1C
		[Obsolete("Use SPMobileUtility.GetMobileViewFromList instead.")]
		public static SPView GetValidMobileView(SPList list)
		{
			if (list == null)
			{
				return null;
			}
			SPView spview = SPMobileUtility.GetMobileDefaultView(list);
			if (spview == null)
			{
				spview = SPMobileUtility.GetFirstMobileView(list);
			}
			return spview;
		}

		// Token: 0x06015073 RID: 86131 RVA: 0x0081AC40 File Offset: 0x00818E40
		public static SPView GetMobileViewFromList(SPList list)
		{
			return SPMobileUtility.GetMobileViewFromList(list, SPContext.Current);
		}

		// Token: 0x06015074 RID: 86132 RVA: 0x0081AC50 File Offset: 0x00818E50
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
			if (!SPMobileUtility.IsViewExcluded(mobileDefaultView, context))
			{
				return mobileDefaultView;
			}
			return SPMobileUtility.GetFirstValidMobileView(list, context);
		}

		// Token: 0x06015075 RID: 86133 RVA: 0x0081ACB8 File Offset: 0x00818EB8
		private static SPView GetFirstValidMobileView(SPList list, SPContext context)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			foreach (object obj in list.LightweightViews)
			{
				SPView spview = (SPView)obj;
				if (!SPMobileUtility.IsViewExcluded(spview, context))
				{
					return spview;
				}
			}
			return null;
		}

		// Token: 0x06015076 RID: 86134 RVA: 0x0081AD28 File Offset: 0x00818F28
		public static string GetViewUrl(SPList list)
		{
			SPView mobileViewFromList = SPMobileUtility.GetMobileViewFromList(list, SPContext.Current);
			if (mobileViewFromList != null)
			{
				return SPMobileUtility.GetViewUrl(list, mobileViewFromList);
			}
			return string.Empty;
		}

		// Token: 0x06015077 RID: 86135 RVA: 0x0081AD54 File Offset: 0x00818F54
		public static string GetViewUrl(SPList list, SPView view)
		{
			SPContext context = SPContext.GetContext(HttpContext.Current);
			return SPMobileUtility.GetViewUrl(list, view, context, null);
		}

		// Token: 0x06015078 RID: 86136 RVA: 0x0081AD78 File Offset: 0x00818F78
		public static string GetViewUrl(SPList list, SPView view, SPFolder folder)
		{
			SPContext context = SPContext.GetContext(HttpContext.Current);
			return SPMobileUtility.GetViewUrl(list, view, context, folder);
		}

		// Token: 0x06015079 RID: 86137 RVA: 0x0081AD9C File Offset: 0x00818F9C
		public static string GetViewUrl(SPList list, SPView view, SPContext context, SPFolder folder)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			string text = SPMobileUtility.GetMobileViewPageUrl(list, view, context.Web);
			SPFolder spfolder = folder;
			if (spfolder == null && context != null && context.MobileContext != null)
			{
				spfolder = context.MobileContext.CurrentFolder;
			}
			if (spfolder != null && ((context != null) & (context.MobileContext != null)))
			{
				string rootFolderUrl = context.MobileContext.RootFolderUrl;
				if (!string.IsNullOrEmpty(rootFolderUrl) && !SPUtility.StsEndsWith(rootFolderUrl, spfolder.Url))
				{
					text = SPMobileUtility.AppendRootFolderQueryString(text, spfolder.ServerRelativeUrl);
				}
			}
			return text;
		}

		// Token: 0x0601507A RID: 86138 RVA: 0x0081AE2C File Offset: 0x0081902C
		internal static List<ISPCalendarItem> GetCalendarItem(SPView view, string strDate, string strUserId)
		{
			DefaultCalendarListAccessor defaultCalendarListAccessor = new DefaultCalendarListAccessor(view);
			Dictionary<string, string> entityParameter = CalendarListAccessor.GetEntityParameter(view.ParentList, strUserId);
			IEnumerable<ISPCalendarItem> enumerable = defaultCalendarListAccessor.Retrieve(strDate, "day", entityParameter);
			return new List<ISPCalendarItem>(enumerable);
		}

		// Token: 0x0601507B RID: 86139 RVA: 0x0081AE64 File Offset: 0x00819064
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

		// Token: 0x1700649D RID: 25757
		// (get) Token: 0x0601507C RID: 86140 RVA: 0x0081AF19 File Offset: 0x00819119
		internal static string ItemMobileRecurrentIcon
		{
			get
			{
				return "/" + SPUtility.ContextLayoutsFolder + "/images/mblrecurrence.gif";
			}
		}

		// Token: 0x1700649E RID: 25758
		// (get) Token: 0x0601507D RID: 86141 RVA: 0x0081AF2F File Offset: 0x0081912F
		internal static string ItemMobileRecurrentExceptionIcon
		{
			get
			{
				return "/" + SPUtility.ContextLayoutsFolder + "/images/recurEx.gif";
			}
		}

		// Token: 0x0601507E RID: 86142 RVA: 0x0081AF48 File Offset: 0x00819148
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
				Microsoft.SharePoint.MobileControls.SPMobileControlContainer spmobileControlContainer = new Microsoft.SharePoint.MobileControls.SPMobileControlContainer();
				templateByName.InstantiateIn(spmobileControlContainer);
				controls.Add(spmobileControlContainer);
			}
		}

		// Token: 0x0601507F RID: 86143 RVA: 0x0081AF8C File Offset: 0x0081918C
		internal static string GetPageUrl(string pageFileName, SPWeb web)
		{
			if (string.IsNullOrEmpty(pageFileName) || web == null)
			{
				return string.Empty;
			}
			string text = SPMobileUtility.GetApplicationPath(web) + pageFileName;
			return SPHttpUtility.UrlPathEncode(text, true, true);
		}

		// Token: 0x06015080 RID: 86144 RVA: 0x0081AFC0 File Offset: 0x008191C0
		internal static string GetUrlWithListId(string pageFileName, SPList list)
		{
			if (string.IsNullOrEmpty(pageFileName) || list == null)
			{
				return string.Empty;
			}
			string pageUrl = SPMobileUtility.GetPageUrl(pageFileName, list.ParentWeb);
			return SPMobileUtility.AppendListQueryString(pageUrl, list.ID);
		}

		// Token: 0x06015081 RID: 86145 RVA: 0x0081AFF8 File Offset: 0x008191F8
		internal static string AppendListItemId(string url, SPListItem item, SPContext context)
		{
			string itemId = SPMobileUtility.GetItemId(item, context);
			return SPMobileUtility.AppendItemQueryString(url, itemId);
		}

		// Token: 0x06015082 RID: 86146 RVA: 0x0081B014 File Offset: 0x00819214
		internal static string AppendViewModeQueryString(string url, Microsoft.SharePoint.MobileControls.SPMobilePageViewMode pageViewMode)
		{
			string text = "ViewMode";
			string text2 = pageViewMode.ToString();
			return SPMobileUtility.AppendQueryString(url, text, text2);
		}

		// Token: 0x06015083 RID: 86147 RVA: 0x0081B03C File Offset: 0x0081923C
		public static string GetFormUrl(PAGETYPE pagetype)
		{
			SPContext context = SPContext.GetContext(HttpContext.Current);
			return SPMobileUtility.GetFormUrl(context, pagetype);
		}

		// Token: 0x06015084 RID: 86148 RVA: 0x0081B05C File Offset: 0x0081925C
		public static string GetFormUrl(SPContext context, PAGETYPE pagetype)
		{
			if (context != null && context.MobileContext != null)
			{
				SPView view = context.MobileContext.View;
				SPItem spitem = ((pagetype == PAGETYPE.PAGE_EDITFORM || pagetype == PAGETYPE.PAGE_DISPLAYFORM) ? context.Item : null);
				return SPMobileUtility.GetFormUrl(view, null, spitem, context, pagetype);
			}
			return string.Empty;
		}

		// Token: 0x06015085 RID: 86149 RVA: 0x0081B0A2 File Offset: 0x008192A2
		public static string GetFormUrl(SPView view, SPItem item, SPContext context, PAGETYPE pagetype)
		{
			return SPMobileUtility.GetFormUrl(view, null, item, context, pagetype);
		}

		// Token: 0x06015086 RID: 86150 RVA: 0x0081B0B0 File Offset: 0x008192B0
		public static string GetFormUrl(SPView view, SPList list, SPItem item, SPContext context, PAGETYPE pagetype)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			list = list ?? view.ParentList;
			SPContentType spcontentType = list.ContentTypes[0];
			SPListItem splistItem = item as SPListItem;
			if (splistItem != null && splistItem.ContentType != null)
			{
				spcontentType = splistItem.ContentType;
			}
			string text = string.Empty;
			string serverRelativeFormPath = SPMobileUtility.GetServerRelativeFormPath(spcontentType, pagetype, context.Web);
			if (string.IsNullOrEmpty(serverRelativeFormPath))
			{
				return string.Empty;
			}
			text = context.Site.MakeFullUrl(serverRelativeFormPath);
			text = SPHttpUtility.UrlPathEncode(text, true, true);
			text = SPMobileUtility.AppendListQueryString(text, list.ID);
			if (view != null)
			{
				text = SPMobileUtility.AppendViewQueryString(text, view.ID);
			}
			SPFolder currentFolder = context.MobileContext.CurrentFolder;
			if (context.MobileContext.IsInSubFolder && currentFolder != null)
			{
				text = SPMobileUtility.AppendRootFolderQueryString(text, currentFolder.ServerRelativeUrl);
			}
			if (pagetype == PAGETYPE.PAGE_EDITFORM || pagetype == PAGETYPE.PAGE_DISPLAYFORM)
			{
				string itemId = SPMobileUtility.GetItemId(item, context);
				text = SPMobileUtility.AppendItemQueryString(text, itemId);
			}
			return text;
		}

		// Token: 0x06015087 RID: 86151 RVA: 0x0081B1A0 File Offset: 0x008193A0
		internal static string GetFullFormPath(SPContentType contentType, PAGETYPE pagetype, SPWeb web)
		{
			string serverRelativeFormPath = SPMobileUtility.GetServerRelativeFormPath(contentType, pagetype, web);
			if (string.IsNullOrEmpty(serverRelativeFormPath))
			{
				return string.Empty;
			}
			return SPHttpUtility.UrlPathEncode(web.Site.MakeFullUrl(serverRelativeFormPath), true, true);
		}

		// Token: 0x06015088 RID: 86152 RVA: 0x0081B1D8 File Offset: 0x008193D8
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
			string text = string.Empty;
			switch (pagetype)
			{
			case PAGETYPE.PAGE_DISPLAYFORM:
				text = contentType.MobileDisplayFormUrl;
				if (string.IsNullOrEmpty(text))
				{
					text = contentType.ParentList.MobileDefaultDisplayFormUrl;
				}
				else
				{
					text = contentType.Web.GetServerRelativeUrlFromUrl(text);
				}
				break;
			case PAGETYPE.PAGE_EDITFORM:
				text = contentType.MobileEditFormUrl;
				if (string.IsNullOrEmpty(text))
				{
					text = contentType.ParentList.MobileDefaultEditFormUrl;
				}
				else
				{
					text = contentType.Web.GetServerRelativeUrlFromUrl(text);
				}
				break;
			case PAGETYPE.PAGE_NEWFORM:
				text = contentType.MobileNewFormUrl;
				if (string.IsNullOrEmpty(text))
				{
					text = contentType.ParentList.MobileDefaultNewFormUrl;
				}
				else
				{
					text = contentType.Web.GetServerRelativeUrlFromUrl(text);
				}
				break;
			}
			return text;
		}

		// Token: 0x06015089 RID: 86153 RVA: 0x0081B2B0 File Offset: 0x008194B0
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
			if (SPMobileUtility.IsExceptionItem(item))
			{
				return false;
			}
			bool flag = false;
			if (context.ViewContext != null && context.ViewContext.View != null)
			{
				flag = context.ViewContext.View.RecurrenceRowset;
			}
			string text = "fRecurrence";
			bool booleanFieldValue = SPMobileUtility.GetBooleanFieldValue(item, text);
			string text2 = "MasterSeriesItemID";
			bool flag2 = SPMobileUtility.IsValidField(item, text2);
			return flag && booleanFieldValue && !flag2;
		}

		// Token: 0x0601508A RID: 86154 RVA: 0x0081B350 File Offset: 0x00819550
		internal static bool IsExceptionItem(SPItem item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			string text = "MasterSeriesItemID";
			bool flag = SPMobileUtility.IsValidField(item, text);
			bool flag2 = SPMobileUtility.IsValidField(item, "EventType");
			return flag && flag2 && (4 == (int)item["EventType"] || 3 == (int)item["EventType"]);
		}

		// Token: 0x0601508B RID: 86155 RVA: 0x0081B3B8 File Offset: 0x008195B8
		internal static string GenerateRecurrenceId(string itemId, DateTime dt, SPTimeZone timeZone, bool allDay)
		{
			if (string.IsNullOrEmpty(itemId) || timeZone == null)
			{
				return string.Empty;
			}
			DateTime dateTime = dt;
			if (!allDay)
			{
				dateTime = timeZone.LocalTimeToUTC(dt);
			}
			string text = SPUtility.CreateISO8601DateTimeFromSystemDateTime(dateTime);
			return itemId + ".0." + text;
		}

		// Token: 0x0601508C RID: 86156 RVA: 0x0081B3F8 File Offset: 0x008195F8
		internal static SPRecurrenceEventType GetRecurrenceEventType(SPItem item)
		{
			string text = "EventType";
			if (SPMobileUtility.IsValidField(item, text))
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				return (SPRecurrenceEventType)Convert.ToInt32(item[text], invariantCulture);
			}
			return SPRecurrenceEventType.Event_None;
		}

		// Token: 0x0601508D RID: 86157 RVA: 0x0081B42C File Offset: 0x0081962C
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

		// Token: 0x0601508E RID: 86158 RVA: 0x0081B47C File Offset: 0x0081967C
		public static bool IsValidTemplateName(string templateName)
		{
			return !string.IsNullOrEmpty(templateName) && SPControlTemplateManager.GetTemplateByName(templateName) != null;
		}

		// Token: 0x0601508F RID: 86159 RVA: 0x0081B494 File Offset: 0x00819694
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
				Microsoft.SharePoint.MobileControls.SPMobileControlContainer spmobileControlContainer = new Microsoft.SharePoint.MobileControls.SPMobileControlContainer
				{
					Weightless = weightless
				};
				template.InstantiateIn(spmobileControlContainer);
				controls.Add(spmobileControlContainer);
			}
		}

		// Token: 0x06015090 RID: 86160 RVA: 0x0081B4E4 File Offset: 0x008196E4
		internal static void InstantiateSeparatorTemplateAdv(string templateName, ControlCollection controls)
		{
			if (controls == null)
			{
				throw new ArgumentNullException("controls");
			}
			ITemplate template = ((!string.IsNullOrEmpty(templateName)) ? SPControlTemplateManager.GetTemplateByName(templateName) : null);
			if (template != null)
			{
				Microsoft.SharePoint.Mobile.WebControls.SPMobileControlContainer spmobileControlContainer = new Microsoft.SharePoint.Mobile.WebControls.SPMobileControlContainer();
				template.InstantiateIn(spmobileControlContainer);
				controls.Add(spmobileControlContainer);
			}
		}

		// Token: 0x06015091 RID: 86161 RVA: 0x0081B528 File Offset: 0x00819728
		public static bool GetBooleanFieldValue(SPItem item, string fieldName)
		{
			if (SPMobileUtility.IsValidField(item, fieldName))
			{
				bool flag = false;
				object obj = item[fieldName];
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				string text = Convert.ToString(obj, invariantCulture);
				bool flag2 = bool.TryParse(text, out flag);
				if (flag2)
				{
					return flag;
				}
			}
			return false;
		}

		// Token: 0x06015092 RID: 86162 RVA: 0x0081B568 File Offset: 0x00819768
		internal static IList<SPList> GetLists(SPWeb web, SPListTemplateType listType, int count)
		{
			int num = 0;
			List<SPList> list = null;
			if (web != null && count > 0)
			{
				list = new List<SPList>();
				foreach (object obj in web.Lists)
				{
					SPList splist = (SPList)obj;
					if (num >= count)
					{
						break;
					}
					if (splist.BaseTemplate == listType)
					{
						list.Add(splist);
						num++;
					}
				}
			}
			return list;
		}

		// Token: 0x06015093 RID: 86163 RVA: 0x0081B5E8 File Offset: 0x008197E8
		internal static SPList GetList(SPWeb web, SPListTemplateType listType)
		{
			IList<SPList> lists = SPMobileUtility.GetLists(web, listType, 1);
			if (lists != null && lists.Count > 0)
			{
				return lists[0];
			}
			return null;
		}

		// Token: 0x06015094 RID: 86164 RVA: 0x0081B614 File Offset: 0x00819814
		internal static SPList GetListFromCache(SPMobileContext context, SPListTemplateType listType)
		{
			SPListCollection cachedListCollection = SPMobileUtility.GetCachedListCollection(context);
			if (cachedListCollection != null)
			{
				foreach (object obj in cachedListCollection)
				{
					SPList splist = (SPList)obj;
					if (splist.BaseTemplate == listType)
					{
						return splist;
					}
				}
			}
			return null;
		}

		// Token: 0x06015095 RID: 86165 RVA: 0x0081B680 File Offset: 0x00819880
		private static SPListCollection GetCachedListCollection(SPMobileContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return context.CachedListCollection;
		}

		// Token: 0x06015096 RID: 86166 RVA: 0x0081B696 File Offset: 0x00819896
		internal static string GetBdcIdentity(SPItem item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			return Convert.ToString(item["BdcIdentity"], CultureInfo.InvariantCulture);
		}

		// Token: 0x06015097 RID: 86167 RVA: 0x0081B6BC File Offset: 0x008198BC
		public static string GetItemId(SPItem item, SPContext context)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			SPListItem splistItem = item as SPListItem;
			if (splistItem != null && splistItem.ParentList.HasExternalDataSource)
			{
				return SPMobileUtility.GetBdcIdentity(item);
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string text = Convert.ToString(item.ID, invariantCulture);
			bool flag = SPMobileUtility.NeedRecurrenceId(item, context);
			if (flag && context.RegionalSettings != null)
			{
				object obj = item["EventDate"];
				DateTime dateTime = Convert.ToDateTime(obj, invariantCulture);
				string text2 = "fAllDayEvent";
				bool booleanFieldValue = SPMobileUtility.GetBooleanFieldValue(item, text2);
				SPTimeZone timeZone = context.RegionalSettings.TimeZone;
				return SPMobileUtility.GenerateRecurrenceId(text, dateTime, timeZone, booleanFieldValue);
			}
			return text;
		}

		// Token: 0x06015098 RID: 86168 RVA: 0x0081B760 File Offset: 0x00819960
		internal static string GetViewId()
		{
			string text = "View";
			return SPMobileUtility.GetUrlKeyValue(HttpContext.Current, text);
		}

		// Token: 0x06015099 RID: 86169 RVA: 0x0081B77E File Offset: 0x0081997E
		internal static string GetSourceQueryString()
		{
			return SPMobileUtility.GetUrlKeyValue(HttpContext.Current, "Source");
		}

		// Token: 0x0601509A RID: 86170 RVA: 0x0081B790 File Offset: 0x00819990
		internal static Microsoft.SharePoint.MobileControls.SPMobilePageViewMode GetViewMode()
		{
			string text = "ViewMode";
			string urlKeyValue = SPMobileUtility.GetUrlKeyValue(HttpContext.Current, text);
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

		// Token: 0x0601509B RID: 86171 RVA: 0x0081B7E2 File Offset: 0x008199E2
		internal static string GetFilterFieldQueryString()
		{
			return SPMobileUtility.GetUrlKeyValue(HttpContext.Current, "FilterField");
		}

		// Token: 0x0601509C RID: 86172 RVA: 0x0081B7F3 File Offset: 0x008199F3
		internal static string GetFilterValueQueryString()
		{
			return SPMobileUtility.GetUrlKeyValue(HttpContext.Current, "FilterValue");
		}

		// Token: 0x0601509D RID: 86173 RVA: 0x0081B804 File Offset: 0x00819A04
		internal static string GetParentIdQueryString()
		{
			return SPMobileUtility.GetUrlKeyValue(HttpContext.Current, "ParentId");
		}

		// Token: 0x0601509E RID: 86174 RVA: 0x0081B815 File Offset: 0x00819A15
		internal static string GetViewIdQueryString()
		{
			return SPMobileUtility.GetUrlKeyValue(HttpContext.Current, "View");
		}

		// Token: 0x0601509F RID: 86175 RVA: 0x0081B826 File Offset: 0x00819A26
		internal static int GetCurrentPageNumber()
		{
			return SPMobileUtility.GetUrlKeyValueAsInt(HttpContext.Current, "CurrentPage");
		}

		// Token: 0x060150A0 RID: 86176 RVA: 0x0081B837 File Offset: 0x00819A37
		public static string GetUrlKeyValue(HttpContext context, string urlKey)
		{
			if (context != null && SPRequestParameterUtility.IsNotNull(context.Request))
			{
				return SPRequestParameterUtility.GetValue<string>(context.Request, urlKey);
			}
			return string.Empty;
		}

		// Token: 0x060150A1 RID: 86177 RVA: 0x0081B85C File Offset: 0x00819A5C
		public static int GetUrlKeyValueAsInt(HttpContext context, string urlKey)
		{
			string urlKeyValue = SPMobileUtility.GetUrlKeyValue(context, urlKey);
			if (!string.IsNullOrEmpty(urlKeyValue))
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				NumberStyles numberStyles = NumberStyles.None;
				int num = 0;
				bool flag = int.TryParse(urlKeyValue, numberStyles, invariantCulture, out num);
				if (flag)
				{
					return num;
				}
			}
			return -1;
		}

		// Token: 0x060150A2 RID: 86178 RVA: 0x0081B898 File Offset: 0x00819A98
		public static string GetNewFormUrl()
		{
			SPContext context = SPContext.GetContext(HttpContext.Current);
			return SPMobileUtility.GetNewFormUrl(context);
		}

		// Token: 0x060150A3 RID: 86179 RVA: 0x0081B8B6 File Offset: 0x00819AB6
		public static string GetNewFormUrl(SPContext context)
		{
			if (context != null && context.MobileContext != null)
			{
				return SPMobileUtility.GetNewFormUrl(context.MobileContext.View, context);
			}
			return string.Empty;
		}

		// Token: 0x060150A4 RID: 86180 RVA: 0x0081B8DA File Offset: 0x00819ADA
		public static string GetNewFormUrl(SPView view, SPContext context)
		{
			return SPMobileUtility.GetFormUrl(view, null, null, context, PAGETYPE.PAGE_NEWFORM);
		}

		// Token: 0x060150A5 RID: 86181 RVA: 0x0081B8E8 File Offset: 0x00819AE8
		public static string GetEditFormUrl()
		{
			SPContext context = SPContext.GetContext(HttpContext.Current);
			return SPMobileUtility.GetEditFormUrl(context);
		}

		// Token: 0x060150A6 RID: 86182 RVA: 0x0081B906 File Offset: 0x00819B06
		public static string GetEditFormUrl(SPContext context)
		{
			if (context == null || context.MobileContext == null)
			{
				return string.Empty;
			}
			return SPMobileUtility.GetEditFormUrl(context.MobileContext.View, context.Item, context);
		}

		// Token: 0x060150A7 RID: 86183 RVA: 0x0081B930 File Offset: 0x00819B30
		public static string GetEditFormUrl(SPView view, SPItem item, SPContext context)
		{
			return SPMobileUtility.GetFormUrl(view, null, item, context, PAGETYPE.PAGE_EDITFORM);
		}

		// Token: 0x060150A8 RID: 86184 RVA: 0x0081B93C File Offset: 0x00819B3C
		public static string GetDispFormUrl()
		{
			SPContext context = SPContext.GetContext(HttpContext.Current);
			return SPMobileUtility.GetDispFormUrl(context);
		}

		// Token: 0x060150A9 RID: 86185 RVA: 0x0081B95A File Offset: 0x00819B5A
		public static string GetDispFormUrl(SPContext context)
		{
			if (context == null || context.MobileContext == null)
			{
				return string.Empty;
			}
			return SPMobileUtility.GetDispFormUrl(context.MobileContext.View, context.Item, context);
		}

		// Token: 0x060150AA RID: 86186 RVA: 0x0081B984 File Offset: 0x00819B84
		public static string GetDispFormUrl(SPView view, SPItem item, SPContext context)
		{
			return SPMobileUtility.GetFormUrl(view, null, item, context, PAGETYPE.PAGE_DISPLAYFORM);
		}

		// Token: 0x060150AB RID: 86187 RVA: 0x0081B990 File Offset: 0x00819B90
		public static string GetDispFormUrl(SPListItem listItem)
		{
			SPContext context = SPContext.GetContext(HttpContext.Current);
			return SPMobileUtility.GetFormUrl(null, listItem.ParentList, listItem, context, PAGETYPE.PAGE_DISPLAYFORM);
		}

		// Token: 0x060150AC RID: 86188 RVA: 0x0081B9B8 File Offset: 0x00819BB8
		public static string GetMobileConfigValue(SPWeb web, string key)
		{
			string text = SPMobileUtility.GetWebPropertyValue(web, key);
			if (string.IsNullOrEmpty(text))
			{
				text = SPMobileUtility.GetWebConfigValue(key);
			}
			return text;
		}

		// Token: 0x060150AD RID: 86189 RVA: 0x0081B9E0 File Offset: 0x00819BE0
		public static int GetMobileConfigValueAsInt(SPWeb web, string key)
		{
			string mobileConfigValue = SPMobileUtility.GetMobileConfigValue(web, key);
			NumberStyles numberStyles = NumberStyles.AllowLeadingSign;
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			int num = 0;
			bool flag = int.TryParse(mobileConfigValue, numberStyles, invariantCulture, out num);
			if (flag)
			{
				return num;
			}
			return 0;
		}

		// Token: 0x060150AE RID: 86190 RVA: 0x0081BA14 File Offset: 0x00819C14
		public static string GetWebConfigValue(string key)
		{
			string text = string.Empty;
			try
			{
				text = ConfigurationManager.AppSettings[key];
				if (!string.IsNullOrEmpty(text))
				{
					text = text.Trim();
				}
			}
			catch (ArgumentOutOfRangeException)
			{
				text = string.Empty;
			}
			catch (NotSupportedException)
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x060150AF RID: 86191 RVA: 0x0081BA74 File Offset: 0x00819C74
		internal static int GetWebConfigValueAsInt(string key)
		{
			string webConfigValue = SPMobileUtility.GetWebConfigValue(key);
			NumberStyles numberStyles = NumberStyles.AllowLeadingSign;
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			int num = 0;
			bool flag = int.TryParse(webConfigValue, numberStyles, invariantCulture, out num);
			if (flag)
			{
				return num;
			}
			return 0;
		}

		// Token: 0x060150B0 RID: 86192 RVA: 0x0081BAA8 File Offset: 0x00819CA8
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

		// Token: 0x060150B1 RID: 86193 RVA: 0x0081BB18 File Offset: 0x00819D18
		public static string GetEllipsisString(string source, int length)
		{
			string @string = SPResource.GetString("MobileEllipsisSymbol", new object[0]);
			return SPMobileUtility.GetEllipsisString(source, length, @string);
		}

		// Token: 0x060150B2 RID: 86194 RVA: 0x0081BB40 File Offset: 0x00819D40
		public static string GetEllipsisString(string source, int length, string symbol)
		{
			string text = source;
			if (source != null && length > 0 && source.Length > length)
			{
				text = source.Substring(0, length) + symbol;
			}
			return text;
		}

		// Token: 0x060150B3 RID: 86195 RVA: 0x0081BB70 File Offset: 0x00819D70
		public static string GetErrorMessage(HttpContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			string text = context.Items["HttpHandlerSPMobileErrorText"] as string;
			return text ?? string.Empty;
		}

		// Token: 0x060150B4 RID: 86196 RVA: 0x0081BBAB File Offset: 0x00819DAB
		public static void SetErrorMessage(HttpContext context, string message)
		{
			if (context != null)
			{
				context.Items["HttpHandlerSPMobileErrorText"] = message;
			}
		}

		// Token: 0x060150B5 RID: 86197 RVA: 0x0081BBC4 File Offset: 0x00819DC4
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
			string text = SPUtility.BitsToString(regionalSettings.WorkDays, 7);
			int firstDayOfWeek = (int)regionalSettings.FirstDayOfWeek;
			int adjustHijriDays = (int)regionalSettings.AdjustHijriDays;
			if (calendar == SPCalendarType.None)
			{
				SPCalendarType calendarType = (SPCalendarType)regionalSettings.CalendarType;
			}
			SPTimeZone timeZone = regionalSettings.TimeZone;
			DateTime utcNow = DateTime.UtcNow;
			TimeSpan timeSpan = timeZone.UTCToLocalTime(utcNow).Subtract(utcNow);
			return new DateOptions(localeId.ToString(CultureInfo.InvariantCulture), calendar, text, (firstDayOfWeek >= 0) ? firstDayOfWeek.ToString(CultureInfo.InvariantCulture) : null, adjustHijriDays.ToString(CultureInfo.InvariantCulture), (timeZone.ID >= 0) ? timeSpan.ToString() : null, null);
		}

		// Token: 0x060150B6 RID: 86198 RVA: 0x0081BC94 File Offset: 0x00819E94
		internal static SPContentType GetDefaultContentType(SPList list)
		{
			if (list != null && list.Fields != null && list.ContentTypes != null && list.ContentTypes.Count > 0)
			{
				SPField fieldById = list.Fields.GetFieldById(SPBuiltInFieldId.ContentType, false);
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

		// Token: 0x060150B7 RID: 86199 RVA: 0x0081BD10 File Offset: 0x00819F10
		private static bool IsForceDesktopRequest(HttpContext context)
		{
			string userAgent = context.Request.UserAgent;
			if (userAgent.IndexOf("iPad", StringComparison.OrdinalIgnoreCase) != -1)
			{
				Match match = SPMobileUtility.IOSVersionRegex.Match(userAgent);
				int num;
				return match.Success && int.TryParse(match.Groups[1].Value, out num) && num >= 5;
			}
			return userAgent.IndexOf("Android", StringComparison.OrdinalIgnoreCase) != -1 && userAgent.IndexOf("Mobile", StringComparison.OrdinalIgnoreCase) == -1;
		}

		// Token: 0x060150B8 RID: 86200 RVA: 0x0081BD90 File Offset: 0x00819F90
		private static bool IsAjaxDeltaRequest(HttpContext context)
		{
			return SPMobileUtility.IsMobileMDSNavigationBugFixEnabled() && context != null && context.Request != null && context.Request.UrlReferrer != null && DeltaPage.IsMDSUrl(context.Request.UrlReferrer.AbsolutePath) && SPRequestParameterUtility.QueryStringEquals(context.Request, "AjaxDelta", "1", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x060150B9 RID: 86201 RVA: 0x0081BDF4 File Offset: 0x00819FF4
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

		// Token: 0x060150BA RID: 86202 RVA: 0x0081BE4C File Offset: 0x0081A04C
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
				text = SPMobileUtility.GetSPMobileCookieValue(context, "mobile");
			}
			if (text == "0")
			{
				num = 0;
				SPMobileUtility.SetSPMobileCookieValue(context, "0", false);
			}
			else if (text == "1" || (text != "0" && SPMobileUtility.AutoRedirectionEnabled(capabilities) && !SPMobileUtility.IsForceDesktopRequest(context)))
			{
				num = 1;
				if (text == "1")
				{
					SPMobileUtility.SetSPMobileCookieValue(context, "1", false);
				}
			}
			return num == 1;
		}

		// Token: 0x060150BB RID: 86203 RVA: 0x0081BF00 File Offset: 0x0081A100
		public static bool ShouldRenderInMobileContext(HttpContext context, HttpCapabilitiesBase capabilities, SPWeb contextWeb)
		{
			bool flag = SPMobileUtility.IsMobilePageRequest(context, capabilities);
			if (!flag)
			{
				flag = SPTouchAppHelper.IsClientSupportedByTouchApp(context, contextWeb);
			}
			if (flag)
			{
				flag = !SPMobileUtility.SPMobileShouldBeBypassedForCurrentRequest();
			}
			return flag;
		}

		// Token: 0x060150BC RID: 86204 RVA: 0x0081BF30 File Offset: 0x0081A130
		public static string GetSPMobileCookieValue(HttpContext context, string cookieName)
		{
			HttpCookie httpCookie = context.Request.Cookies[cookieName];
			if (httpCookie != null)
			{
				return httpCookie.Value;
			}
			return null;
		}

		// Token: 0x060150BD RID: 86205 RVA: 0x0081BF5C File Offset: 0x0081A15C
		public static void SetSPMobileCookieValue(HttpContext context, string value, bool isDelete)
		{
			HttpCookie httpCookie = context.Request.Cookies["mobile"];
			if (httpCookie != null)
			{
				if (isDelete)
				{
					httpCookie.Expires = DateTime.Now.AddDays(-1.0);
					context.Response.Cookies.Set(httpCookie);
					return;
				}
				if (httpCookie.Value != value)
				{
					httpCookie.Value = value;
					context.Response.Cookies.Set(httpCookie);
					return;
				}
			}
			else
			{
				HttpCookie httpCookie2 = new HttpCookie("mobile", value);
				if (context.Request.IsSecureConnection)
				{
					httpCookie2.Secure = true;
				}
				SPUtility.MarkCookieAsShareable(httpCookie2, true);
				context.Response.Cookies.Add(httpCookie2);
			}
		}

		// Token: 0x060150BE RID: 86206 RVA: 0x0081C012 File Offset: 0x0081A212
		internal static bool AutoRedirectionEnabled(HttpCapabilitiesBase capabilities)
		{
			if (capabilities == null)
			{
				throw new ArgumentNullException("capabilities");
			}
			return capabilities.IsMobileDevice;
		}

		// Token: 0x060150BF RID: 86207 RVA: 0x0081C028 File Offset: 0x0081A228
		internal static bool IsIExplorer(HttpCapabilitiesBase capabilities)
		{
			if (capabilities == null)
			{
				throw new ArgumentNullException("capabilities");
			}
			return capabilities.Browser.Contains("IE");
		}

		// Token: 0x060150C0 RID: 86208 RVA: 0x0081C048 File Offset: 0x0081A248
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		internal static bool RequiresViewportMetaTag(MobileCapabilities mobileCap)
		{
			return false;
		}

		// Token: 0x060150C1 RID: 86209 RVA: 0x0081C04B File Offset: 0x0081A24B
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		internal static bool TelephoneNumberDetectionDisabled(MobileCapabilities mobileCap)
		{
			return false;
		}

		// Token: 0x060150C2 RID: 86210 RVA: 0x0081C04E File Offset: 0x0081A24E
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		internal static bool ResponseCacheDisabled(MobileCapabilities mobileCap)
		{
			return false;
		}

		// Token: 0x060150C3 RID: 86211 RVA: 0x0081C054 File Offset: 0x0081A254
		internal static string UrlEncodeUnicode(string filename)
		{
			string text = HttpUtility.UrlEncodeUnicode(" ");
			string text2 = "%20";
			string text3 = HttpUtility.UrlEncodeUnicode(filename);
			return text3.Replace(text, text2);
		}

		// Token: 0x060150C4 RID: 86212 RVA: 0x0081C084 File Offset: 0x0081A284
		internal static string UrlDecodeUnicode(string filename)
		{
			return HttpUtility.UrlDecode(filename);
		}

		// Token: 0x060150C5 RID: 86213 RVA: 0x0081C09C File Offset: 0x0081A29C
		public static string UrlKeyValueEncode(string str)
		{
			bool flag = false;
			return SPMobileUtility.UrlKeyValueEncode(str, flag);
		}

		// Token: 0x060150C6 RID: 86214 RVA: 0x0081C0B2 File Offset: 0x0081A2B2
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
			return SPMobileUtility.UrlEncodeUnicode(str);
		}

		// Token: 0x060150C7 RID: 86215 RVA: 0x0081C0D7 File Offset: 0x0081A2D7
		public static bool Redirect(string url, SPRedirectFlags flags, HttpContext context)
		{
			return SPMobileUtility.Redirect(url, flags, context, null);
		}

		// Token: 0x060150C8 RID: 86216 RVA: 0x0081C0E4 File Offset: 0x0081A2E4
		private static string ApplyRedirectQueryStringIfRequired(HttpContext context, string url)
		{
			if (context.Request == null || context.Request.Browser["requiresPostRedirectionHandling"] != "true")
			{
				return url;
			}
			Page page = HttpContext.Current.Handler as Page;
			if (page != null && !page.IsPostBack)
			{
				return url;
			}
			int num = url.IndexOf("__redir=1", StringComparison.Ordinal);
			if (num == -1)
			{
				num = url.IndexOf('?');
				if (num >= 0)
				{
					url = url.Insert(num + 1, "__redir=1&");
				}
				else
				{
					url += "?__redir=1";
				}
			}
			return url;
		}

		// Token: 0x060150C9 RID: 86217 RVA: 0x0081C178 File Offset: 0x0081A378
		public static bool Redirect(string url, SPRedirectFlags flags, HttpContext context, string queryStrings)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			string text = null;
			bool flag = SPUtility.DetermineRedirectUrl(url, flags, context, queryStrings, out text);
			if (!flag)
			{
				return false;
			}
			bool flag2 = SPRedirectFlags.DoNotEndResponse == (flags & SPRedirectFlags.DoNotEndResponse);
			context.Response.Clear();
			text = SPMobileUtility.ApplyRedirectQueryStringIfRequired(context, text);
			context.Response.RedirectLocation = text;
			try
			{
				HttpBrowserCapabilities browser = context.Request.Browser;
				context.Response.StatusCode = (SPMobileUtility.Use303Redirect(browser) ? 303 : 302);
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

		// Token: 0x060150CA RID: 86218 RVA: 0x0081C22C File Offset: 0x0081A42C
		public static bool IsFileUploadSupported(HttpCapabilitiesBase capabilities)
		{
			return true;
		}

		// Token: 0x060150CB RID: 86219 RVA: 0x0081C22F File Offset: 0x0081A42F
		internal static bool Use303Redirect(HttpBrowserCapabilities capabilities)
		{
			return false;
		}

		// Token: 0x060150CC RID: 86220 RVA: 0x0081C234 File Offset: 0x0081A434
		public static string UrlKeyValueDecode(string str)
		{
			if (string.IsNullOrEmpty(str))
			{
				return string.Empty;
			}
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null || httpContext.Request == null || httpContext.Request.Browser == null)
			{
				return str;
			}
			return SPHttpUtility.UrlKeyValueDecode(str);
		}

		// Token: 0x060150CD RID: 86221 RVA: 0x0081C27C File Offset: 0x0081A47C
		internal static SPTimeZone GetCurrentTimeZone(HttpContext context)
		{
			SPContext context2 = SPContext.GetContext(context);
			if (context2 != null && context2.RegionalSettings != null)
			{
				return context2.RegionalSettings.TimeZone;
			}
			return null;
		}

		// Token: 0x060150CE RID: 86222 RVA: 0x0081C2A8 File Offset: 0x0081A4A8
		internal static string EncodePathAndQueryStrings(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				throw new ArgumentNullException("url");
			}
			string text = SPHttpUtility.UrlPathDecode(url, true);
			text = SPHttpUtility.UrlPathEncode(text, true, true);
			return SPMobileUtility.EncodeQueryStrings(text);
		}

		// Token: 0x060150CF RID: 86223 RVA: 0x0081C2E0 File Offset: 0x0081A4E0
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
				foreach (string text2 in nameValueCollection.AllKeys)
				{
					text = SPMobileUtility.AppendQueryString(text, text2, nameValueCollection[text2]);
				}
			}
			return text;
		}

		// Token: 0x060150D0 RID: 86224 RVA: 0x0081C360 File Offset: 0x0081A560
		internal static string AppendListQueryString(string url, Guid listGuid)
		{
			if (Guid.Empty.Equals(listGuid))
			{
				return url;
			}
			string text = "List";
			string text2 = Convert.ToString(listGuid, CultureInfo.InvariantCulture);
			return SPMobileUtility.AppendQueryString(url, text, text2);
		}

		// Token: 0x060150D1 RID: 86225 RVA: 0x0081C3A0 File Offset: 0x0081A5A0
		internal static string AppendViewQueryString(string url, Guid viewGuid)
		{
			if (Guid.Empty.Equals(viewGuid))
			{
				return url;
			}
			string text = "View";
			string text2 = Convert.ToString(viewGuid, CultureInfo.InvariantCulture);
			return SPMobileUtility.AppendQueryString(url, text, text2);
		}

		// Token: 0x060150D2 RID: 86226 RVA: 0x0081C3DE File Offset: 0x0081A5DE
		internal static string AppendItemQueryString(string url, string itemId)
		{
			return SPMobileUtility.AppendQueryString(url, "ID", itemId);
		}

		// Token: 0x060150D3 RID: 86227 RVA: 0x0081C3EC File Offset: 0x0081A5EC
		internal static string AppendRootFolderQueryString(string url, string rootFolder)
		{
			return SPMobileUtility.AppendQueryString(url, "RootFolder", rootFolder);
		}

		// Token: 0x060150D4 RID: 86228 RVA: 0x0081C3FC File Offset: 0x0081A5FC
		internal static string AppendUrlQueryString(string url, string pageUrl)
		{
			string webPartPageUrlKey = WebPartMobileUtility.WebPartPageUrlKey;
			return SPMobileUtility.AppendQueryString(url, webPartPageUrlKey, pageUrl);
		}

		// Token: 0x060150D5 RID: 86229 RVA: 0x0081C417 File Offset: 0x0081A617
		public static string AppendSourceQueryString(string url, string sourceUrl)
		{
			return SPMobileUtility.AppendQueryString(url, "Source", sourceUrl);
		}

		// Token: 0x060150D6 RID: 86230 RVA: 0x0081C428 File Offset: 0x0081A628
		internal static string AppendSourceQueryString(string url, string sourceUrl, int pageNumber)
		{
			Regex regex = new Regex(SPMobileUtility.CurrentPageQueryRegexString);
			string text = regex.Replace(sourceUrl, string.Empty);
			text = SPMobileUtility.AppendCurrentPageQueryString(text, pageNumber);
			return SPMobileUtility.AppendQueryString(url, "Source", text);
		}

		// Token: 0x060150D7 RID: 86231 RVA: 0x0081C464 File Offset: 0x0081A664
		public static string AppendMobileQueryString(string url, bool redirectToMobilePage)
		{
			string text = "Mobile";
			string text2 = (redirectToMobilePage ? "1" : "0");
			return SPMobileUtility.AppendQueryString(url, text, text2);
		}

		// Token: 0x060150D8 RID: 86232 RVA: 0x0081C490 File Offset: 0x0081A690
		internal static string TryAppendMobileQueryString(string url, bool redirectToMobilePage)
		{
			if (string.IsNullOrEmpty(url))
			{
				throw new ArgumentNullException("url");
			}
			SPWeb contextWeb = SPControl.GetContextWeb(HttpContext.Current);
			if (contextWeb == null)
			{
				ULS.SendTraceTag(1681422437U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileUtility.TryAppendMobileQueryString(): %s is null.", new object[] { contextWeb });
				throw new SPException(SPResource.GetString("NoWebException", new object[0]));
			}
			if (SPUtility.RedirectValidate(url, contextWeb))
			{
				string text = contextWeb.Site.Url + '/' + url;
				List<string> list = SPUtility.ExtractQueryStringKeys(new Uri(text));
				if (!list.Contains("Mobile", StringComparer.OrdinalIgnoreCase))
				{
					url = SPMobileUtility.AppendMobileQueryString(url, redirectToMobilePage);
					if (!list.Contains("Source") && SPMobileUtility.GetViewerForTheFile(url) != null)
					{
						url = SPMobileUtility.AppendSourceQueryString(url, SPMobileUtility.GetCurrentUrl());
					}
				}
			}
			return url;
		}

		// Token: 0x060150D9 RID: 86233 RVA: 0x0081C564 File Offset: 0x0081A764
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
				string[] array = anchorTag.Split(new char[] { '"' }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text in array)
				{
					if (flag)
					{
						string text2 = SPMobileUtility.TryAppendMobileQueryString(text, isMobile);
						return anchorTag.Replace(text, text2);
					}
					if (text.EndsWith(" href=", StringComparison.OrdinalIgnoreCase))
					{
						string text3 = ((num > 0) ? array[num - 1] : string.Empty);
						if (!text3.EndsWith("=", StringComparison.Ordinal))
						{
							flag = true;
						}
					}
					num++;
				}
			}
			return anchorTag;
		}

		// Token: 0x060150DA RID: 86234 RVA: 0x0081C620 File Offset: 0x0081A820
		internal static string AppendFilterFieldQueryString(string url, string filterField)
		{
			string text = "FilterField";
			return SPMobileUtility.AppendQueryString(url, text, filterField);
		}

		// Token: 0x060150DB RID: 86235 RVA: 0x0081C63C File Offset: 0x0081A83C
		internal static string AppendFilterValueQueryString(string url, string filterValue)
		{
			string text = "FilterValue";
			return SPMobileUtility.AppendQueryString(url, text, filterValue);
		}

		// Token: 0x060150DC RID: 86236 RVA: 0x0081C658 File Offset: 0x0081A858
		internal static string TryAppendFilterQueryStringsFromCurrentUrl(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				throw new ArgumentNullException("url");
			}
			string filterFieldQueryString = SPMobileUtility.GetFilterFieldQueryString();
			if (string.IsNullOrEmpty(filterFieldQueryString))
			{
				return url;
			}
			string filterValueQueryString = SPMobileUtility.GetFilterValueQueryString();
			string text = SPMobileUtility.AppendFilterFieldQueryString(url, filterFieldQueryString);
			return SPMobileUtility.AppendFilterValueQueryString(text, filterValueQueryString);
		}

		// Token: 0x060150DD RID: 86237 RVA: 0x0081C6A0 File Offset: 0x0081A8A0
		internal static string TryAppendParentIdQueryStringsFromCurrentUrl(string url)
		{
			if (string.IsNullOrEmpty(url))
			{
				throw new ArgumentNullException("url");
			}
			string parentIdQueryString = SPMobileUtility.GetParentIdQueryString();
			if (string.IsNullOrEmpty(parentIdQueryString))
			{
				return url;
			}
			return SPMobileUtility.AppendQueryString(url, "ParentId", parentIdQueryString);
		}

		// Token: 0x060150DE RID: 86238 RVA: 0x0081C6DC File Offset: 0x0081A8DC
		internal static string AppendCurrentPageQueryString(string url, int pageNumber)
		{
			if (pageNumber <= 0)
			{
				throw new ArgumentOutOfRangeException("pageNumber");
			}
			string text = "CurrentPage";
			string text2 = Convert.ToString(pageNumber, CultureInfo.InvariantCulture);
			return SPMobileUtility.AppendQueryString(url, text, text2);
		}

		// Token: 0x060150DF RID: 86239 RVA: 0x0081C714 File Offset: 0x0081A914
		internal static string AppendKeywordQueryString(string url, string keyword)
		{
			string text = "keyword";
			return SPMobileUtility.AppendQueryString(url, text, keyword);
		}

		// Token: 0x060150E0 RID: 86240 RVA: 0x0081C730 File Offset: 0x0081A930
		internal static string AppendRequestQueryStrings(string url)
		{
			HttpContext httpContext = HttpContext.Current;
			if (string.IsNullOrEmpty(url) || httpContext == null || httpContext.Request == null)
			{
				return url;
			}
			NameValueCollection queryString = httpContext.Request.QueryString;
			if (queryString == null)
			{
				return url;
			}
			List<string> list = SPUtility.ExtractQueryStringKeys(new Uri(url));
			list.Add("Mobile");
			string text = url;
			foreach (string text2 in queryString.AllKeys)
			{
				if (!list.Contains(text2))
				{
					text = SPMobileUtility.AppendQueryString(text, text2, queryString[text2]);
				}
			}
			return text;
		}

		// Token: 0x060150E1 RID: 86241 RVA: 0x0081C7C0 File Offset: 0x0081A9C0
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
			string urlAppendSymbol = SPMobileUtility.GetUrlAppendSymbol(url);
			return string.Concat(new string[]
			{
				url,
				urlAppendSymbol,
				key,
				"=",
				SPMobileUtility.UrlKeyValueEncode(keyValue)
			});
		}

		// Token: 0x060150E2 RID: 86242 RVA: 0x0081C81C File Offset: 0x0081AA1C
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

		// Token: 0x060150E3 RID: 86243 RVA: 0x0081C850 File Offset: 0x0081AA50
		internal static string GetCurrentUrl()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null || httpContext.Request == null)
			{
				return string.Empty;
			}
			return httpContext.Request.RawUrl;
		}

		// Token: 0x060150E4 RID: 86244 RVA: 0x0081C880 File Offset: 0x0081AA80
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
			SPFolder subFolder = SPMobileUtility.GetSubFolder(folderName, currentFolder);
			if (subFolder != null)
			{
				link = new Link();
				link.NavigateUrl = SPMobileUtility.GetViewUrl(list, view, subFolder);
				link.Text = folderName;
			}
			return link;
		}

		// Token: 0x060150E5 RID: 86245 RVA: 0x0081C8D4 File Offset: 0x0081AAD4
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
			foreach (object obj in currentFolder.SubFolders)
			{
				SPFolder spfolder = (SPFolder)obj;
				if (spfolder != null && spfolder.Name.Equals(folderName))
				{
					return spfolder;
				}
			}
			return null;
		}

		// Token: 0x060150E6 RID: 86246 RVA: 0x0081C95C File Offset: 0x0081AB5C
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		internal static void ApplyEllipsisRenderingOnText(ref Link targetLink, int textLengthLimit)
		{
			if (targetLink == null)
			{
				throw new ArgumentNullException("targetLink");
			}
			if (string.IsNullOrEmpty(targetLink.Text))
			{
				return;
			}
			targetLink.Text = SPMobileUtility.GetEllipsisString(targetLink.Text, textLengthLimit);
		}

		// Token: 0x060150E7 RID: 86247 RVA: 0x0081C990 File Offset: 0x0081AB90
		internal static bool ContainsWikiText(SPListItem item)
		{
			SPField wikiField = SPMobileUtility.GetWikiField(item);
			if (wikiField != null)
			{
				object obj = item["WikiField"];
				string fieldValueAsText = wikiField.GetFieldValueAsText(obj);
				string text = fieldValueAsText.Trim();
				return !string.IsNullOrEmpty(text);
			}
			return false;
		}

		// Token: 0x060150E8 RID: 86248 RVA: 0x0081C9D0 File Offset: 0x0081ABD0
		internal static bool ContainsWebPart(string pageUrl, SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			PersonalizationScope pageScope = SPMobileUtility.GetPageScope(HttpContext.Current);
			SPLimitedWebPartManager limitedWebPartManager = web.GetLimitedWebPartManager(pageUrl, pageScope);
			return limitedWebPartManager != null && limitedWebPartManager.WebParts.Count > 0;
		}

		// Token: 0x060150E9 RID: 86249 RVA: 0x0081CA14 File Offset: 0x0081AC14
		internal static string GetWikiFieldValueAsHtml(SPListItem item)
		{
			SPField wikiField = SPMobileUtility.GetWikiField(item);
			if (wikiField == null)
			{
				return null;
			}
			object obj = item["WikiField"];
			return wikiField.GetFieldValueAsHtml(obj);
		}

		// Token: 0x060150EA RID: 86250 RVA: 0x0081CA40 File Offset: 0x0081AC40
		internal static SPField GetWikiField(SPListItem item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			return item.Fields.GetFieldByInternalName("WikiField", false);
		}

		// Token: 0x060150EB RID: 86251 RVA: 0x0081CA64 File Offset: 0x0081AC64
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

		// Token: 0x060150EC RID: 86252 RVA: 0x0081CA94 File Offset: 0x0081AC94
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
			string text = web.Url + '/' + file.Url;
			return SPHttpUtility.UrlPathEncode(text, true, true);
		}

		// Token: 0x060150ED RID: 86253 RVA: 0x0081CAE0 File Offset: 0x0081ACE0
		internal static string GetThumbnailUrl(SPListItem item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			SPContentTypeId spcontentTypeId = new SPContentTypeId("0x010102");
			if (spcontentTypeId == item.ContentType.Id || spcontentTypeId.IsParentOf(item.ContentType.Id))
			{
				object value = item.GetValue("EncodedAbsThumbnailUrl", false);
				if (value != null)
				{
					string text = Convert.ToString(value, CultureInfo.InvariantCulture);
					text = SPHttpUtility.UrlPathDecode(text, true);
					return SPHttpUtility.UrlPathEncode(text, true, true);
				}
			}
			return string.Empty;
		}

		// Token: 0x060150EE RID: 86254 RVA: 0x0081CB64 File Offset: 0x0081AD64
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
				ULS.SendTraceTag(1647603569U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileUtility.CreateImageChildControl(): %s is null.", new object[] { contextWeb });
				throw new SPException(SPResource.GetString("NoWebException", new object[0]));
			}
			string text2 = string.Empty;
			try
			{
				SPListItem listItemFields = contextWeb.GetListItemFields(url, new string[] { "EncodedAbsThumbnailUrl", "ContentTypeId" });
				text2 = SPMobileUtility.GetThumbnailUrl(listItemFields);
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
				url = contextWeb.Site.ServerUrl + '/' + url.TrimStart(new char[] { '/' });
			}
			bool flag = false;
			int imageSizeFromUri = SPMobileUtility.GetImageSizeFromUri(url);
			int maximumImageSize = SPMobileUtility.MaximumImageSize;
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
				return;
			}
			controls.Add(new Microsoft.SharePoint.MobileControls.SPMobileLink
			{
				NavigateUrl = url,
				Text = text,
				Alignment = alignment
			});
		}

		// Token: 0x060150EF RID: 86255 RVA: 0x0081CD18 File Offset: 0x0081AF18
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
				return (int)(webResponse.ContentLength / 1024L);
			}
			catch (WebException)
			{
			}
			catch (NotSupportedException)
			{
			}
			finally
			{
				if (webResponse != null)
				{
					webResponse.Close();
				}
			}
			return 0;
		}

		// Token: 0x1700649F RID: 25759
		// (get) Token: 0x060150F0 RID: 86256 RVA: 0x0081CDAC File Offset: 0x0081AFAC
		public static int MaximumImageSize
		{
			get
			{
				return SPMobileUtility.GetWebConfigValueAsInt("mobile_maximumimagesize_kilobyte");
			}
		}

		// Token: 0x060150F1 RID: 86257 RVA: 0x0081CDB8 File Offset: 0x0081AFB8
		internal static SPField GetLookupField(SPFieldLookup field, SPWeb web)
		{
			SPList lookupList = SPMobileUtility.GetLookupList(field, web);
			if (lookupList == null)
			{
				return null;
			}
			return lookupList.Fields.GetFieldByInternalName(field.LookupField, false);
		}

		// Token: 0x060150F2 RID: 86258 RVA: 0x0081CDE4 File Offset: 0x0081AFE4
		internal static SPList GetLookupList(SPFieldLookup field, SPWeb web)
		{
			SPWeb spweb = null;
			return SPUtility.GetLookupList(web, field, ref spweb);
		}

		// Token: 0x060150F3 RID: 86259 RVA: 0x0081CDFC File Offset: 0x0081AFFC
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
			SPWeb spweb = null;
			try
			{
				spweb = web.Site.AllWebs[field.LookupWebId];
			}
			catch (ArgumentException)
			{
			}
			finally
			{
				if (spweb != null)
				{
					spweb.Close();
				}
			}
			return spweb;
		}

		// Token: 0x060150F4 RID: 86260 RVA: 0x0081CE84 File Offset: 0x0081B084
		internal static void HandleException(HttpContext context, string message)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			context.Response.Clear();
			SPMobileUtility.SetErrorMessage(context, message);
			context.Server.Transfer(SPMobileUtility.GetErrorPageVirtualPath());
		}

		// Token: 0x060150F5 RID: 86261 RVA: 0x0081CEB8 File Offset: 0x0081B0B8
		private static string GetErrorPageVirtualPath()
		{
			string appRootDirName = SPMobileUtility.GetAppRootDirName();
			string errorPageFileNameForVersion = SPMobileUtility.GetErrorPageFileNameForVersion(SPUtility.ContextCompatibilityLevel);
			return SPHttpUtility.UrlPathEncode("~/" + appRootDirName + errorPageFileNameForVersion, true, true);
		}

		// Token: 0x060150F6 RID: 86262 RVA: 0x0081CEEC File Offset: 0x0081B0EC
		internal static string GetAccessDeniedPageUrl(SPWeb web)
		{
			string text = "mbldenied.aspx";
			return SPMobileUtility.GetPageUrl(text, web);
		}

		// Token: 0x060150F7 RID: 86263 RVA: 0x0081CF7C File Offset: 0x0081B17C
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
				using (SPSite spsite = new SPSite(siteId))
				{
					using (SPWeb spweb = spsite.OpenWeb(webId))
					{
						welcomePage = spweb.RootFolder.WelcomePage;
					}
				}
			});
			return welcomePage;
		}

		// Token: 0x060150F8 RID: 86264 RVA: 0x0081D084 File Offset: 0x0081B284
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
				using (SPSite spsite = new SPSite(siteId))
				{
					using (SPWeb spweb = spsite.OpenWeb(webId))
					{
						SPFile file2 = spweb.GetFile(fileId);
						setupPath = file2.Properties["vti_setuppath"] as string;
					}
				}
			});
			return setupPath;
		}

		// Token: 0x060150F9 RID: 86265 RVA: 0x0081D11C File Offset: 0x0081B31C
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
			string text = SPHttpUtility.UrlPathEncode(web.Url + '/', true, true);
			return SPMobileUtility.AppendMobileQueryString(text, true);
		}

		// Token: 0x060150FA RID: 86266 RVA: 0x0081D16C File Offset: 0x0081B36C
		internal static string GetMobileDefaultUrl(SPWeb web)
		{
			string text = "default.aspx";
			return SPMobileUtility.GetPageUrl(text, web);
		}

		// Token: 0x060150FB RID: 86267 RVA: 0x0081D186 File Offset: 0x0081B386
		internal static string GetMobileAttachmentUrl(string absolutePath, SPWeb web, HttpContext context)
		{
			return SPMobileUtility.GetMobileWacPageUrl(web, absolutePath, context);
		}

		// Token: 0x060150FC RID: 86268 RVA: 0x0081D190 File Offset: 0x0081B390
		internal static bool IsWikiDocument(string absolutePath, SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			string[] array = new string[2];
			array[0] = "ContentTypeId";
			SPListItem listItemFields = web.GetListItemFields(absolutePath, array);
			return listItemFields != null && SPMobileUtility.IsWikiDocumentTypeId(listItemFields.ContentTypeId);
		}

		// Token: 0x060150FD RID: 86269 RVA: 0x0081D1D4 File Offset: 0x0081B3D4
		private static bool IsWikiDocumentTypeId(SPContentTypeId id)
		{
			if (id != SPContentTypeId.Empty)
			{
				SPContentTypeId spcontentTypeId = new SPContentTypeId("0x010108");
				return spcontentTypeId.IsParentOf(id) || spcontentTypeId == id;
			}
			return false;
		}

		// Token: 0x060150FE RID: 86270 RVA: 0x0081D210 File Offset: 0x0081B410
		private static bool IsWebPartPageTypeId(SPContentTypeId id)
		{
			if (id != SPContentTypeId.Empty)
			{
				SPContentTypeId spcontentTypeId = new SPContentTypeId("0x01010901");
				return spcontentTypeId.IsParentOf(id) || spcontentTypeId == id;
			}
			return false;
		}

		// Token: 0x060150FF RID: 86271 RVA: 0x0081D24C File Offset: 0x0081B44C
		internal static string GetMobileRootFileUrl(string webRootFileUrl, SPWeb web, HttpContext context)
		{
			string fileName = Path.GetFileName(webRootFileUrl);
			if (SPUtility.StsCompareStrings(fileName, "default.aspx"))
			{
				return SPMobileUtility.GetMobileDefaultUrl(web);
			}
			string fileExtension = SPMobileUtility.GetFileExtension(webRootFileUrl);
			if (!SPUtility.StsCompareStrings(fileExtension, "aspx"))
			{
				return SPMobileUtility.GetMobileWacPageUrl(web, webRootFileUrl, context);
			}
			return SPMobileUtility.GetMobileWebPartPageUrl(web, webRootFileUrl);
		}

		// Token: 0x06015100 RID: 86272 RVA: 0x0081D298 File Offset: 0x0081B498
		internal static string GetMobileFileUrl(string absolutePath, SPWeb web, HttpContext context)
		{
			SPListItem splistItem = null;
			try
			{
				string[] array = new string[2];
				array[0] = "ContentTypeId";
				splistItem = web.GetListItemFields(absolutePath, array);
			}
			catch (ArgumentException)
			{
			}
			if (splistItem == null)
			{
				string fileName = Path.GetFileName(absolutePath);
				if (SPUtility.StsCompareStrings(fileName, "default.aspx"))
				{
					SPFile file = web.GetFile(absolutePath);
					string setupPath = SPMobileUtility.GetSetupPath(file);
					if (SPUtility.StsStartsWith(setupPath, "Features\\MobilityRedirect\\"))
					{
						return SPMobileUtility.GetMobileDefaultUrl(web);
					}
				}
			}
			else
			{
				string text = splistItem.ProgId ?? string.Empty;
				if (text.Equals("SharePoint.WebPartPage.Document"))
				{
					return SPMobileUtility.GetMobileWebPartPageUrl(web, absolutePath);
				}
				SPContentTypeId contentTypeId = splistItem.ContentTypeId;
				if (SPMobileUtility.IsWikiDocumentTypeId(contentTypeId))
				{
					if (!SPMobileUtility.SupportsRichText(HttpContext.Current))
					{
						return SPMobileUtility.GetMobileWebPartPageUrl(web, absolutePath);
					}
					return SPMobileUtility.GetMobileUrlForRichWiki(web, absolutePath);
				}
				else if (SPMobileUtility.IsWebPartPageTypeId(contentTypeId))
				{
					return SPMobileUtility.GetMobileWebPartPageUrl(web, absolutePath);
				}
			}
			string fileExtension = SPMobileUtility.GetFileExtension(absolutePath);
			if (!SPUtility.StsCompareStrings(fileExtension, "aspx"))
			{
				return SPMobileUtility.GetMobileWacPageUrl(web, absolutePath, context);
			}
			string mobileListUrl = SPMobileUtility.GetMobileListUrl(absolutePath, web);
			if (!string.IsNullOrEmpty(mobileListUrl))
			{
				return mobileListUrl;
			}
			return SPMobileUtility.GetMobileWebPartPageUrl(web, absolutePath);
		}

		// Token: 0x06015101 RID: 86273 RVA: 0x0081D3B4 File Offset: 0x0081B5B4
		internal static bool SupportsRichText(HttpContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (context.Request != null)
			{
				HttpBrowserCapabilities browser = context.Request.Browser;
				return browser.PreferredRenderingType.Equals("html32") || browser.PreferredRenderingType.Equals("xhtml-mp");
			}
			return false;
		}

		// Token: 0x06015102 RID: 86274 RVA: 0x0081D40C File Offset: 0x0081B60C
		public static bool SupportsTouchUserInterface(HttpContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (context.Request != null)
			{
				HttpBrowserCapabilities browser = context.Request.Browser;
				string text = browser["supportsTouchScreen"];
				return SPUtility.StsCompareStrings(text, bool.TrueString);
			}
			return false;
		}

		// Token: 0x06015103 RID: 86275 RVA: 0x0081D454 File Offset: 0x0081B654
		internal static string GetMobileListUrl(string absolutePath, SPWeb web)
		{
			SPView spview = null;
			try
			{
				spview = web.GetViewFromUrl(absolutePath);
			}
			catch (SPException)
			{
			}
			catch (ArgumentException)
			{
			}
			SPList splist = null;
			try
			{
				splist = ((spview == null) ? web.GetList(absolutePath) : spview.ParentList);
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
			if (spview != null && !spview.Hidden)
			{
				if (!spview.MobileView)
				{
					text = SPMobileUtility.GetViewUrl(splist);
				}
				if (string.IsNullOrEmpty(text))
				{
					text = SPMobileUtility.GetMobileViewPageUrl(splist, spview, web);
				}
			}
			else if (splist != null)
			{
				string text2 = SPHttpUtility.UrlPathDecode(absolutePath, true);
				string text3 = string.Empty;
				SPContentType spcontentType = splist.ContentTypes[0];
				if (SPMobileUtility.IsNewFormUrl(text2, spcontentType))
				{
					if (splist.BaseType != SPBaseType.DocumentLibrary)
					{
						text3 = SPMobileUtility.GetServerRelativeFormPath(spcontentType, PAGETYPE.PAGE_NEWFORM, web);
					}
				}
				else if (SPMobileUtility.IsDisplayFormUrl(text2, spcontentType))
				{
					text3 = SPMobileUtility.GetServerRelativeFormPath(spcontentType, PAGETYPE.PAGE_DISPLAYFORM, web);
				}
				else
				{
					if (!SPMobileUtility.IsEditFormUrl(text2, spcontentType))
					{
						return string.Empty;
					}
					text3 = SPMobileUtility.GetServerRelativeFormPath(spcontentType, PAGETYPE.PAGE_EDITFORM, web);
				}
				text = SPHttpUtility.UrlPathEncode(web.Site.MakeFullUrl(text3), true, true);
				text = SPMobileUtility.AppendListQueryString(text, splist.ID);
			}
			return text;
		}

		// Token: 0x06015104 RID: 86276 RVA: 0x0081D5A8 File Offset: 0x0081B7A8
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
			bool flag = SPUtility.StsEndsWith(url, contentType.ParentList.DefaultNewFormUrl);
			return flag || (!string.IsNullOrEmpty(contentType.NewFormUrl) && SPUtility.StsEndsWith(url, contentType.NewFormUrl));
		}

		// Token: 0x06015105 RID: 86277 RVA: 0x0081D618 File Offset: 0x0081B818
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
			bool flag = SPUtility.StsEndsWith(url, contentType.ParentList.DefaultDisplayFormUrl);
			return flag || (!string.IsNullOrEmpty(contentType.DisplayFormUrl) && SPUtility.StsEndsWith(url, contentType.DisplayFormUrl));
		}

		// Token: 0x06015106 RID: 86278 RVA: 0x0081D688 File Offset: 0x0081B888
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
			bool flag = SPUtility.StsEndsWith(url, contentType.ParentList.DefaultEditFormUrl);
			return flag || (!string.IsNullOrEmpty(contentType.EditFormUrl) && SPUtility.StsEndsWith(url, contentType.EditFormUrl));
		}

		// Token: 0x06015107 RID: 86279 RVA: 0x0081D6F8 File Offset: 0x0081B8F8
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
			string text = SPHttpUtility.UrlPathEncode(web.Url + '/' + view.MobileUrl, true, true);
			string text2 = SPMobileUtility.AppendListQueryString(text, list.ID);
			return SPMobileUtility.AppendViewQueryString(text2, view.ID);
		}

		// Token: 0x06015108 RID: 86280 RVA: 0x0081D768 File Offset: 0x0081B968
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
			string pageUrl = SPMobileUtility.GetPageUrl(SPMobileUtility.WikiPageFileName, web);
			string text = SPHttpUtility.UrlPathDecode(wikiPageUrl, true);
			return SPMobileUtility.AppendUrlQueryString(pageUrl, text);
		}

		// Token: 0x06015109 RID: 86281 RVA: 0x0081D7AC File Offset: 0x0081B9AC
		internal static string GetMobileUrlForTextOnlyWiki(SPListItem item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			string text = SPMobileUtility.GetUrlWithListId(SPMobileUtility.GetDispFormFileNameForVersion(SPUtility.ContextCompatibilityLevel), item.ParentList);
			string text2 = Convert.ToString(item.ID, CultureInfo.InvariantCulture);
			if (!string.IsNullOrEmpty(text2))
			{
				text = SPMobileUtility.AppendItemQueryString(text, text2);
			}
			if (item.File != null && item.File.ParentFolder != null)
			{
				string serverRelativeUrl = item.File.ParentFolder.ServerRelativeUrl;
				text = SPMobileUtility.AppendRootFolderQueryString(text, serverRelativeUrl);
			}
			return text;
		}

		// Token: 0x0601510A RID: 86282 RVA: 0x0081D830 File Offset: 0x0081BA30
		private static string GetMobileWebPartPageUrl(SPWeb web, string absoluteUrl)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			string webPartSummaryViewPage = WebPartMobileUtility.WebPartSummaryViewPage;
			string pageUrl = SPMobileUtility.GetPageUrl(webPartSummaryViewPage, web);
			if (!string.IsNullOrEmpty(absoluteUrl))
			{
				string text = SPHttpUtility.UrlPathDecode(absoluteUrl, true);
				return SPMobileUtility.AppendUrlQueryString(pageUrl, text);
			}
			return pageUrl;
		}

		// Token: 0x0601510B RID: 86283 RVA: 0x0081D872 File Offset: 0x0081BA72
		private static bool IsSiteFeatureActivated(Guid featureId, SPContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			return context.SiteFeatures != null && null != context.SiteFeatures[featureId];
		}

		// Token: 0x0601510C RID: 86284 RVA: 0x0081D8A0 File Offset: 0x0081BAA0
		private static string GetMobileWacPageUrl(SPWeb web, string fileUrl, HttpContext context)
		{
			string mobileDocumentViewerUrl = SPMobileUtility.GetMobileDocumentViewerUrl(web, fileUrl, context);
			if (mobileDocumentViewerUrl != null)
			{
				return mobileDocumentViewerUrl;
			}
			string webRelativeUrlFromUrl = web.GetWebRelativeUrlFromUrl(fileUrl, false, false);
			string text = web.Url + '/' + webRelativeUrlFromUrl;
			return SPHttpUtility.UrlPathEncode(text, true, true);
		}

		// Token: 0x0601510D RID: 86285 RVA: 0x0081D8E4 File Offset: 0x0081BAE4
		private static string GetMobileDocumentViewerUrl(SPWeb web, string fileUrl, HttpContext context)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			string userAgent = context.Request.UserAgent;
			if (SPMobileUtility.IsOfficeMobileUserAgent(userAgent))
			{
				return null;
			}
			SPMobileDocumentViewer viewerForTheFile = SPMobileUtility.GetViewerForTheFile(fileUrl);
			if (viewerForTheFile != null)
			{
				if (SPRequestParameterUtility.QueryStringEquals(context.Request, "NoRedirect", "true", StringComparison.OrdinalIgnoreCase))
				{
					return null;
				}
				if (SPWOPIHost.IsWOPIEnabled(viewerForTheFile.FileExtension, null, SPWOPIAction.MobileView, false))
				{
					string text = SPUtility.MapToServerFileRedirect(web, fileUrl, null, null, false, -1);
					if (!string.IsNullOrEmpty(text))
					{
						return text;
					}
				}
				bool flag = !viewerForTheFile.FeatureId.Equals(Guid.Empty);
				SPContext context2 = SPContext.GetContext(HttpContext.Current);
				if (!flag || SPMobileUtility.IsSiteFeatureActivated(viewerForTheFile.FeatureId, context2))
				{
					string text2 = SPHttpUtility.UrlPathDecode(fileUrl, true);
					string text3 = SPMobileUtility.GetSourceQueryString();
					if (string.IsNullOrEmpty(text3))
					{
						SPFile file = web.GetFile(fileUrl);
						if (file.Exists)
						{
							text3 = file.ParentFolder.ServerRelativeUrl;
						}
					}
					string text4 = web.Url + viewerForTheFile.FilePath;
					text4 = SPHttpUtility.UrlPathEncode(text4, true, true);
					text4 = SPMobileUtility.AppendQueryString(text4, viewerForTheFile.QueryId, text2);
					if (viewerForTheFile.AppendSourceUrl)
					{
						text4 = SPMobileUtility.AppendSourceQueryString(text4, text3);
					}
					return text4;
				}
			}
			return null;
		}

		// Token: 0x0601510E RID: 86286 RVA: 0x0081DA3C File Offset: 0x0081BC3C
		private static bool IsOfficeMobileUserAgent(string userAgentString)
		{
			return SPMobileUtility.MobileClientUserAgentIdentifiers.Any<string>((string uaSubstr) => userAgentString.IndexOf(uaSubstr, StringComparison.Ordinal) > -1);
		}

		// Token: 0x0601510F RID: 86287 RVA: 0x0081DA6C File Offset: 0x0081BC6C
		internal static SPMobileDocumentViewer GetViewerForTheFile(string fileUrl)
		{
			SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(HttpContext.Current);
			if (null == contextWebApplication)
			{
				ULS.SendTraceTag(1714845488U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileUtility.GetViewerForTheFile: %s is null.", new object[] { contextWebApplication });
				throw new SPException(SPResource.GetString("NoWebAppException", new object[0]));
			}
			string fileExtension = SPMobileUtility.GetFileExtension(fileUrl);
			if (contextWebApplication.BlockedFileExtensions.Contains(fileExtension))
			{
				throw new SPException(SPResource.GetString("UploadFileBlocked", new object[0]));
			}
			Dictionary<string, SPMobileDocumentViewer> dictionary = SPMobileDocumentViewer.InitializePluggableMobileViewers();
			SPMobileDocumentViewer spmobileDocumentViewer = null;
			dictionary.TryGetValue(fileExtension, out spmobileDocumentViewer);
			return spmobileDocumentViewer;
		}

		// Token: 0x06015110 RID: 86288 RVA: 0x0081DB08 File Offset: 0x0081BD08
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

		// Token: 0x06015111 RID: 86289 RVA: 0x0081DB78 File Offset: 0x0081BD78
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
			SPMobileRedirector correspondedPcPageUrl = SPMobileUtility.GetCorrespondedPcPageUrl(fileUrl);
			if (correspondedPcPageUrl != null)
			{
				bool flag = !correspondedPcPageUrl.FeatureId.Equals(Guid.Empty);
				SPContext context = SPContext.GetContext(HttpContext.Current);
				if (!flag || SPMobileUtility.IsSiteFeatureActivated(correspondedPcPageUrl.FeatureId, context))
				{
					string text = SPMobileUtility.GetSourceQueryString();
					if (string.IsNullOrEmpty(text))
					{
						SPFile file = web.GetFile(fileUrl);
						if (file.Exists)
						{
							text = file.ParentFolder.ServerRelativeUrl;
						}
					}
					string text2 = web.Url + correspondedPcPageUrl.FilePath;
					string queryId;
					if ((queryId = correspondedPcPageUrl.QueryId) != null)
					{
						if (!(queryId == "mobile"))
						{
							if (queryId == "doc")
							{
								text2 = web.Url + "/";
							}
						}
						else if (text != null)
						{
							text2 = text;
						}
					}
					return SPHttpUtility.UrlPathEncode(text2, true, true);
				}
			}
			return string.Empty;
		}

		// Token: 0x06015112 RID: 86290 RVA: 0x0081DC7C File Offset: 0x0081BE7C
		internal static SPMobileRedirector GetCorrespondedPcPageUrl(string fileUrl)
		{
			SPWebApplication contextWebApplication = SPControl.GetContextWebApplication(HttpContext.Current);
			if (null == contextWebApplication)
			{
				ULS.SendTraceTag(144259U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileUtility.GetCorrespondedPcPageUrl: %s is null.", new object[] { contextWebApplication });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebAppException", new object[0]));
			}
			string pageName = SPMobileUtility.GetPageName(fileUrl);
			Dictionary<string, SPMobileRedirector> dictionary = SPMobileRedirector.InitializePluggableMobilePages();
			SPMobileRedirector spmobileRedirector;
			dictionary.TryGetValue(pageName, out spmobileRedirector);
			return spmobileRedirector;
		}

		// Token: 0x06015113 RID: 86291 RVA: 0x0081DCF8 File Offset: 0x0081BEF8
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

		// Token: 0x06015114 RID: 86292 RVA: 0x0081DD50 File Offset: 0x0081BF50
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
			string text = FolderServerRelativeUrl + "/" + fileName;
			SPFile spfile = web.GetFile(text);
			if (spfile != null && spfile.Exists)
			{
				throw new SPException(SPResource.GetString("FileAlreadyExistsError", new object[] { spfile.Name, spfile.ModifiedBy, spfile.TimeLastModified }));
			}
			SPVirusCheckStatus spvirusCheckStatus;
			string text2;
			string text3;
			spfile = folder.Files.AddStreamInternal(fileName, postedFile.InputStream, null, false, false, true, true, false, null, null, null, DateTime.MinValue, DateTime.MinValue, null, string.Empty, false, null, null, false, out spvirusCheckStatus, out text2, out text3);
			SPVirusReportStatus spvirusReportStatus = SPVirusReportStatus.Clean;
			if (spvirusCheckStatus != SPVirusCheckStatus.Clean)
			{
				if (spvirusCheckStatus == SPVirusCheckStatus.Cleaned)
				{
					spvirusReportStatus = SPVirusReportStatus.UploadCleaned;
				}
				else if (spvirusCheckStatus == SPVirusCheckStatus.Timeout)
				{
					spvirusReportStatus = SPVirusReportStatus.Timeout;
				}
				else
				{
					spvirusReportStatus = SPVirusReportStatus.UploadInfected;
				}
			}
			if (spvirusReportStatus != SPVirusReportStatus.Clean)
			{
				throw new SPException(text2);
			}
			return spfile;
		}

		// Token: 0x06015115 RID: 86293 RVA: 0x0081DE70 File Offset: 0x0081C070
		internal static string ExtractWikiRedirectKeyword(string wikiLinkId)
		{
			if (string.IsNullOrEmpty(wikiLinkId))
			{
				throw new ArgumentNullException("wikiLinkId");
			}
			string[] array = wikiLinkId.Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length == 3)
			{
				return array[1];
			}
			return string.Empty;
		}

		// Token: 0x06015116 RID: 86294 RVA: 0x0081DEB4 File Offset: 0x0081C0B4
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

		// Token: 0x06015117 RID: 86295 RVA: 0x0081DF08 File Offset: 0x0081C108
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

		// Token: 0x06015118 RID: 86296 RVA: 0x0081DF5C File Offset: 0x0081C15C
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
				string text = SPMobileUtility.ExtractWikiRedirectKeyword(value);
				if (!SPUtility.StsCompareStrings(text, "File"))
				{
					Regex regex = new Regex("href *= *\"([^\"]*)\"");
					string text2 = "href=\"" + SPMobileUtility.CreateWikiPageLink(SPContext.Current.Web.Url, text, value2) + "\"";
					return regex.Replace(html, text2);
				}
			}
			return html;
		}

		// Token: 0x06015119 RID: 86297 RVA: 0x0081E018 File Offset: 0x0081C218
		internal static string TryReplaceHrefValue(string html, string newHrefValue)
		{
			Regex regex = new Regex("href *= *\"([^\"]*)\"");
			string text = "href=\"" + newHrefValue + "\"";
			return regex.Replace(html, text);
		}

		// Token: 0x0601511A RID: 86298 RVA: 0x0081E04C File Offset: 0x0081C24C
		internal static string CreateWikiPageLink(string url, string wikiRedirectKeyword, string hrefUrl)
		{
			if (string.IsNullOrEmpty(wikiRedirectKeyword) || string.IsNullOrEmpty(hrefUrl))
			{
				return null;
			}
			string text = SPHttpUtility.UrlPathDecode(hrefUrl, true);
			text = SPHttpUtility.HtmlDecode(text);
			string text2 = url + "/" + SPUtility.ContextLayoutsFolder + "/WikiRedirect.aspx";
			text2 = SPHttpUtility.UrlPathEncode(text2, true, true);
			text2 = SPMobileUtility.AppendUrlQueryString(text2, text);
			return SPMobileUtility.AppendKeywordQueryString(text2, wikiRedirectKeyword);
		}

		// Token: 0x0601511B RID: 86299 RVA: 0x0081E0AC File Offset: 0x0081C2AC
		internal static string ConvertSimpleHtmlToMobileText(string html)
		{
			if (string.IsNullOrEmpty(html))
			{
				return html;
			}
			StringBuilder stringBuilder = new StringBuilder();
			int i = 0;
			int num = 0;
			while (i < html.Length)
			{
				char c = html[i];
				if (c == '<')
				{
					int num2 = i - num;
					if (num2 > 0)
					{
						stringBuilder.Append(html.Substring(num, num2));
					}
				}
				if (c == '<')
				{
					string text = SPHttpUtility.ProceedToEndOfTag(html, new List<string> { "a", "p", "strong", "em", "b", "i" }, ref i);
					if (!string.IsNullOrEmpty(text))
					{
						text = SPMobileUtility.TryToUpdateUrlForWikiLink(text);
						text = SPMobileUtility.TryConvertToBoldTag(text);
						text = SPMobileUtility.TryConvertToItalicTag(text);
						stringBuilder.Append(SPMobileUtility.TryAppendMobileQueryStringToAnchorTag(text, true));
					}
					num = i;
				}
				else
				{
					i++;
				}
			}
			stringBuilder.Append(html.Substring(num));
			return stringBuilder.ToString();
		}

		// Token: 0x0601511C RID: 86300 RVA: 0x0081E1B8 File Offset: 0x0081C3B8
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		internal static MobileControl CreatePhoneCallControl(string phoneNumber, int textLimit)
		{
			if (string.IsNullOrEmpty(phoneNumber))
			{
				throw new ArgumentNullException("phoneNumber");
			}
			if (!Regex.IsMatch(phoneNumber, SPMobileUtility.UnsupportedPhoneNumber))
			{
				try
				{
					return new PhoneCall
					{
						PhoneNumber = phoneNumber
					};
				}
				catch (ArgumentException)
				{
				}
			}
			phoneNumber = Regex.Replace(phoneNumber, "\r\n", string.Empty);
			return new Microsoft.SharePoint.MobileControls.SPMobileLabel
			{
				Text = SPMobileUtility.GetEllipsisString(phoneNumber, textLimit)
			};
		}

		// Token: 0x0601511D RID: 86301 RVA: 0x0081E234 File Offset: 0x0081C434
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		internal static MobileControl CreateMailToControl(string emailAddress, MobileCapabilities capability)
		{
			if (string.IsNullOrEmpty(emailAddress))
			{
				throw new ArgumentNullException("emailAddress");
			}
			if (!Regex.IsMatch(emailAddress, SPMobileUtility.EmailRegexString))
			{
				return new Microsoft.SharePoint.MobileControls.SPMobileLabel
				{
					Text = emailAddress
				};
			}
			string text = "mailto:";
			string text2 = SPHttpUtility.UrlPathEncode(text + emailAddress, true, true);
			return new Microsoft.SharePoint.MobileControls.SPMobileLink
			{
				Text = emailAddress,
				NavigateUrl = SPHttpUtility.HtmlUrlAttributeEncode(text2)
			};
		}

		// Token: 0x0601511E RID: 86302 RVA: 0x0081E29F File Offset: 0x0081C49F
		internal static string ReplaceUnsupportedCharacter(string source)
		{
			if (string.IsNullOrEmpty(source))
			{
				return source;
			}
			source = Regex.Replace(source, "\u00a0", "&nbsp;");
			return Regex.Replace(source, "\u200b", string.Empty);
		}

		// Token: 0x0601511F RID: 86303 RVA: 0x0081E2CD File Offset: 0x0081C4CD
		internal static Microsoft.SharePoint.MobileControls.SPMobileTextDirection GetPageDirection()
		{
			if (!CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft)
			{
				return Microsoft.SharePoint.MobileControls.SPMobileTextDirection.Ltr;
			}
			return Microsoft.SharePoint.MobileControls.SPMobileTextDirection.Rtl;
		}

		// Token: 0x06015120 RID: 86304 RVA: 0x0081E2E4 File Offset: 0x0081C4E4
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
			Microsoft.SharePoint.MobileControls.SPMobileTextDirection spmobileTextDirection = Microsoft.SharePoint.MobileControls.SPMobileTextDirection.None;
			if (!string.IsNullOrEmpty(field.Direction) && !field.Direction.Equals("none", StringComparison.OrdinalIgnoreCase))
			{
				spmobileTextDirection = SPMobileUtility.GetTextDirection(field.Direction);
			}
			else if (!string.IsNullOrEmpty(list.Direction) && !list.Direction.Equals("none", StringComparison.OrdinalIgnoreCase))
			{
				spmobileTextDirection = SPMobileUtility.GetTextDirection(list.Direction);
			}
			return spmobileTextDirection;
		}

		// Token: 0x06015121 RID: 86305 RVA: 0x0081E36C File Offset: 0x0081C56C
		internal static Microsoft.SharePoint.MobileControls.SPMobileTextDirection GetTextDirection(string direction)
		{
			if (string.IsNullOrEmpty(direction))
			{
				throw new ArgumentNullException("direction");
			}
			Microsoft.SharePoint.MobileControls.SPMobileTextDirection spmobileTextDirection = Microsoft.SharePoint.MobileControls.SPMobileTextDirection.None;
			string text;
			if ((text = direction.ToUpperInvariant()) != null)
			{
				if (!(text == "NONE"))
				{
					if (!(text == "LTR"))
					{
						if (!(text == "RTL"))
						{
							if (text == "PAGE")
							{
								spmobileTextDirection = Microsoft.SharePoint.MobileControls.SPMobileTextDirection.Page;
							}
						}
						else
						{
							spmobileTextDirection = Microsoft.SharePoint.MobileControls.SPMobileTextDirection.Rtl;
						}
					}
					else
					{
						spmobileTextDirection = Microsoft.SharePoint.MobileControls.SPMobileTextDirection.Ltr;
					}
				}
				else
				{
					spmobileTextDirection = Microsoft.SharePoint.MobileControls.SPMobileTextDirection.None;
				}
			}
			return spmobileTextDirection;
		}

		// Token: 0x06015122 RID: 86306 RVA: 0x0081E3E0 File Offset: 0x0081C5E0
		public static SPIisSettings GetIisSettings(HttpContext context)
		{
			SPIisSettings spiisSettings = null;
			SPSite contextSite = SPControl.GetContextSite(context);
			if (contextSite != null)
			{
				spiisSettings = contextSite.IisSettings;
			}
			else if (context != null)
			{
				spiisSettings = SPClaimProviderManager.GetSettingsForContext(SPAlternateUrl.ContextUri);
			}
			return spiisSettings;
		}

		// Token: 0x06015123 RID: 86307 RVA: 0x0081E414 File Offset: 0x0081C614
		[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
		public static SelectionList CreateLogOnSelector(HttpContext context)
		{
			SelectionList selectionList = new SelectionList();
			SPIisSettings iisSettings = SPMobileUtility.GetIisSettings(context);
			if (iisSettings.ClaimsAuthenticationProviders != null)
			{
				foreach (SPAuthenticationProvider spauthenticationProvider in iisSettings.ClaimsAuthenticationProviders)
				{
					MobileListItem mobileListItem = new MobileListItem(spauthenticationProvider.DisplayName, spauthenticationProvider.Name);
					if (spauthenticationProvider.Name.Equals("Forms"))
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

		// Token: 0x06015124 RID: 86308 RVA: 0x0081E4CC File Offset: 0x0081C6CC
		public static SPAuthenticationProvider GetClaimsAuthenticationProvider(string provider, HttpContext context)
		{
			if (string.IsNullOrEmpty(provider))
			{
				throw new ArgumentNullException(provider);
			}
			SPIisSettings iisSettings = SPMobileUtility.GetIisSettings(context);
			if (iisSettings.ClaimsAuthenticationProviders != null)
			{
				return iisSettings.GetClaimsAuthenticationProvider(provider);
			}
			return null;
		}

		// Token: 0x06015125 RID: 86309 RVA: 0x0081E500 File Offset: 0x0081C700
		public static void RemoveWssAuthCookies()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				return;
			}
			string text = string.Empty;
			if (httpContext.Request.Browser["supportsEmptyStringInCookieValue"] == "false")
			{
				text = "NoCookie";
			}
			HttpCookie httpCookie = httpContext.Request.Cookies[SPSecurity.CookieWssKeepSessionAuthenticated];
			if (httpCookie != null)
			{
				httpCookie.Value = text;
				httpContext.Response.Cookies.Remove(SPSecurity.CookieWssKeepSessionAuthenticated);
				httpContext.Response.Cookies.Add(httpCookie);
			}
			HttpCookie httpCookie2 = httpContext.Request.Cookies[SPSecurity.CookieWssKeepAuthenticated];
			if (httpCookie2 != null)
			{
				httpCookie2.Value = text;
				httpCookie2.Expires = new DateTime(1970, 1, 1);
				httpContext.Response.Cookies.Remove(SPSecurity.CookieWssKeepAuthenticated);
				httpContext.Response.Cookies.Add(httpCookie2);
			}
		}

		// Token: 0x06015126 RID: 86310 RVA: 0x0081E5E4 File Offset: 0x0081C7E4
		internal static bool SPMobileShouldBeBypassedForCurrentRequest()
		{
			if (SPUtility.ContextCompatibilityLevel < 15)
			{
				return SPContext.Current.Web.Features[SPMobileUtility.siteDesignerFeatureGuid] != null;
			}
			if (SPUtility.IsAppWebUrl1(SPAlternateUrl.ContextUri, true))
			{
				return true;
			}
			HttpContext httpContext = HttpContext.Current;
			SPWeb contextWeb = SPControl.GetContextWeb(httpContext);
			if (contextWeb == null)
			{
				return false;
			}
			if (SPRequestParameterUtility.QueryStringEquals(httpContext.Request, "mbypass", "1", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			bool flag = null != contextWeb.Features[FeatureIds.MBrowserRedirect];
			if (!flag)
			{
				return string.IsNullOrEmpty(SPTouchAppHelper.GetTouchAppUrl(contextWeb, httpContext.Request));
			}
			if (flag)
			{
				SPMobileUtility.SetSPMobileCookieValue(httpContext, "1", false);
				return false;
			}
			SPMobileUtility.SetSPMobileCookieValue(httpContext, "-1", true);
			return true;
		}

		// Token: 0x06015127 RID: 86311 RVA: 0x0081E6A0 File Offset: 0x0081C8A0
		public static bool IsAutoMobileBrowserRedirectActive()
		{
			return SPMobileUtility.IsAutoMobileBrowserRedirectActive(SPControl.GetContextWeb(HttpContext.Current));
		}

		// Token: 0x06015128 RID: 86312 RVA: 0x0081E6B1 File Offset: 0x0081C8B1
		internal static bool IsAutoMobileBrowserRedirectActive(SPWeb web)
		{
			return null != web.Features[FeatureIds.MBrowserRedirect];
		}

		// Token: 0x06015129 RID: 86313 RVA: 0x0081E6CC File Offset: 0x0081C8CC
		internal static string GetXmlValue(XmlNode node, string name)
		{
			string text = null;
			if (node == null || string.IsNullOrEmpty(name))
			{
				return text;
			}
			try
			{
				text = node.Attributes[name].Value;
			}
			catch (NullReferenceException)
			{
			}
			return text;
		}

		// Token: 0x0601512A RID: 86314 RVA: 0x0081E75C File Offset: 0x0081C95C
		internal static XmlDocument LoadMobileDocViewerXml(string filepath)
		{
			XmlDocument xmlDoc = new XmlDocument();
			SecurityContext.RunAsProcess(delegate
			{
				using (FileStream fileStream = File.OpenRead(filepath))
				{
					xmlDoc.Load(fileStream);
				}
			});
			return xmlDoc;
		}

		// Token: 0x0601512B RID: 86315 RVA: 0x0081E798 File Offset: 0x0081C998
		internal static string AppendViewModeQueryString(string url, Microsoft.SharePoint.Mobile.WebControls.SPMobilePageViewMode pageViewMode)
		{
			string text = "ViewMode";
			string text2 = pageViewMode.ToString();
			return SPMobileUtility.AppendQueryString(url, text, text2);
		}

		// Token: 0x0601512C RID: 86316 RVA: 0x0081E7C0 File Offset: 0x0081C9C0
		internal static bool FCCheckResultProcess(FCCheckControl fccControl, Page Page, HttpContext Context)
		{
			FCCResultValue result = fccControl.Result;
			switch (result.Action)
			{
			case FCCAction.PushFCCJavaScript:
			{
				bool flag = SPMobileUtility.AutoRedirectionEnabled(Context.Request.Browser);
				if ((!flag || (flag && (SPMobileUtility.IsForceDesktopRequest(Context) || SPMobileUtility.IsAjaxDeltaRequest(Context)))) && SPContext.Current.Web != null && SPContext.Current.Web.EnableMinimalDownload)
				{
					fccControl.ProcessPushFCCJavaScript(Context, Page, false);
				}
				else
				{
					fccControl.ProcessPushFCCJavaScript(Context, Page, true);
				}
				return true;
			}
			case FCCAction.RedirectDirectly:
				SPMobileUtility.Redirect(result.RediretUrl, SPRedirectFlags.DoNotEncodeUrl, Context);
				return true;
			}
			return false;
		}

		// Token: 0x0601512D RID: 86317 RVA: 0x0081E864 File Offset: 0x0081CA64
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
				ULS.SendTraceTag(811342U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobileUtility.CreateImageChildControl(): %s is null.", new object[] { contextWeb });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "NoWebException", new object[0]));
			}
			string text2 = string.Empty;
			try
			{
				SPListItem listItemFields = contextWeb.GetListItemFields(url, new string[] { "EncodedAbsThumbnailUrl", "ContentTypeId" });
				text2 = SPMobileUtility.GetThumbnailUrl(listItemFields);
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
				url = contextWeb.Site.ServerUrl + '/' + url.TrimStart(new char[] { '/' });
			}
			HyperLink hyperLink = new HyperLink();
			hyperLink.NavigateUrl = url;
			Microsoft.SharePoint.Mobile.WebControls.SPMobileImage spmobileImage = new Microsoft.SharePoint.Mobile.WebControls.SPMobileImage();
			spmobileImage.ImageUrl = url;
			spmobileImage.AlternateText = text;
			spmobileImage.CssClass = "mb-wp-image";
			hyperLink.Controls.Add(spmobileImage);
			controls.Add(hyperLink);
		}

		// Token: 0x0601512E RID: 86318 RVA: 0x0081E9E0 File Offset: 0x0081CBE0
		internal static string GetMobileIconUrl(string fileName)
		{
			string text = SPMobileUtility.GetFileExtension(fileName).ToUpperInvariant();
			string text2;
			switch (text2 = text)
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
			}
			return "/" + SPUtility.ContextLayoutsFolder + "/images/mb_file.png";
		}

		// Token: 0x0601512F RID: 86319 RVA: 0x0081EEE4 File Offset: 0x0081D0E4
		internal static string GetCurrentUserName(HttpContext Context)
		{
			string text = HttpContext.Current.User.Identity.Name;
			IClaimsIdentity claimsIdentity = HttpContext.Current.User.Identity as IClaimsIdentity;
			if (claimsIdentity != null)
			{
				text = claimsIdentity.GetDisplayName();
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

		// Token: 0x06015130 RID: 86320 RVA: 0x0081EF40 File Offset: 0x0081D140
		internal static bool IsMobileShellNavBarEnabled()
		{
			bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MobileShellNavBar);
			bool flag2 = SPFarm.Local.InitializationSettings.ContainsKey("TenantXP_ShellEndpointAddress");
			return flag && flag2;
		}

		// Token: 0x06015131 RID: 86321 RVA: 0x0081EF7F File Offset: 0x0081D17F
		internal static void RegisterV1AppBarFiles(Control ctrl, Page page)
		{
			CssRegistration.Register("mblappbar.css");
			CssRegistration.Register("mblsuitenav.css");
			ScriptLink.RegisterScriptAfterUI(ctrl, page, "mblappbar.js", false, false);
			ScriptLink.RegisterScriptAfterUI(ctrl, page, "mblsuitenav.js", false, false);
		}

		// Token: 0x06015132 RID: 86322 RVA: 0x0081EFB1 File Offset: 0x0081D1B1
		internal static bool IsMobileMDSNavigationBugFixEnabled()
		{
			return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MobileMDSNavigationBugFix);
		}

		// Token: 0x0400DB12 RID: 56082
		public const string MobileContextHttpHanderPrefix = "HttpHandlerSPMobileContext";

		// Token: 0x0400DB13 RID: 56083
		public const string MobileErrorHttpHander = "HttpHandlerSPMobileErrorText";

		// Token: 0x0400DB14 RID: 56084
		public const string MobileAppRootDirectoryName = "mobile_applicationrootdirectory";

		// Token: 0x0400DB15 RID: 56085
		public const string MobilePaginationWeightName = "mobile_paginationweight";

		// Token: 0x0400DB16 RID: 56086
		public const string SPMobileCookieName = "mobile";

		// Token: 0x0400DB17 RID: 56087
		public const string MobileRedirectId = "F41CC668-37E5-4743-B4A8-74D1DB3FD8A4";

		// Token: 0x0400DB18 RID: 56088
		public const string Redirect303Key = "requires303Redirect";

		// Token: 0x0400DB19 RID: 56089
		public const string DBCSQueryStringEncodingKey = "preferredDBCSQueryStringEncoding";

		// Token: 0x0400DB1A RID: 56090
		internal const string ViewportMetaTagKey = "requiresViewportMetaTag";

		// Token: 0x0400DB1B RID: 56091
		internal const string SupportsFileUpload = "supportsFileUploadForSharePointMobile";

		// Token: 0x0400DB1C RID: 56092
		internal const string SupportsTouchScreen = "supportsTouchScreen";

		// Token: 0x0400DB1D RID: 56093
		internal const string ResponseCacheDisabledKey = "responseCacheDisabled";

		// Token: 0x0400DB1E RID: 56094
		internal const string TelephoneNumberDetectionDisabledKey = "telephoneNumberDetectionDisabled";

		// Token: 0x0400DB1F RID: 56095
		internal const string RedirectionHandling = "requiresPostRedirectionHandling";

		// Token: 0x0400DB20 RID: 56096
		internal const string RedirectQueryStringVariable = "__redir";

		// Token: 0x0400DB21 RID: 56097
		internal const string RedirectQueryStringValue = "1";

		// Token: 0x0400DB22 RID: 56098
		internal const string PageFirstRowString = "PageFirstRow";

		// Token: 0x0400DB23 RID: 56099
		internal const int ListPaginationValue = 20;

		// Token: 0x0400DB24 RID: 56100
		public const string ListIdUrlKey = "List";

		// Token: 0x0400DB25 RID: 56101
		public const string ViewIdUrlKey = "View";

		// Token: 0x0400DB26 RID: 56102
		public const string ItemIdUrlKey = "ID";

		// Token: 0x0400DB27 RID: 56103
		internal const string ViewModeUrlKey = "ViewMode";

		// Token: 0x0400DB28 RID: 56104
		internal const string MobileUrlKey = "Mobile";

		// Token: 0x0400DB29 RID: 56105
		internal const string DocumentUrlKey = "Doc";

		// Token: 0x0400DB2A RID: 56106
		internal const string FilterFieldUrlKey = "FilterField";

		// Token: 0x0400DB2B RID: 56107
		internal const string FilterValueUrlKey = "FilterValue";

		// Token: 0x0400DB2C RID: 56108
		internal const string ParentIdUrlKey = "ParentId";

		// Token: 0x0400DB2D RID: 56109
		internal const string CurrentPageUrlKey = "CurrentPage";

		// Token: 0x0400DB2E RID: 56110
		public const string TitleSuffixName = "Title";

		// Token: 0x0400DB2F RID: 56111
		public const string ContentsSuffixName = "Contents";

		// Token: 0x0400DB30 RID: 56112
		public const string NavigationSuffixName = "Navigation";

		// Token: 0x0400DB31 RID: 56113
		public const string RedirectSuffixName = "Redirect";

		// Token: 0x0400DB32 RID: 56114
		internal const string PeoplePickerFormId = "__Mobile_PeoplePickerForm";

		// Token: 0x0400DB33 RID: 56115
		internal const string StandardFormId = "__Mobile_StandardForm";

		// Token: 0x0400DB34 RID: 56116
		internal const string PeopleSearchInputPaneId = "__Mobile_PeopleSearchInput";

		// Token: 0x0400DB35 RID: 56117
		internal const string PeopleSearchOutputPaneId = "__Mobile_PeopleSearchOutput";

		// Token: 0x0400DB36 RID: 56118
		internal const string FileUploadControlId = "__Mobile_FileUpload";

		// Token: 0x0400DB37 RID: 56119
		internal const string PeopleOnlyFieldKey = "IsPeopleOnlyField";

		// Token: 0x0400DB38 RID: 56120
		internal const string TargetControlIdKey = "TargetControlId";

		// Token: 0x0400DB39 RID: 56121
		internal const string SelectionGroupKey = "SelectionGroup";

		// Token: 0x0400DB3A RID: 56122
		internal const string PeopleSearchResultKey = "PeopleSearchResult";

		// Token: 0x0400DB3B RID: 56123
		internal const string SelectedUserFieldValueKey = "PickedUpUserValue";

		// Token: 0x0400DB3C RID: 56124
		internal const string FolderImg = "mblviewfolder.gif";

		// Token: 0x0400DB3D RID: 56125
		internal const string BulletImg = "mbllistbullet.gif";

		// Token: 0x0400DB3E RID: 56126
		public const string DefaultFileName = "default.aspx";

		// Token: 0x0400DB3F RID: 56127
		public const string HomePageFileName = "mbllists.aspx";

		// Token: 0x0400DB40 RID: 56128
		public const string ViewFileName = "view.aspx";

		// Token: 0x0400DB41 RID: 56129
		public const string NewFormFileName = "newform.aspx";

		// Token: 0x0400DB42 RID: 56130
		public const string EditFormFileName = "editform.aspx";

		// Token: 0x0400DB43 RID: 56131
		public const string DispFormFileName = "dispform.aspx";

		// Token: 0x0400DB44 RID: 56132
		public const string ErrorPageFileName = "mblerror.aspx";

		// Token: 0x0400DB45 RID: 56133
		public const string DeletePageFileName = "delete.aspx";

		// Token: 0x0400DB46 RID: 56134
		public const string LoginPageFileName = "mbllogin.aspx";

		// Token: 0x0400DB47 RID: 56135
		public const string AdvLogOnPageFileName = "authn_form.aspx";

		// Token: 0x0400DB48 RID: 56136
		public const string MultiLogOnFileName = "mblmultilogin.aspx";

		// Token: 0x0400DB49 RID: 56137
		public const string AdvMultiLogOnPageFileName = "authn_dispatch.aspx";

		// Token: 0x0400DB4A RID: 56138
		public const string LogoutPageFileName = "mbllogout.aspx";

		// Token: 0x0400DB4B RID: 56139
		public const string AdvLogOffPageFileName = "authn_signout.aspx";

		// Token: 0x0400DB4C RID: 56140
		internal const string AccessDeniedFileName = "mbldenied.aspx";

		// Token: 0x0400DB4D RID: 56141
		internal const string AdvAccessDeniedFileName = "authn_denied.aspx";

		// Token: 0x0400DB4E RID: 56142
		internal const string ViewFilterFileName = "viewfilter.aspx";

		// Token: 0x0400DB4F RID: 56143
		internal const string UploadPageFileName = "upload.aspx";

		// Token: 0x0400DB50 RID: 56144
		internal const string NotificationPageFileName = "mblnotification.aspx";

		// Token: 0x0400DB51 RID: 56145
		public const string EventDateFieldName = "EventDate";

		// Token: 0x0400DB52 RID: 56146
		public const string EndDateFieldName = "EndDate";

		// Token: 0x0400DB53 RID: 56147
		public const string RecurrenceFieldName = "fRecurrence";

		// Token: 0x0400DB54 RID: 56148
		public const string AllDayEventFieldName = "fAllDayEvent";

		// Token: 0x0400DB55 RID: 56149
		public const string EventTypeName = "EventType";

		// Token: 0x0400DB56 RID: 56150
		public const string ParentIdFieldName = "MasterSeriesItemID";

		// Token: 0x0400DB57 RID: 56151
		internal const string ThumbnailUrlFieldName = "EncodedAbsThumbnailUrl";

		// Token: 0x0400DB58 RID: 56152
		public const string UrlPrefix = "http://";

		// Token: 0x0400DB59 RID: 56153
		[Obsolete("Use SPUtility.ContextLayoutsFolder")]
		public const string LayoutsDirectoryName = "_layouts";

		// Token: 0x0400DB5A RID: 56154
		public const string DefaultStringName = "Default";

		// Token: 0x0400DB5B RID: 56155
		public const string AccessKeyAttrName = "AccessKey";

		// Token: 0x0400DB5C RID: 56156
		public const string InvalidValueString = "#VALUE!";

		// Token: 0x0400DB5D RID: 56157
		public const string OpenwaveId = "Phone.com";

		// Token: 0x0400DB5E RID: 56158
		public const string DocomoId = "i-mode";

		// Token: 0x0400DB5F RID: 56159
		public const string NokiaId = "Nokia";

		// Token: 0x0400DB60 RID: 56160
		public const string JphoneId = "J-Phone";

		// Token: 0x0400DB61 RID: 56161
		public const string OperaId = "Opera";

		// Token: 0x0400DB62 RID: 56162
		public const string HtmlId = "html32";

		// Token: 0x0400DB63 RID: 56163
		public const string ChtmlId = "chtml10";

		// Token: 0x0400DB64 RID: 56164
		public const string XhtmlId = "xhtml-mp";

		// Token: 0x0400DB65 RID: 56165
		public const string WmlId = "wml11";

		// Token: 0x0400DB66 RID: 56166
		internal const string MissingLinkClassName = "ms-missinglink";

		// Token: 0x0400DB67 RID: 56167
		internal const string CheckMobileRedirKey = "NU_CheckMobileRedir";

		// Token: 0x0400DB68 RID: 56168
		private const string MarkupNoBreakSpace = "&nbsp;";

		// Token: 0x0400DB69 RID: 56169
		private const string UnicodeNoBreakSpace = "\u00a0";

		// Token: 0x0400DB6A RID: 56170
		private const string zeroWidthSpace = "\u200b";

		// Token: 0x0400DB6B RID: 56171
		public const string SPMobileByPassKey = "mbypass";

		// Token: 0x0400DB6C RID: 56172
		private static readonly Regex IOSVersionRegex = new Regex("CPU OS (\\d+)");

		// Token: 0x0400DB6D RID: 56173
		internal static List<string> WikiLinkClasses = new List<string> { "ms-wikilink", "ms-missinglink" };

		// Token: 0x0400DB6E RID: 56174
		private static readonly string[] MobileClientUserAgentIdentifiers = new string[] { "OfficeMobile", "Office Mobile", "Office Mobile Web Access", "iOS My Office" };

		// Token: 0x0400DB6F RID: 56175
		private static readonly string[] MobileDeviceUserAgentIdentifiers = new string[] { "ipad", "iphone", "ipod", "andriod", "windows phone" };

		// Token: 0x0400DB70 RID: 56176
		private static List<string> SupportedComputedFields = new List<string>
		{
			"LinkFilename", "LinkFilenameNoMenu", "NameOrTitle", "URLwMenu", "LinkTitle", "LinkTitleNoMenu", "LinkCheckedOutTitle", "LinkDiscussionTitle", "BodyAndMore", "PersonViewMinimal",
			"RefTitle", "RefDetail"
		};

		// Token: 0x0400DB71 RID: 56177
		private static string CurrentPageQueryRegexString = "[?&]CurrentPage=([0-9]{1,})";

		// Token: 0x0400DB72 RID: 56178
		private static string UnsupportedPhoneNumber = "^(([0-9]+)|([^.]*\\.[^.]*))$";

		// Token: 0x0400DB73 RID: 56179
		internal static string EmailRegexString = "^([\\w-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$";

		// Token: 0x0400DB74 RID: 56180
		internal static readonly Guid siteDesignerFeatureGuid = new Guid("63DE505E-E5AB-422d-909A-09609FD40CC8");
	}
}
