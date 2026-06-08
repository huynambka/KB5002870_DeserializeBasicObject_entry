using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.ApplicationPages.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPListViewWebPartPageComponent : SPWebPartPageComponent
{
	private SPList m_list;

	private SPView m_view;

	private XsltListViewWebPart m_xsltListViewWebPart;

	private ListViewWebPart m_listViewWebPart;

	private SPList List
	{
		get
		{
			if (m_listViewWebPart != null)
			{
				return m_listViewWebPart.List;
			}
			if (m_xsltListViewWebPart != null)
			{
				return m_xsltListViewWebPart.SPList;
			}
			return m_list;
		}
	}

	public SPListViewWebPartPageComponent(string id, XsltListViewWebPart webPart)
		: base(id, webPart)
	{
		m_xsltListViewWebPart = webPart;
		if (m_xsltListViewWebPart != null)
		{
			m_xsltListViewWebPart.EnsureView();
			m_view = webPart.view;
		}
	}

	public SPListViewWebPartPageComponent(string id, ListViewWebPart webPart)
		: base(id, webPart)
	{
		m_listViewWebPart = webPart;
		if (m_listViewWebPart != null)
		{
			m_view = m_listViewWebPart.View;
		}
	}

	public SPListViewWebPartPageComponent(string id, SPList list, SPView view)
		: base(id, null)
	{
		m_list = list;
		m_view = view;
	}

	protected override void Render(HtmlTextWriter output)
	{
		base.Render(output);
	}

	private void RenderNewMenuItemsJSON(HtmlTextWriter output)
	{
		if (base.NewMenuItems.Count == 0)
		{
			return;
		}
		output.Write("[");
		foreach (NewMenuItem newMenuItem in base.NewMenuItems)
		{
			bool commaBefore = false;
			output.Write("{");
			if (WriteFieldJSON("LabelText", commaBefore, newMenuItem.Text, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("Image32by32", commaBefore, newMenuItem.Image32by32, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("Image16by16", commaBefore, newMenuItem.Image16by16, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("Description", commaBefore, newMenuItem.Description, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("Action", commaBefore, newMenuItem.Action, output, writeIfNull: false))
			{
				commaBefore = true;
			}
			if (WriteFieldJSON("IsFolder", commaBefore, newMenuItem.IsFolder ? "true" : "false", output, writeIfNull: false))
			{
				commaBefore = true;
			}
			output.Write("}");
		}
		output.Write("]");
	}

	private void WriteClientPageComponentName(HtmlTextWriter output)
	{
		SPList list = List;
		if (m_view != null && SPUtility.StsCompareStrings(m_view.Type, "CALENDAR"))
		{
			output.Write("SP.Ribbon.CalendarListPageComponent");
			return;
		}
		if (list.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy)
		{
			output.Write("SP.Ribbon.TasksWebPartPageComponent");
			return;
		}
		switch (list.BaseTemplate)
		{
		case SPListTemplateType.SolutionCatalog:
			output.Write("SP.Ribbon.SolutionsPageComponent");
			return;
		case SPListTemplateType.AccessRequest:
			output.Write("SP.Ribbon.AccessRequestsWebPartPageComponent");
			return;
		case SPListTemplateType.CallTrack:
		case SPListTemplateType.Circulation:
		case SPListTemplateType.Timecard:
			output.Write("SP.Ribbon.GroupBoardWebPartPageComponent");
			return;
		}
		SPBaseType baseType = list.BaseType;
		if (baseType == SPBaseType.DocumentLibrary)
		{
			output.Write("SP.Ribbon.DocLibWebPartPageComponent");
		}
		else
		{
			output.Write("SP.Ribbon.GenericListWebPartPageComponent");
		}
	}

	private void GenerateCalendarPageComponentArgs(HtmlTextWriter output, SPList list, string toolbarDataName)
	{
		if (list.EnablePeopleSelector && list.ParentWeb.CurrentUser != null)
		{
			SPUser currentUser = list.ParentWeb.CurrentUser;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(CalendarUserInfo.GetUserObjectJSON(currentUser));
			foreach (SPGroup group in currentUser.Groups)
			{
				stringBuilder.Append(',');
				stringBuilder.Append(CalendarUserInfo.GetUserObjectJSON(group));
			}
			output.Write(toolbarDataName);
			output.Write("['CurrentUserInfo']=[");
			output.Write(stringBuilder.ToString());
			output.Write("];\n");
		}
		output.Write(toolbarDataName);
		output.Write("['EnablePeopleSelector']=");
		output.Write(list.EnablePeopleSelector ? "true" : "false");
		output.Write(";\n");
		output.Write(toolbarDataName);
		output.Write("['EnableResourceSelector']=");
		output.Write(list.EnableResourceSelector ? "true" : "false");
		output.Write(";\n");
	}

	protected override void RenderPageComponentScript(HtmlTextWriter output, string toolbarDataName)
	{
		SPView sPView = ((m_view == null) ? base.RenderContext.ViewContext.View : m_view);
		SPWeb parentWeb = sPView.ParentList.ParentWeb;
		output.Write("\n");
		if (m_xsltListViewWebPart != null)
		{
			output.Write("window['toolbarData");
			output.Write(m_xsltListViewWebPart._wpq);
			output.Write("'] = ");
			output.Write(toolbarDataName);
			output.Write(";\n");
		}
		output.Write(toolbarDataName);
		output.Write("['ViewId']='");
		output.Write(sPView.ID);
		output.Write("';\n");
		output.Write(toolbarDataName);
		output.Write("['ViewName']='");
		output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(sPView.Title));
		output.Write("';\n");
		output.Write(toolbarDataName);
		output.Write("['ViewReadOnly']='");
		output.Write(sPView.ReadOnlyView ? "true" : "false");
		output.Write("';\n");
		output.Write(toolbarDataName);
		output.Write("['BaseViewId']='");
		output.Write(sPView.BaseViewID);
		output.Write("';\n");
		output.Write(toolbarDataName);
		output.Write("['ListId']='");
		output.Write(sPView.ParentList.ID);
		output.Write("';\n");
		output.Write(toolbarDataName);
		output.Write("['ListEnableAttachments']='");
		output.Write(sPView.ParentList.EnableAttachments.ToString(CultureInfo.InvariantCulture));
		output.Write("';\n");
		output.Write(toolbarDataName);
		output.Write("['ListBaseType']='");
		output.Write(Convert.ToInt32(sPView.ParentList.BaseType, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
		output.Write("';\n");
		output.Write(toolbarDataName);
		output.Write("['ListTemplateType']='");
		output.Write(Convert.ToInt32(sPView.ParentList.BaseTemplate, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
		output.Write("';\n");
		output.Write(toolbarDataName);
		output.Write("['ListPermissions']='");
		output.Write(SPUtility.BasePermissionsToJson(sPView.ParentList.EffectiveBasePermissionsForUI));
		output.Write("';\n");
		output.Write(toolbarDataName);
		output.Write("['ListFolderPermissions']='");
		output.Write(SPUtility.BasePermissionsToJson(sPView.ParentList.EffectiveFolderPermissionsForUI));
		output.Write("';\n");
		output.Write(toolbarDataName);
		output.Write("['ListHasExternalDataSource']='");
		output.Write(sPView.ParentList.HasExternalDataSource.ToString(CultureInfo.InvariantCulture));
		output.Write("';\n");
		output.Write(toolbarDataName);
		output.Write("['ServerRelativeWebUrl']='");
		output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(parentWeb.ServerRelativeUrl));
		output.Write("';\n");
		output.Write(toolbarDataName);
		output.Write("['IsAppWeb']=");
		output.Write(parentWeb.IsAppWeb ? "true" : "false");
		output.Write(";\n");
		if (SPUtility.StsCompareStrings(sPView.Type, "CALENDAR"))
		{
			GenerateCalendarPageComponentArgs(output, List, toolbarDataName);
		}
		output.Write("SP.Ribbon.PageManager.get_instance().addPageComponent(new ");
		WriteClientPageComponentName(output);
		output.Write("('");
		output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(Id));
		output.Write("',");
		output.Write(toolbarDataName);
		output.Write("));");
		output.Write("\n}\n");
	}
}
