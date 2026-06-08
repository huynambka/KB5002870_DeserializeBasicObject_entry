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

namespace Microsoft.SharePoint.Meetings;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MtgUtility
{
	private const string s_strPageLibViewFields = "<FieldRef Name=\"Description\"></FieldRef><FieldRef Name=\"BaseName\"></FieldRef><FieldRef Name=\"FSObjType\"></FieldRef><FieldRef Name=\"FileLeafRef\"></FieldRef><FieldRef Name=\"FileDirRef\"></FieldRef><FieldRef Name=\"File_x0020_Type\"></FieldRef><FieldRef Name=\"Last_x0020_Modified\" TextOnly=\"TRUE\"/>";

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

	private MtgUtility()
	{
	}

	public static SPDocumentLibrary GetHomepageLib(SPWeb spWeb)
	{
		if (spWeb == null)
		{
			return null;
		}
		SPListCollection lists = spWeb.Lists;
		lists.IncludeRootFolder = true;
		SPDocumentLibrary result = null;
		foreach (SPList item in lists)
		{
			if (item.BaseTemplate == SPListTemplateType.HomePageLibrary)
			{
				result = item as SPDocumentLibrary;
				break;
			}
		}
		return result;
	}

	public static SPListItemCollection GetPageItems(SPList spList, SPFolder spFolder)
	{
		if (spList == null)
		{
			return null;
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.Folder = spFolder;
		sPQuery.IncludeMandatoryColumns = true;
		sPQuery.Query = "<Where><Eq><FieldRef Name=\"File_x0020_Type\"/><Value Type=\"Text\">aspx</Value></Eq></Where><OrderBy><FieldRef Name=\"Order\" /></OrderBy>";
		sPQuery.ViewFields = "<FieldRef Name=\"Description\"></FieldRef><FieldRef Name=\"BaseName\"></FieldRef><FieldRef Name=\"FSObjType\"></FieldRef><FieldRef Name=\"FileLeafRef\"></FieldRef><FieldRef Name=\"FileDirRef\"></FieldRef><FieldRef Name=\"File_x0020_Type\"></FieldRef><FieldRef Name=\"Last_x0020_Modified\" TextOnly=\"TRUE\"/>";
		return spList.GetItems(sPQuery);
	}

	public static SPListItemCollection GetAllPages(SPList spList, SPFolder spFolder, string strRoot, string strSubFolder)
	{
		if (spList == null)
		{
			return null;
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.Folder = spFolder;
		sPQuery.IncludeMandatoryColumns = true;
		sPQuery.Query = "<Where><And><Eq><FieldRef Name=\"File_x0020_Type\"/><Value Type=\"Text\">aspx</Value></Eq><Or><Eq><FieldRef Name=\"FileDirRef\"/><Value Type=\"Text\">" + strRoot + "</Value></Eq><Eq><FieldRef Name=\"FileDirRef\"/><Value Type=\"Text\">" + strSubFolder + "</Value></Eq></Or></And></Where><OrderBy><FieldRef Name=\"FileDirRef\" /><FieldRef Name=\"Order\" /></OrderBy>";
		sPQuery.ViewAttributes = "Scope=\"Recursive\"";
		sPQuery.MeetingInstanceId = -2;
		sPQuery.ViewFields = "<FieldRef Name=\"Description\"></FieldRef><FieldRef Name=\"BaseName\"></FieldRef><FieldRef Name=\"FSObjType\"></FieldRef><FieldRef Name=\"FileLeafRef\"></FieldRef><FieldRef Name=\"FileDirRef\"></FieldRef><FieldRef Name=\"File_x0020_Type\"></FieldRef><FieldRef Name=\"Last_x0020_Modified\" TextOnly=\"TRUE\"/>";
		return spList.GetItems(sPQuery);
	}

	public static bool IsRecurringOrMultipleMWS(SPWeb spWeb)
	{
		if (spWeb == null)
		{
			return false;
		}
		if (spWeb.MeetingCount != -1)
		{
			return spWeb.MeetingCount > 1;
		}
		return true;
	}

	public static string GetMtgShowToolPaneEvent(MtgToolPaneState state)
	{
		return "javascript:MtgTlPart_ShowToolPane('" + state.ToString("D") + "');";
	}

	public static MtgToolPaneState GetToolPaneState(Page page, MtgToolPaneState defaultState)
	{
		MtgToolPaneState result = defaultState;
		if (page == null || page.Request == null)
		{
			return result;
		}
		if (SPRequestParameterUtility.GetValue<string>(page.Request, "MtgTlPart_State", SPRequestParameterSource.Form) != null)
		{
			result = (MtgToolPaneState)SPRequestParameterUtility.GetValue<int?>(page.Request, "MtgTlPart_State", SPRequestParameterSource.Form).Value;
		}
		else if (!page.IsPostBack && SPRequestParameterUtility.IsNotNull(page.Request))
		{
			int? value = SPRequestParameterUtility.GetValue<int?>(page.Request, "ToolPaneState");
			if (value.HasValue)
			{
				result = (MtgToolPaneState)value.Value;
			}
		}
		return result;
	}

	public static string GetOpenToolPaneQuery(Page page)
	{
		string text = "";
		if (page != null && WebPartManager.GetCurrentWebPartManager(page) is SPWebPartManager { toolPane: not null } sPWebPartManager)
		{
			if (sPWebPartManager.DisplayMode == SPWebPartManager.ExtensibleViewDisplayMode)
			{
				text = text + "?DisplayMode=" + SPWebPartManager.ExtensibleViewDisplayMode.Name;
				text = text + "&ToolPaneState=" + (int)GetToolPaneState(page, MtgToolPaneState.MtgReorderPage);
				text += "&WPID=MtgTlPart_NavBar";
			}
			else if (sPWebPartManager.DisplayMode != WebPartManager.EditDisplayMode)
			{
				text = text + "?DisplayMode=" + sPWebPartManager.DisplayMode.Name;
			}
		}
		return text;
	}

	public static bool ShowCustomizeLink(HttpContext context)
	{
		bool result = false;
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
			result = contextWeb.DoesUserHavePermissions(SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.DeleteListItems | SPBasePermissions.ManageLists) && contextWeb.WebPartManager.CanCustomizePages && (Utility.BrowserIsIE55OrAbove(context.Request.Browser) || Utility.BrowserIsFF20OrAbove(context.Request.Browser));
		}
		return result;
	}

	public static string GetLeafName(SPListItem item)
	{
		return item?.GetValue("BaseName")?.ToString();
	}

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

	public static bool IsDefaultHomepage(SPWeb spWeb, HttpRequest request)
	{
		if (spWeb == null)
		{
			return false;
		}
		string webRelativeUrlFromUrl = spWeb.GetWebRelativeUrlFromUrl(SPGlobal.GetVTIRequestUrl(request, spWeb.Request).ToString(), includeQueryString: false, canonicalizeUrl: false);
		return SPUtility.StsCompareStrings(webRelativeUrlFromUrl, "default.aspx");
	}

	internal static bool IsListTemplateShownForInsert(SPListTemplateType templateType)
	{
		switch (templateType)
		{
		case SPListTemplateType.DocumentLibrary:
		case SPListTemplateType.Links:
		case SPListTemplateType.DiscussionBoard:
		case SPListTemplateType.PictureLibrary:
		case SPListTemplateType.TasksWithTimelineAndHierarchy:
		case SPListTemplateType.Agenda:
		case SPListTemplateType.MeetingUser:
		case SPListTemplateType.Decision:
		case SPListTemplateType.MeetingObjective:
		case SPListTemplateType.TextBox:
		case SPListTemplateType.ThingsToBring:
			return true;
		default:
			return false;
		}
	}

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
			foreach (SPList list in web.Lists)
			{
				string text3 = list.Title.ToLower(web.Locale);
				if (text3.StartsWith(text2, ignoreCase: false, web.Locale))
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
					string key = text2 + i.ToString(CultureInfo.InvariantCulture);
					if (!dictionary.ContainsKey(key))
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
}
