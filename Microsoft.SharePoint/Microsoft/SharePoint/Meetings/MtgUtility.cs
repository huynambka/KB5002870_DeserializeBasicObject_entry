using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Meetings
{
	// Token: 0x02002E7E RID: 11902
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class MtgUtility
	{
		// Token: 0x0601CCBE RID: 117950 RVA: 0x009D3F4C File Offset: 0x009D214C
		private MtgUtility()
		{
		}

		// Token: 0x0601CCBF RID: 117951 RVA: 0x009D3F54 File Offset: 0x009D2154
		public static SPDocumentLibrary GetHomepageLib(SPWeb spWeb)
		{
			if (spWeb == null)
			{
				return null;
			}
			SPListCollection lists = spWeb.Lists;
			lists.IncludeRootFolder = true;
			SPDocumentLibrary spdocumentLibrary = null;
			foreach (object obj in lists)
			{
				SPList splist = (SPList)obj;
				if (splist.BaseTemplate == SPListTemplateType.HomePageLibrary)
				{
					spdocumentLibrary = splist as SPDocumentLibrary;
					break;
				}
			}
			return spdocumentLibrary;
		}

		// Token: 0x0601CCC0 RID: 117952 RVA: 0x009D3FD0 File Offset: 0x009D21D0
		public static SPListItemCollection GetPageItems(SPList spList, SPFolder spFolder)
		{
			if (spList == null)
			{
				return null;
			}
			return spList.GetItems(new SPQuery
			{
				Folder = spFolder,
				IncludeMandatoryColumns = true,
				Query = "<Where><Eq><FieldRef Name=\"File_x0020_Type\"/><Value Type=\"Text\">aspx</Value></Eq></Where><OrderBy><FieldRef Name=\"Order\" /></OrderBy>",
				ViewFields = "<FieldRef Name=\"Description\"></FieldRef><FieldRef Name=\"BaseName\"></FieldRef><FieldRef Name=\"FSObjType\"></FieldRef><FieldRef Name=\"FileLeafRef\"></FieldRef><FieldRef Name=\"FileDirRef\"></FieldRef><FieldRef Name=\"File_x0020_Type\"></FieldRef><FieldRef Name=\"Last_x0020_Modified\" TextOnly=\"TRUE\"/>"
			});
		}

		// Token: 0x0601CCC1 RID: 117953 RVA: 0x009D4014 File Offset: 0x009D2214
		public static SPListItemCollection GetAllPages(SPList spList, SPFolder spFolder, string strRoot, string strSubFolder)
		{
			if (spList == null)
			{
				return null;
			}
			return spList.GetItems(new SPQuery
			{
				Folder = spFolder,
				IncludeMandatoryColumns = true,
				Query = string.Concat(new string[] { "<Where><And><Eq><FieldRef Name=\"File_x0020_Type\"/><Value Type=\"Text\">aspx</Value></Eq><Or><Eq><FieldRef Name=\"FileDirRef\"/><Value Type=\"Text\">", strRoot, "</Value></Eq><Eq><FieldRef Name=\"FileDirRef\"/><Value Type=\"Text\">", strSubFolder, "</Value></Eq></Or></And></Where><OrderBy><FieldRef Name=\"FileDirRef\" /><FieldRef Name=\"Order\" /></OrderBy>" }),
				ViewAttributes = "Scope=\"Recursive\"",
				MeetingInstanceId = -2,
				ViewFields = "<FieldRef Name=\"Description\"></FieldRef><FieldRef Name=\"BaseName\"></FieldRef><FieldRef Name=\"FSObjType\"></FieldRef><FieldRef Name=\"FileLeafRef\"></FieldRef><FieldRef Name=\"FileDirRef\"></FieldRef><FieldRef Name=\"File_x0020_Type\"></FieldRef><FieldRef Name=\"Last_x0020_Modified\" TextOnly=\"TRUE\"/>"
			});
		}

		// Token: 0x0601CCC2 RID: 117954 RVA: 0x009D4092 File Offset: 0x009D2292
		public static bool IsRecurringOrMultipleMWS(SPWeb spWeb)
		{
			return spWeb != null && (spWeb.MeetingCount == -1 || spWeb.MeetingCount > 1);
		}

		// Token: 0x0601CCC3 RID: 117955 RVA: 0x009D40AD File Offset: 0x009D22AD
		public static string GetMtgShowToolPaneEvent(MtgToolPaneState state)
		{
			return "javascript:MtgTlPart_ShowToolPane('" + state.ToString("D") + "');";
		}

		// Token: 0x0601CCC4 RID: 117956 RVA: 0x009D40D0 File Offset: 0x009D22D0
		public static MtgToolPaneState GetToolPaneState(Page page, MtgToolPaneState defaultState)
		{
			MtgToolPaneState mtgToolPaneState = defaultState;
			if (page == null || page.Request == null)
			{
				return mtgToolPaneState;
			}
			if (SPRequestParameterUtility.GetValue<string>(page.Request, "MtgTlPart_State", SPRequestParameterSource.Form) != null)
			{
				mtgToolPaneState = (MtgToolPaneState)SPRequestParameterUtility.GetValue<int?>(page.Request, "MtgTlPart_State", SPRequestParameterSource.Form).Value;
			}
			else if (!page.IsPostBack && SPRequestParameterUtility.IsNotNull(page.Request))
			{
				int? value = SPRequestParameterUtility.GetValue<int?>(page.Request, "ToolPaneState");
				if (value != null)
				{
					mtgToolPaneState = (MtgToolPaneState)value.Value;
				}
			}
			return mtgToolPaneState;
		}

		// Token: 0x0601CCC5 RID: 117957 RVA: 0x009D4154 File Offset: 0x009D2354
		public static string GetOpenToolPaneQuery(Page page)
		{
			string text = "";
			if (page != null)
			{
				SPWebPartManager spwebPartManager = WebPartManager.GetCurrentWebPartManager(page) as SPWebPartManager;
				if (spwebPartManager != null && spwebPartManager.toolPane != null)
				{
					if (spwebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode)
					{
						text = text + "?DisplayMode=" + SPWebPartManager.ExtensibleViewDisplayMode.Name;
						text = text + "&ToolPaneState=" + (int)MtgUtility.GetToolPaneState(page, MtgToolPaneState.MtgReorderPage);
						text += "&WPID=MtgTlPart_NavBar";
					}
					else if (spwebPartManager.DisplayMode != WebPartManager.EditDisplayMode)
					{
						text = text + "?DisplayMode=" + spwebPartManager.DisplayMode.Name;
					}
				}
			}
			return text;
		}

		// Token: 0x0601CCC6 RID: 117958 RVA: 0x009D41F4 File Offset: 0x009D23F4
		public static bool ShowCustomizeLink(HttpContext context)
		{
			bool flag = false;
			if (context == null)
			{
				return false;
			}
			if (context.Request == null)
			{
				return false;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(context);
			if (contextWeb != null && contextWeb.WebPartManager != null)
			{
				flag = contextWeb.DoesUserHavePermissions(SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.ManageLists) && contextWeb.WebPartManager.CanCustomizePages && (Utility.BrowserIsIE55OrAbove(context.Request.Browser) || Utility.BrowserIsFF20OrAbove(context.Request.Browser));
			}
			return flag;
		}

		// Token: 0x0601CCC7 RID: 117959 RVA: 0x009D426C File Offset: 0x009D246C
		public static string GetLeafName(SPListItem item)
		{
			if (item == null)
			{
				return null;
			}
			object value = item.GetValue("BaseName");
			if (value == null)
			{
				return null;
			}
			return value.ToString();
		}

		// Token: 0x17009566 RID: 38246
		// (get) Token: 0x0601CCC8 RID: 117960 RVA: 0x009D4298 File Offset: 0x009D2498
		public static string NonMWSWPHtml
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<div style=\"padding:10px\">");
				stringBuilder.Append("<b>" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("MtgErrCantDisplayWebPart")) + "</b><br/><ul type=\"disc\" style=\"margin-top:5px;\"><li>");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("NonMtgWPContent")));
				stringBuilder.Append("</li></ul></div>");
				return stringBuilder.ToString();
			}
		}

		// Token: 0x0601CCC9 RID: 117961 RVA: 0x009D4304 File Offset: 0x009D2504
		public static string GetServerRelativeUrl(SPWeb spWeb)
		{
			if (spWeb == null)
			{
				return null;
			}
			if (spWeb.ServerRelativeUrl == "/")
			{
				return spWeb.ServerRelativeUrl;
			}
			return spWeb.ServerRelativeUrl + "/";
		}

		// Token: 0x0601CCCA RID: 117962 RVA: 0x009D4334 File Offset: 0x009D2534
		public static bool IsDefaultHomepage(SPWeb spWeb, HttpRequest request)
		{
			if (spWeb == null)
			{
				return false;
			}
			string webRelativeUrlFromUrl = spWeb.GetWebRelativeUrlFromUrl(SPGlobal.GetVTIRequestUrl(request, spWeb.Request).ToString(), false, false);
			return SPUtility.StsCompareStrings(webRelativeUrlFromUrl, "default.aspx");
		}

		// Token: 0x0601CCCB RID: 117963 RVA: 0x009D436C File Offset: 0x009D256C
		internal static bool IsListTemplateShownForInsert(SPListTemplateType templateType)
		{
			if (templateType <= SPListTemplateType.PictureLibrary)
			{
				switch (templateType)
				{
				case SPListTemplateType.DocumentLibrary:
				case SPListTemplateType.Links:
					break;
				case SPListTemplateType.Survey:
					return false;
				default:
					switch (templateType)
					{
					case SPListTemplateType.DiscussionBoard:
					case SPListTemplateType.PictureLibrary:
						break;
					default:
						return false;
					}
					break;
				}
			}
			else if (templateType != SPListTemplateType.TasksWithTimelineAndHierarchy)
			{
				switch (templateType)
				{
				case SPListTemplateType.Agenda:
				case SPListTemplateType.MeetingUser:
				case SPListTemplateType.Decision:
				case SPListTemplateType.MeetingObjective:
				case SPListTemplateType.TextBox:
				case SPListTemplateType.ThingsToBring:
					break;
				case (SPListTemplateType)203:
				case (SPListTemplateType)205:
				case (SPListTemplateType)206:
				case (SPListTemplateType)208:
				case (SPListTemplateType)209:
					return false;
				default:
					return false;
				}
			}
			return true;
		}

		// Token: 0x0601CCCC RID: 117964 RVA: 0x009D43F0 File Offset: 0x009D25F0
		internal static string GetNewListForTemplateAndPreferredName(SPWeb web, bool templateIsUnique, SPListTemplateType templateType, string preferredTitle)
		{
			string text;
			if (templateIsUnique)
			{
				text = preferredTitle;
			}
			else
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				string text2 = preferredTitle.ToLower(web.Locale);
				foreach (object obj in web.Lists)
				{
					SPList splist = (SPList)obj;
					string text3 = splist.Title.ToLower(web.Locale);
					if (text3.StartsWith(text2, false, web.Locale))
					{
						dictionary.Add(text3, null);
					}
				}
				if (!dictionary.ContainsKey(text2))
				{
					text = preferredTitle;
				}
				else
				{
					text = null;
					for (int i = 1; i <= dictionary.Count; i++)
					{
						string text4 = text2 + i.ToString(CultureInfo.InvariantCulture);
						if (!dictionary.ContainsKey(text4))
						{
							text = preferredTitle + i.ToString(CultureInfo.InvariantCulture);
							break;
						}
					}
					if (text == null)
					{
						text = preferredTitle + (dictionary.Count + 1).ToString(CultureInfo.InvariantCulture);
					}
				}
				web.Lists.Add(text, null, templateType);
			}
			return text;
		}

		// Token: 0x04017FFD RID: 98301
		private const string s_strPageLibViewFields = "<FieldRef Name=\"Description\"></FieldRef><FieldRef Name=\"BaseName\"></FieldRef><FieldRef Name=\"FSObjType\"></FieldRef><FieldRef Name=\"FileLeafRef\"></FieldRef><FieldRef Name=\"FileDirRef\"></FieldRef><FieldRef Name=\"File_x0020_Type\"></FieldRef><FieldRef Name=\"Last_x0020_Modified\" TextOnly=\"TRUE\"/>";
	}
}
