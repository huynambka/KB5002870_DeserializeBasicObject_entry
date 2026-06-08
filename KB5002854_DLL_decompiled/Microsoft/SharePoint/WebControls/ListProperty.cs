using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:ListProperty runat=\"server\" />")]
public class ListProperty : SPControl
{
	private string m_strList;

	private string m_strCssClass;

	private string m_strProperty;

	private ClusteredDirectionalSeparatorArrow m_separatorArrow;

	public string List
	{
		get
		{
			if (m_strList == null)
			{
				Guid listId = SPContext.Current.ListId;
				if (listId != Guid.Empty)
				{
					m_strList = listId.ToString("B");
				}
			}
			return m_strList;
		}
		set
		{
			m_strList = value;
		}
	}

	public string CssClass
	{
		get
		{
			return m_strCssClass;
		}
		set
		{
			m_strCssClass = value;
		}
	}

	public string Property
	{
		get
		{
			return m_strProperty;
		}
		set
		{
			m_strProperty = value;
		}
	}

	private void RenderValue(HtmlTextWriter output, string s)
	{
		if (CssClass != null)
		{
			output.Write("<div class='");
			SPHttpUtility.HtmlEncode(CssClass, output);
			output.Write("'>");
			output.Write(SPHttpUtility.NoEncode(s));
			output.Write("</div>");
		}
		else
		{
			output.Write(s);
		}
	}

	private void RenderLink(HtmlTextWriter output, string url, string title)
	{
		HyperLink hyperLink = new HyperLink();
		hyperLink.NavigateUrl = url;
		hyperLink.Text = SPHttpUtility.HtmlEncode(title);
		hyperLink.RenderControl(output);
	}

	private string SolutionActionTitle(SPList list)
	{
		string result = null;
		if (list != null && list.BaseTemplate == SPListTemplateType.SolutionCatalog && Context != null && Context.Request != null)
		{
			switch (SPRequestParameterUtility.GetValue<string>(Context.Request, "Op"))
			{
			case "ACT":
				result = SPResource.GetString("solutiongallery_PageTitleActivate");
				break;
			case "DEA":
				result = SPResource.GetString("solutiongallery_PageTitleDeactivate");
				break;
			case "UPG":
				result = SPResource.GetString("solutiongallery_PageTitleUpgrade");
				break;
			}
		}
		return result;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		Controls.Clear();
		if (string.Equals(Property, "TitleBreadcrumb"))
		{
			m_separatorArrow = new ClusteredDirectionalSeparatorArrow();
			m_separatorArrow.ClassName = "s4-lvtitleseparator";
			Controls.Add(m_separatorArrow);
		}
	}

	private void BuildRenderBreadcrumb(HtmlTextWriter output, SPList currentList)
	{
		SPContext current = SPContext.Current;
		if (currentList == null || current == null)
		{
			return;
		}
		string title = currentList.Title;
		string titleOrFolderName = currentList.TitleOrFolderName;
		string rootFolderUrl = currentList.RootFolderUrl;
		string rootFolderUrl2 = current.RootFolderUrl;
		if (!string.IsNullOrEmpty(title))
		{
			HyperLink hyperLink = new HyperLink();
			hyperLink.NavigateUrl = rootFolderUrl;
			hyperLink.Text = SPHttpUtility.HtmlEncode(title);
			hyperLink.RenderControl(output);
		}
		if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(titleOrFolderName) || string.Equals(rootFolderUrl, rootFolderUrl2, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		if (m_separatorArrow != null)
		{
			m_separatorArrow.RenderControl(output);
		}
		string text = string.Empty;
		if (!string.IsNullOrEmpty(rootFolderUrl2) && rootFolderUrl2.StartsWith(rootFolderUrl, StringComparison.OrdinalIgnoreCase))
		{
			text = rootFolderUrl2.Substring(rootFolderUrl.Length);
		}
		string text2 = string.Empty;
		if (!string.IsNullOrEmpty(text) && text.Length >= titleOrFolderName.Length)
		{
			text2 = text.Substring(0, text.Length - titleOrFolderName.Length);
		}
		if (!string.IsNullOrEmpty(text2) && !string.Equals(text2, "/", StringComparison.OrdinalIgnoreCase))
		{
			string text3 = string.Empty;
			string[] array = text2.Split('/');
			string[] array2 = array;
			foreach (string text4 in array2)
			{
				if (!string.IsNullOrEmpty(text4))
				{
					string valueToEncode = HttpUtility.UrlDecode(text4);
					text3 = text3 + "&gt; " + SPHttpUtility.HtmlEncode(valueToEncode) + " ";
				}
			}
			if (!string.IsNullOrEmpty(text3))
			{
				output.Write("<span class=\"s4-lvhidesubfolders\" title=\"" + text3 + ">\">&#133;</span>");
			}
		}
		if (!string.IsNullOrEmpty(titleOrFolderName))
		{
			output.Write(SPHttpUtility.HtmlEncode(titleOrFolderName));
		}
	}

	private void RenderViewTitle(HtmlTextWriter output)
	{
		string valueToEncode = SPResource.GetString("ViewSelectorDefaultText");
		SPViewContext viewContext = SPContext.Current.ViewContext;
		if (viewContext != null && viewContext.View != null)
		{
			SPView view = viewContext.View;
			if (!string.IsNullOrEmpty(view.Title))
			{
				valueToEncode = view.Title;
			}
		}
		RenderValue(output, SPHttpUtility.HtmlEncode(valueToEncode));
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (SPControl.NewSPMonitoredScope("ListProperty Control Render"))
		{
			if (Context == null || SPContext.Current.InSavePostBack)
			{
				return;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			SPRequest request = contextWeb.Request;
			SPList list = SPContext.Current.List;
			if (list != null)
			{
				switch (Property)
				{
				case "Title":
					if (!string.IsNullOrEmpty(list.Title))
					{
						RenderValue(output, SPHttpUtility.HtmlEncode(list.Title));
					}
					return;
				case "TitleOrFolder":
				{
					string titleOrFolderName = list.TitleOrFolderName;
					if (!string.IsNullOrEmpty(titleOrFolderName))
					{
						RenderValue(output, SPHttpUtility.HtmlEncode(titleOrFolderName));
					}
					return;
				}
				case "Description":
					if (!string.IsNullOrEmpty(list.Description))
					{
						RenderValue(output, SPHttpUtility.NoEncode(SPUtility.AutoHyperLinking(contextWeb, list.Description)));
					}
					return;
				case "SolutionActionTitle":
				{
					string text = SolutionActionTitle(list);
					if (!string.IsNullOrEmpty(text))
					{
						RenderValue(output, SPHttpUtility.HtmlEncode(text));
					}
					return;
				}
				case "TitleBreadcrumb":
					BuildRenderBreadcrumb(output, list);
					return;
				case "CurrentViewTitle":
					RenderViewTitle(output);
					return;
				case "LinkTitle":
				{
					string title = list.Title;
					string rootFolderUrl = list.RootFolderUrl;
					RenderLink(output, rootFolderUrl, title);
					return;
				}
				}
			}
			if ("RelativeFolderPath" == Property)
			{
				string text2 = SPRequestParameterUtility.GetValue<string>(Context.Request, "RootFolder");
				if (string.IsNullOrEmpty(text2) && SPMeeting.IsMeetingWorkspaceWeb(contextWeb))
				{
					contextWeb.MeetingInformation.InitInstanceInfo();
					text2 = contextWeb.MeetingInformation.GetListViewRootFolder(List, text2, null);
				}
				if (text2 != null && text2.Length > 0)
				{
					if ("*" != text2)
					{
						request.SetVar(contextWeb.Url, "RootFolder", text2);
					}
				}
				else
				{
					Property = null;
				}
			}
			if (!string.IsNullOrEmpty(List) && !string.IsNullOrEmpty(Property))
			{
				SPStringCallback sPStringCallback = new SPStringCallback();
				request.RenderListProperty(base.PageUri.ToString(), List, Property, (ISPDataCallback)(object)sPStringCallback);
				string stringResult = sPStringCallback.StringResult;
				if (!string.IsNullOrEmpty(stringResult))
				{
					RenderValue(output, stringResult);
				}
			}
		}
	}
}
