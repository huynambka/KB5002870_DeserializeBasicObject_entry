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
public class ManageCategoriesPage : PJWebPage
{
	internal const string SELECTED = "SELECTED";

	protected ToolbarButton btnAdd;

	protected ToolbarButton btnDelete;

	protected XmlGrid idGrdCategories;

	protected Toolbar Toolbar;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.ManageCategories;
		}
	}

	public override bool DisabledInSharePointPermissionMode => true;

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		InitControls();
		LogUserEngagement("ManageCategories");
	}

	protected void InitControls()
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_MANAGECATEGORIES");
		InitToolbar();
		InitCategoriesXmlGrid();
	}

	protected void InitCategoriesXmlGrid()
	{
		SecurityCategoriesDataSet securityCategoriesDataSet = base.PjContext.PSI.PWAWebService.SecurityReadCategorySummariesAll();
		DataColumn dataColumn = new DataColumn("SELECTED", typeof(bool));
		dataColumn.DefaultValue = "0";
		securityCategoriesDataSet.SecurityCategories.Columns.Add(dataColumn);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			idGrdCategories.GridStructure = GetCategoriesStruct(base.PjContext);
			idGrdCategories.HeaderStyle.Height = new Unit(22);
		}
		idGrdCategories.DataSource = securityCategoriesDataSet.SecurityCategories;
		idGrdCategories.AllowSorting = true;
		idGrdCategories.AllowPaging = true;
		idGrdCategories.PageSize = 100;
		idGrdCategories.BackImageUrl = "";
		idGrdCategories.DataBind();
	}

	internal static XmlGridStructure GetCategoriesStruct(PJContext pjContext)
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridCheckboxColumn xmlGridCheckboxColumn = new XmlGridCheckboxColumn("SELECTED", "", "SELECTED", editable: true, pjContext);
		xmlGridCheckboxColumn.ItemStyle.HorizontalAlign = HorizontalAlign.Center;
		XmlGridLinkColumn xmlGridLinkColumn = new XmlGridLinkColumn("WSEC_CAT_NAME", PJUtility.GetLocalizedString("ADMIN_CATEGORIES_TABLE_NAME"), "WSEC_CAT_NAME", editable: false, pjContext);
		XmlGridTextColumn value = new XmlGridTextColumn("WSEC_CAT_DESC", PJUtility.GetLocalizedString("ADMIN_GROUPS_TABLE_DESCRIPTION"), "WSEC_CAT_DESC", editable: false, pjContext);
		xmlGridStructure.KeyColumn = "WSEC_CAT_UID";
		xmlGridStructure.Columns.Add(xmlGridCheckboxColumn);
		xmlGridStructure.Columns.Add(xmlGridLinkColumn);
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.AddSortColumn("WSEC_CAT_NAME", ListSortDirection.Ascending);
		xmlGridLinkColumn.Url = "javascript:Category_CreateResponse('{0}')";
		xmlGridLinkColumn.Tooltip = PJUtility.GetLocalizedString("ADMIN_MANAGECATEGORIES_NAME_TIP");
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.CellOnly;
		xmlGridStructure.AllowMultiSelect = false;
		xmlGridStructure.AllowRowInsert = false;
		xmlGridStructure.AllowRowDelete = false;
		return xmlGridStructure;
	}

	protected void InitToolbar()
	{
		btnAdd = new ToolbarButton("AddCategory", PJUtility.GetLocalizedString("ADMIN_CATEGORIES_ADD_CATEGORY_BTN"), PJUtility.GetLocalizedString("ADMIN_CATEGORIES_ADD_CATEGORY_BTN"), "$", PJUtility.PWAImagePath("newitem.gif"), PJUtility.GetLocalizedString("ADMIN_CATEGORIES_ADD_CATEGORY_BTN"), null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
		btnDelete = new ToolbarButton("DeleteCategory", PJUtility.GetLocalizedString("ADMIN_CATEGORIES_DELETE_CATEGORIES_BTN"), PJUtility.GetLocalizedString("ADMIN_CATEGORIES_DELETE_CATEGORIES_BTN"), "$", PJUtility.PWAImagePath("delete.gif"), PJUtility.GetLocalizedString("ADMIN_CATEGORIES_DELETE_CATEGORIES_BTN"), null, fDisplayState: true, fEnabledState: false, ToolbarButton.TriState.None);
		btnAdd.OnClientClick = "Category_AddNewCategory();";
		btnDelete.OnClientClick = "Category_DeleteSelectedCategories();";
		Toolbar.PjContext = base.PjContext;
		Toolbar.Add(btnAdd);
		Toolbar.Add(btnDelete);
	}

	protected override string ProcessCallback(string arg)
	{
		return new ManageCategoriesCallBack().ProcessCallBack(arg);
	}
}
