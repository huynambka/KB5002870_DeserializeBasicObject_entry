using System;
using System.ComponentModel;
using System.Data;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ManageTemplatesPage : PJWebPage
{
	protected internal const string SELECTED = "SELECTED";

	protected XmlGrid idGrdTemplates;

	protected Toolbar Toolbar;

	protected ToolbarButton btnDelete;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.ManageTemplates;
		}
	}

	public override bool DisabledInSharePointPermissionMode => true;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		InitControls();
		LogUserEngagement("ManageTemplates");
	}

	protected void InitControls()
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_MANAGETEMPLATES");
		InitToolbar();
		InitTemplatesXmlGrid();
	}

	protected void InitTemplatesXmlGrid()
	{
		SecurityTemplatesDataSet securityTemplatesDataSet = base.PjContext.PSI.PWAWebService.SecurityReadTemplateSummariesAll();
		DataColumn dataColumn = new DataColumn("SELECTED", typeof(bool));
		dataColumn.DefaultValue = "0";
		securityTemplatesDataSet.SecurityTemplates.Columns.Add(dataColumn);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idGrdTemplates.GridStructure = GetIdGrdTemplatesStruct(base.PjContext);
			idGrdTemplates.HeaderStyle.Height = new Unit(22);
		}
		idGrdTemplates.DataSource = securityTemplatesDataSet.SecurityTemplates;
		idGrdTemplates.AllowSorting = true;
		idGrdTemplates.AllowPaging = false;
		idGrdTemplates.BackImageUrl = "";
		idGrdTemplates.DataBind();
	}

	internal static XmlGridStructure GetIdGrdTemplatesStruct(PJContext pjContext)
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridCheckboxColumn xmlGridCheckboxColumn = new XmlGridCheckboxColumn("SELECTED", "", "SELECTED", editable: true, pjContext);
		xmlGridCheckboxColumn.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn("WSEC_TMPL_NAME", PJUtility.GetLocalizedString("ADMIN_TEMPLATES_TABLE_NAME"), "WSEC_TMPL_NAME", editable: false, pjContext);
		XmlGridTextColumn value = new XmlGridTextColumn("WSEC_TMPL_DESC", PJUtility.GetLocalizedString("ADMIN_TEMPLATES_TABLE_DESCRIPTION"), "WSEC_TMPL_DESC", editable: false, pjContext);
		xmlGridStructure.KeyColumn = "WSEC_TMPL_UID";
		xmlGridStructure.Columns.Add(xmlGridCheckboxColumn);
		xmlGridStructure.Columns.Add(xmlGridLinkColumn);
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.AddSortColumn("WSEC_TMPL_NAME", ListSortDirection.Ascending);
		xmlGridLinkColumn.Url = "javascript:Template_CreateResponse('{0}')";
		xmlGridLinkColumn.Tooltip = PJUtility.GetLocalizedString("ADMIN_TEMPLATES_EDIT_TEMPLATE_ALT");
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.CellOnly;
		xmlGridStructure.AllowMultiSelect = false;
		xmlGridStructure.AllowRowInsert = false;
		xmlGridStructure.AllowRowDelete = false;
		return xmlGridStructure;
	}

	protected void InitToolbar()
	{
		ToolbarButton toolbarButton = new ToolbarButton("AddTemplate", PJUtility.GetLocalizedString("ADMIN_TEMPLATES_BTN_ADD_TEMPLATE"), PJUtility.GetLocalizedString("ADMIN_TEMPLATES_BTN_ADD_TEMPLATE"), "$", PJUtility.PWAImagePath("newitem.gif"), PJUtility.GetLocalizedString("ADMIN_TEMPLATES_BTN_ADD_TEMPLATE"), null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
		btnDelete = new ToolbarButton("DeleteTemplate", PJUtility.GetLocalizedString("ADMIN_TEMPLATES_BTN_DELETE_TEMPLATE"), PJUtility.GetLocalizedString("ADMIN_TEMPLATES_BTN_DELETE_TEMPLATE"), "$", PJUtility.PWAImagePath("delete.gif"), PJUtility.GetLocalizedString("ADMIN_TEMPLATES_BTN_DELETE_TEMPLATE"), null, fDisplayState: true, fEnabledState: false, ToolbarButton.TriState.None);
		toolbarButton.OnClientClick = "Template_AddNewTemplate();";
		btnDelete.OnClientClick = "Template_DeleteSelectedTemplates();";
		Toolbar.PjContext = base.PjContext;
		Toolbar.Add(toolbarButton);
		Toolbar.Add(btnDelete);
	}

	protected override string ProcessCallback(string arg)
	{
		return new ManageTemplatesCallBack().ProcessCallBack(arg);
	}
}
