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

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200231C RID: 8988
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	internal sealed class SPListViewWebPartPageComponent : SPWebPartPageComponent
	{
		// Token: 0x06016100 RID: 90368 RVA: 0x0086EAB4 File Offset: 0x0086CCB4
		public SPListViewWebPartPageComponent(string id, XsltListViewWebPart webPart)
			: base(id, webPart)
		{
			this.m_xsltListViewWebPart = webPart;
			if (this.m_xsltListViewWebPart != null)
			{
				this.m_xsltListViewWebPart.EnsureView();
				this.m_view = webPart.view;
			}
		}

		// Token: 0x06016101 RID: 90369 RVA: 0x0086EAE4 File Offset: 0x0086CCE4
		public SPListViewWebPartPageComponent(string id, ListViewWebPart webPart)
			: base(id, webPart)
		{
			this.m_listViewWebPart = webPart;
			if (this.m_listViewWebPart != null)
			{
				this.m_view = this.m_listViewWebPart.View;
			}
		}

		// Token: 0x06016102 RID: 90370 RVA: 0x0086EB0E File Offset: 0x0086CD0E
		public SPListViewWebPartPageComponent(string id, SPList list, SPView view)
			: base(id, null)
		{
			this.m_list = list;
			this.m_view = view;
		}

		// Token: 0x06016103 RID: 90371 RVA: 0x0086EB26 File Offset: 0x0086CD26
		protected override void Render(HtmlTextWriter output)
		{
			base.Render(output);
		}

		// Token: 0x06016104 RID: 90372 RVA: 0x0086EB30 File Offset: 0x0086CD30
		private void RenderNewMenuItemsJSON(HtmlTextWriter output)
		{
			if (base.NewMenuItems.Count == 0)
			{
				return;
			}
			output.Write("[");
			foreach (object obj in base.NewMenuItems)
			{
				NewMenuItem newMenuItem = (NewMenuItem)obj;
				bool flag = false;
				output.Write("{");
				if (base.WriteFieldJSON("LabelText", flag, newMenuItem.Text, output, false))
				{
					flag = true;
				}
				if (base.WriteFieldJSON("Image32by32", flag, newMenuItem.Image32by32, output, false))
				{
					flag = true;
				}
				if (base.WriteFieldJSON("Image16by16", flag, newMenuItem.Image16by16, output, false))
				{
					flag = true;
				}
				if (base.WriteFieldJSON("Description", flag, newMenuItem.Description, output, false))
				{
					flag = true;
				}
				if (base.WriteFieldJSON("Action", flag, newMenuItem.Action, output, false))
				{
					flag = true;
				}
				if (base.WriteFieldJSON("IsFolder", flag, newMenuItem.IsFolder ? "true" : "false", output, false))
				{
				}
				output.Write("}");
			}
			output.Write("]");
		}

		// Token: 0x17006940 RID: 26944
		// (get) Token: 0x06016105 RID: 90373 RVA: 0x0086EC68 File Offset: 0x0086CE68
		private SPList List
		{
			get
			{
				if (this.m_listViewWebPart != null)
				{
					return this.m_listViewWebPart.List;
				}
				if (this.m_xsltListViewWebPart != null)
				{
					return this.m_xsltListViewWebPart.SPList;
				}
				return this.m_list;
			}
		}

		// Token: 0x06016106 RID: 90374 RVA: 0x0086EC98 File Offset: 0x0086CE98
		private void WriteClientPageComponentName(HtmlTextWriter output)
		{
			SPList list = this.List;
			if (this.m_view != null && SPUtility.StsCompareStrings(this.m_view.Type, "CALENDAR"))
			{
				output.Write("SP.Ribbon.CalendarListPageComponent");
				return;
			}
			if (list.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy)
			{
				output.Write("SP.Ribbon.TasksWebPartPageComponent");
				return;
			}
			SPListTemplateType baseTemplate = list.BaseTemplate;
			if (baseTemplate > SPListTemplateType.AccessRequest)
			{
				switch (baseTemplate)
				{
				case SPListTemplateType.CallTrack:
				case SPListTemplateType.Circulation:
					break;
				default:
					if (baseTemplate != SPListTemplateType.Timecard)
					{
						goto IL_00AB;
					}
					break;
				}
				output.Write("SP.Ribbon.GroupBoardWebPartPageComponent");
				return;
			}
			if (baseTemplate == SPListTemplateType.SolutionCatalog)
			{
				output.Write("SP.Ribbon.SolutionsPageComponent");
				return;
			}
			if (baseTemplate == SPListTemplateType.AccessRequest)
			{
				output.Write("SP.Ribbon.AccessRequestsWebPartPageComponent");
				return;
			}
			IL_00AB:
			SPBaseType baseType = list.BaseType;
			if (baseType == SPBaseType.DocumentLibrary)
			{
				output.Write("SP.Ribbon.DocLibWebPartPageComponent");
				return;
			}
			output.Write("SP.Ribbon.GenericListWebPartPageComponent");
		}

		// Token: 0x06016107 RID: 90375 RVA: 0x0086ED74 File Offset: 0x0086CF74
		private void GenerateCalendarPageComponentArgs(HtmlTextWriter output, SPList list, string toolbarDataName)
		{
			if (list.EnablePeopleSelector && list.ParentWeb.CurrentUser != null)
			{
				SPUser currentUser = list.ParentWeb.CurrentUser;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(CalendarUserInfo.GetUserObjectJSON(currentUser));
				foreach (object obj in currentUser.Groups)
				{
					SPGroup spgroup = (SPGroup)obj;
					stringBuilder.Append(',');
					stringBuilder.Append(CalendarUserInfo.GetUserObjectJSON(spgroup));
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

		// Token: 0x06016108 RID: 90376 RVA: 0x0086EEB0 File Offset: 0x0086D0B0
		protected override void RenderPageComponentScript(HtmlTextWriter output, string toolbarDataName)
		{
			SPView spview;
			if (this.m_view != null)
			{
				spview = this.m_view;
			}
			else
			{
				spview = base.RenderContext.ViewContext.View;
			}
			SPWeb parentWeb = spview.ParentList.ParentWeb;
			output.Write("\n");
			if (this.m_xsltListViewWebPart != null)
			{
				output.Write("window['toolbarData");
				output.Write(this.m_xsltListViewWebPart._wpq);
				output.Write("'] = ");
				output.Write(toolbarDataName);
				output.Write(";\n");
			}
			output.Write(toolbarDataName);
			output.Write("['ViewId']='");
			output.Write(spview.ID);
			output.Write("';\n");
			output.Write(toolbarDataName);
			output.Write("['ViewName']='");
			output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(spview.Title));
			output.Write("';\n");
			output.Write(toolbarDataName);
			output.Write("['ViewReadOnly']='");
			output.Write(spview.ReadOnlyView ? "true" : "false");
			output.Write("';\n");
			output.Write(toolbarDataName);
			output.Write("['BaseViewId']='");
			output.Write(spview.BaseViewID);
			output.Write("';\n");
			output.Write(toolbarDataName);
			output.Write("['ListId']='");
			output.Write(spview.ParentList.ID);
			output.Write("';\n");
			output.Write(toolbarDataName);
			output.Write("['ListEnableAttachments']='");
			output.Write(spview.ParentList.EnableAttachments.ToString(CultureInfo.InvariantCulture));
			output.Write("';\n");
			output.Write(toolbarDataName);
			output.Write("['ListBaseType']='");
			output.Write(Convert.ToInt32(spview.ParentList.BaseType, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
			output.Write("';\n");
			output.Write(toolbarDataName);
			output.Write("['ListTemplateType']='");
			output.Write(Convert.ToInt32(spview.ParentList.BaseTemplate, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
			output.Write("';\n");
			output.Write(toolbarDataName);
			output.Write("['ListPermissions']='");
			output.Write(SPUtility.BasePermissionsToJson(spview.ParentList.EffectiveBasePermissionsForUI));
			output.Write("';\n");
			output.Write(toolbarDataName);
			output.Write("['ListFolderPermissions']='");
			output.Write(SPUtility.BasePermissionsToJson(spview.ParentList.EffectiveFolderPermissionsForUI));
			output.Write("';\n");
			output.Write(toolbarDataName);
			output.Write("['ListHasExternalDataSource']='");
			output.Write(spview.ParentList.HasExternalDataSource.ToString(CultureInfo.InvariantCulture));
			output.Write("';\n");
			output.Write(toolbarDataName);
			output.Write("['ServerRelativeWebUrl']='");
			output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(parentWeb.ServerRelativeUrl));
			output.Write("';\n");
			output.Write(toolbarDataName);
			output.Write("['IsAppWeb']=");
			output.Write(parentWeb.IsAppWeb ? "true" : "false");
			output.Write(";\n");
			if (SPUtility.StsCompareStrings(spview.Type, "CALENDAR"))
			{
				this.GenerateCalendarPageComponentArgs(output, this.List, toolbarDataName);
			}
			output.Write("SP.Ribbon.PageManager.get_instance().addPageComponent(new ");
			this.WriteClientPageComponentName(output);
			output.Write("('");
			output.Write(SPHttpUtility.EcmaScriptStringLiteralEncode(this.Id));
			output.Write("',");
			output.Write(toolbarDataName);
			output.Write("));");
			output.Write("\n}\n");
		}

		// Token: 0x0400E22C RID: 57900
		private SPList m_list;

		// Token: 0x0400E22D RID: 57901
		private SPView m_view;

		// Token: 0x0400E22E RID: 57902
		private XsltListViewWebPart m_xsltListViewWebPart;

		// Token: 0x0400E22F RID: 57903
		private ListViewWebPart m_listViewWebPart;
	}
}
