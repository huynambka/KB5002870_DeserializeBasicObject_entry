using System;
using System.ComponentModel;
using System.Data;
using System.Security.Permissions;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class CustomizeFieldsPage : PJWebPage
{
	protected int NumCF;

	protected int NumLT;

	protected bool auditingCustomFields;

	protected bool auditingLookupTables;

	protected Toolbar CustFldToolbar;

	protected ToolbarButton btnNewCF;

	protected ToolbarButton btnCopyCF;

	protected ToolbarButton btnDeleteCF;

	protected Toolbar LookupTblToolbar;

	protected ToolbarButton btnNewLT;

	protected ToolbarButton btnCopyLT;

	protected ToolbarButton btnDeleteLT;

	protected XmlGrid CustFldGrid;

	protected XmlGrid LookupTblGrid;

	private static string CustomFldGrid_SortColumn = "CustomFldGrid_SortColumn";

	private static string CustomFldGrid_SortOrder = "CustomFldGrid_SortOrder";

	private static string LookupTblGrid_SortColumn = "LookupTblGrid_SortColumn";

	private static string LookupTblGrid_SortOrder = "LookupTblGrid_SortOrder";

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.CustomizeFields;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_CUSTOMIZEFIELDS");
		InitCustomFieldToolbar();
		CustomFieldDataSet customFieldDataSet = base.PjContext.PSI.CustomFieldsWebService.ReadCustomFields("", autoCheckOut: false);
		LookupTableDataSet lookupTableDataSet = base.PjContext.PSI.LookupTableWebService.ReadLookupTables("", autoCheckOut: false, base.PjContext.PageLCID);
		DepartmentsDataSet deptds = base.PjContext.PSI.AdminWebService.ReadDepartments(base.PjContext.PageLCID);
		RemoveOptimizerCustomFieldsAndLookupTablesFromDataSet(customFieldDataSet, lookupTableDataSet);
		AddUIColumnsToCustomFieldDataSet(customFieldDataSet, lookupTableDataSet, deptds);
		AddUIColumnsToLookupTableDataSet(lookupTableDataSet);
		CustFldGrid.PagerStyle.Mode = PagerMode.NumericPages;
		CustFldGrid.AllowSorting = true;
		CustFldGrid.AllowPaging = false;
		CustFldGrid.BackImageUrl = "";
		if (!((Control)(object)this).Page.IsPostBack)
		{
			CustFldGrid.GridStructure = GetCFGridStructure(customFieldDataSet, lookupTableDataSet);
		}
		CustFldGrid.DataSource = customFieldDataSet;
		CustFldGrid.SortCommand += CustFldGrid_GridSortChange;
		CustFldGrid.DataBind();
		NumCF = customFieldDataSet.CustomFields.Count;
		InitLookupTableToolbar();
		LookupTblGrid.PagerStyle.Mode = PagerMode.NumericPages;
		LookupTblGrid.AllowSorting = true;
		LookupTblGrid.AllowPaging = false;
		LookupTblGrid.BackImageUrl = "";
		if (!((Control)(object)this).Page.IsPostBack)
		{
			LookupTblGrid.GridStructure = GetLTGridStructure(customFieldDataSet, lookupTableDataSet);
		}
		LookupTblGrid.DataSource = lookupTableDataSet;
		LookupTblGrid.SortCommand += LookupTblGrid_GridSortChange;
		LookupTblGrid.DataBind();
		NumLT = lookupTableDataSet.LookupTables.Count;
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "JsGrid.js", false, false);
		LogUserEngagement("CustomizeFields");
	}

	private void CustFldGrid_GridSortChange(object source, DataGridSortCommandEventArgs e)
	{
		_ = CustFldGrid.GridStructure.SortColumns[0];
		SetUserProperty(CustomFldGrid_SortColumn, CustFldGrid.GridStructure.SortColumns[0].datasrc);
		SetUserProperty(CustomFldGrid_SortOrder, (CustFldGrid.GridStructure.SortColumns[0].order == ListSortDirection.Ascending) ? "0" : "1");
	}

	private void LookupTblGrid_GridSortChange(object source, DataGridSortCommandEventArgs e)
	{
		_ = LookupTblGrid.GridStructure.SortColumns[0];
		SetUserProperty(LookupTblGrid_SortColumn, LookupTblGrid.GridStructure.SortColumns[0].datasrc);
		SetUserProperty(LookupTblGrid_SortOrder, (LookupTblGrid.GridStructure.SortColumns[0].order == ListSortDirection.Ascending) ? "0" : "1");
	}

	private string GetSortProperty(string sKey)
	{
		string text = string.Empty;
		try
		{
			text = GetUserProperty(sKey) as string;
			if (text == null)
			{
				text = string.Empty;
			}
		}
		catch
		{
		}
		return text;
	}

	protected void AddGridSortOrder(XmlGridStructure xmlgridStuct, string defaultSortColumn, string sortColumnUserProperty, string sortOrderUserProperty)
	{
		bool flag = false;
		bool flag2 = true;
		string text = GetSortProperty(sortColumnUserProperty);
		string sortProperty = GetSortProperty(sortOrderUserProperty);
		if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(sortProperty))
		{
			text = defaultSortColumn;
			flag = true;
		}
		else
		{
			for (int i = 0; i < xmlgridStuct.Columns.Count; i++)
			{
				if (xmlgridStuct.Columns[i].DataSrc == text)
				{
					flag = true;
					break;
				}
			}
			if (int.Parse(sortProperty, Thread.CurrentThread.CurrentCulture) == 1)
			{
				flag2 = false;
			}
		}
		if (flag)
		{
			xmlgridStuct.AddSortColumn(text, (!flag2) ? ListSortDirection.Descending : ListSortDirection.Ascending);
		}
	}

	protected void InitCustomFieldToolbar()
	{
		btnNewCF = new ToolbarButton("btnNewCF", GetLocalizedString("CUSTFLD_ADDFIELDBTN"), GetLocalizedString("CUSTFLD_ADDFIELDBTN_ALT"), "N", PJUtility.PWAImagePath("newitem.gif"), GetLocalizedString("CUSTFLD_ADDFIELDBTN_ALT"), null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
		btnCopyCF = new ToolbarButton("btnCopyCF", GetLocalizedString("CUSTFLD_COPYFIELDBTN"), GetLocalizedString("CUSTFLD_COPYFIELDBTN_ALT"), "Y", PJUtility.PWAImagePath("copy.gif"), GetLocalizedString("CUSTFLD_COPYFIELDBTN_ALT"), null, fDisplayState: true, fEnabledState: false, ToolbarButton.TriState.None);
		btnDeleteCF = new ToolbarButton("btnDeleteCF", GetLocalizedString("CUSTFLD_DELETEFIELDBTN"), GetLocalizedString("CUSTFLD_DELETEFIELDBTN_ALT"), "L", PJUtility.PWAImagePath("delete.gif"), GetLocalizedString("CUSTFLD_DELETEFIELDBTN_ALT"), null, fDisplayState: true, fEnabledState: false, ToolbarButton.TriState.None);
		btnNewCF.OnClientClick = "CustFld_NewCustomfield()";
		if (!KillSwitch.FocusResetKillSwitch_IsActivated)
		{
			btnCopyCF.OnClientClick = "CustFld_CopyCustomfield(event)";
		}
		else
		{
			btnCopyCF.OnClientClick = "CustFld_CopyCustomfield()";
		}
		btnDeleteCF.OnClientClick = "CustFld_DeleteCustomfield()";
		CustFldToolbar.PjContext = base.PjContext;
		CustFldToolbar.Add(btnNewCF);
		CustFldToolbar.Add(btnCopyCF);
		CustFldToolbar.Add(btnDeleteCF);
	}

	protected void InitLookupTableToolbar()
	{
		btnNewLT = new ToolbarButton("btnNewLT", GetLocalizedString("CUSTFLD_ADDLOOKUPTABLEBTN"), GetLocalizedString("CUSTFLD_ADDLOOKUPTABLEBTN_ALT"), "W", PJUtility.PWAImagePath("newitem.gif"), GetLocalizedString("CUSTFLD_ADDLOOKUPTABLEBTN_ALT"), null, fDisplayState: true, fEnabledState: true, ToolbarButton.TriState.None);
		btnCopyLT = new ToolbarButton("btnCopyLT", GetLocalizedString("CUSTFLD_COPYLOOKUPTABLEBTN"), GetLocalizedString("CUSTFLD_COPYLOOKUPTABLEBTN_ALT"), "K", PJUtility.PWAImagePath("copy.gif"), GetLocalizedString("CUSTFLD_COPYLOOKUPTABLEBTN_ALT"), null, fDisplayState: true, fEnabledState: false, ToolbarButton.TriState.None);
		btnDeleteLT = new ToolbarButton("btnDeleteLT", GetLocalizedString("CUSTFLD_DELETELOOKUPTABLEBTN"), GetLocalizedString("CUSTFLD_DELETELOOKUPTABLEBTN_ALT"), "U", PJUtility.PWAImagePath("delete.gif"), GetLocalizedString("CUSTFLD_DELETELOOKUPTABLEBTN_ALT"), null, fDisplayState: true, fEnabledState: false, ToolbarButton.TriState.None);
		btnNewLT.OnClientClick = "CustFld_NewLookupTbl()";
		btnCopyLT.OnClientClick = "CustFld_CopyLookupTbl()";
		btnDeleteLT.OnClientClick = "CustFld_DeleteLookupTbl()";
		LookupTblToolbar.PjContext = base.PjContext;
		LookupTblToolbar.Add(btnNewLT);
		LookupTblToolbar.Add(btnCopyLT);
		LookupTblToolbar.Add(btnDeleteLT);
	}

	protected XmlGridStructure GetCFGridStructure(CustomFieldDataSet cfds, LookupTableDataSet ltds)
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		auditingCustomFields = false;
		XmlGridLinkColumn xmlGridLinkColumn;
		xmlGridStructure.Columns.Add(xmlGridLinkColumn = new XmlGridLinkColumn("NameCol", GetLocalizedString("CUSTFLD_FIELDCOL"), "MD_PROP_NAME", editable: false, base.PjContext));
		xmlGridLinkColumn.Url = "javascript:CustFld_EditCustomfield()";
		xmlGridStructure.Columns.Add(new XmlGridTextColumn("DepartmentCol", PJUtility.GetLocalizedString("CUSTFLD_DEPARTMENTCOL"), "DEPARTMENT_NAME", editable: false, base.PjContext));
		xmlGridStructure.Columns.Add(new XmlGridTextColumn("EntityCol", GetLocalizedString("CUSTFLD_ENTITY"), "ENTITY_TYPE", editable: false, base.PjContext));
		xmlGridStructure.Columns.Add(new XmlGridTextColumn("TypeCol", GetLocalizedString("CUSTFLD_TYPE"), "CF_TYPE", editable: false, base.PjContext));
		xmlGridStructure.Columns.Add(new XmlGridTextColumn("BehaviorCol", PJUtility.GetLocalizedString("CUSTFLD_BEHAVIORCOL"), "Behavior", editable: false, base.PjContext));
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("FormulaCol", GetLocalizedString("CUSTFLD_FORMULA"), "HAS_FORMULA", editable: false, base.PjContext);
		xmlGridTextColumn.WrapText = true;
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridTextColumn.AddTranslation(false, PJUtility.GetLocalizedString("SHARED_NO"));
		xmlGridTextColumn.AddTranslation(true, PJUtility.GetLocalizedString("SHARED_YES"));
		XmlGridTextColumn xmlGridTextColumn2 = new XmlGridTextColumn("GraphicalIndicatorsCol", GetLocalizedString("CUSTFLD_GRAPHICALINDICATORS"), "HAS_GRAPHICAL_INDICATORS", editable: false, base.PjContext);
		xmlGridTextColumn2.WrapText = true;
		xmlGridStructure.Columns.Add(xmlGridTextColumn2);
		xmlGridTextColumn2.AddTranslation(false, PJUtility.GetLocalizedString("SHARED_NO"));
		xmlGridTextColumn2.AddTranslation(true, PJUtility.GetLocalizedString("SHARED_YES"));
		xmlGridStructure.Columns.Add(new XmlGridTextColumn("LookupTblCol", GetLocalizedString("CUSTFLD_LOOKUPTBL"), "LT_NAME", editable: false, base.PjContext));
		XmlGridDateColumn xmlGridDateColumn = new XmlGridDateColumn("ModDateCol", GetLocalizedString("CUSTFLD_MOD_DATE_TXT"), "MOD_DATE", editable: false, DateFormatType.ShortDate, base.PjContext);
		xmlGridDateColumn.WrapText = true;
		xmlGridStructure.Columns.Add(xmlGridDateColumn);
		AddGridSortOrder(xmlGridStructure, "MD_PROP_NAME", CustomFldGrid_SortColumn, CustomFldGrid_SortOrder);
		xmlGridStructure.FixedLayout = false;
		xmlGridStructure.KeyColumn = "MD_PROP_UID";
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
		xmlGridStructure.AllowMultiSelect = false;
		xmlGridStructure.AllowRowInsert = false;
		xmlGridStructure.AllowRowDelete = false;
		return xmlGridStructure;
	}

	protected XmlGridStructure GetLTGridStructure(CustomFieldDataSet cfds, LookupTableDataSet ltds)
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		auditingLookupTables = false;
		XmlGridLinkColumn xmlGridLinkColumn;
		xmlGridStructure.Columns.Add(xmlGridLinkColumn = new XmlGridLinkColumn("LookupCol", GetLocalizedString("CUSTFLD_LOOKUPTBL_NAMECOL"), "LT_NAME", editable: false, base.PjContext));
		xmlGridLinkColumn.Url = "javascript:CustFld_EditLookupTbl()";
		xmlGridStructure.Columns.Add(new XmlGridTextColumn("EntityCol", GetLocalizedString("CUSTFLD_TYPE"), "LT_TYPE", editable: false, base.PjContext));
		XmlGridDateColumn xmlGridDateColumn = new XmlGridDateColumn("ModDateCol", GetLocalizedString("CUSTFLD_MOD_DATE_TXT"), "MOD_DATE", editable: false, DateFormatType.ShortDate, base.PjContext);
		xmlGridDateColumn.WrapText = true;
		xmlGridStructure.Columns.Add(xmlGridDateColumn);
		AddGridSortOrder(xmlGridStructure, "LT_NAME", LookupTblGrid_SortColumn, LookupTblGrid_SortOrder);
		xmlGridStructure.FixedLayout = false;
		xmlGridStructure.KeyColumn = "LT_UID";
		xmlGridStructure.ClientValidation = false;
		xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
		xmlGridStructure.AllowMultiSelect = false;
		xmlGridStructure.AllowRowInsert = false;
		xmlGridStructure.AllowRowDelete = false;
		return xmlGridStructure;
	}

	private void AddUIColumnsToCustomFieldDataSet(CustomFieldDataSet cfds, LookupTableDataSet ltds, DepartmentsDataSet deptds)
	{
		cfds.CustomFields.Columns.Add("ENTITY_TYPE", typeof(string));
		cfds.CustomFields.Columns.Add("CF_TYPE", typeof(string));
		cfds.CustomFields.Columns.Add("HAS_FORMULA", typeof(bool));
		cfds.CustomFields.Columns.Add("HAS_GRAPHICAL_INDICATORS", typeof(bool));
		cfds.CustomFields.Columns.Add("LT_NAME", typeof(string));
		cfds.CustomFields.Columns.Add("DEPARTMENT_NAME", typeof(string));
		cfds.CustomFields.Columns.Add("Behavior", typeof(string));
		cfds.CustomFields.Columns.Add("ContextMenuCol");
		DataColumn column = cfds.CustomFields.Columns["ENTITY_TYPE"];
		DataColumn column2 = cfds.CustomFields.Columns["CF_TYPE"];
		DataColumn column3 = cfds.CustomFields.Columns["HAS_FORMULA"];
		DataColumn column4 = cfds.CustomFields.Columns["HAS_GRAPHICAL_INDICATORS"];
		DataColumn column5 = cfds.CustomFields.Columns["LT_NAME"];
		DataColumn column6 = cfds.CustomFields.Columns["DEPARTMENT_NAME"];
		DataColumn column7 = cfds.CustomFields.Columns["Behavior"];
		foreach (CustomFieldDataSet.CustomFieldsRow row in cfds.CustomFields.Rows)
		{
			if (row.MD_ENT_TYPE_UID.ToString().Equals(EntityCollection.Entities.TaskEntity.UniqueId, StringComparison.CurrentCultureIgnoreCase))
			{
				row[column] = GetLocalizedString("CUSTFLD_TASKTYPE");
			}
			else if (row.MD_ENT_TYPE_UID.ToString().Equals(EntityCollection.Entities.ResourceEntity.UniqueId, StringComparison.CurrentCultureIgnoreCase))
			{
				row[column] = GetLocalizedString("CUSTFLD_RESOURCETYPE");
			}
			else if (row.MD_ENT_TYPE_UID.ToString().Equals(EntityCollection.Entities.ProjectEntity.UniqueId, StringComparison.CurrentCultureIgnoreCase))
			{
				row[column] = GetLocalizedString("CUSTFLD_PROJECTTYPE");
			}
			else if (row.MD_ENT_TYPE_UID.ToString().Equals(Optimizer.PROJECT_IMPACT_ENTITY_UID.ToString(), StringComparison.CurrentCultureIgnoreCase))
			{
				row[column] = GetLocalizedString("CUSTFLD_PROJECT_IMPACTTYPE");
			}
			else if (row.MD_ENT_TYPE_UID.ToString().Equals(Optimizer.RELATIVE_IMPORTANCE_ENTITY_UID.ToString(), StringComparison.CurrentCultureIgnoreCase))
			{
				row[column] = GetLocalizedString("CUSTFLD_RELATIVE_IMPORTANCETYPE");
			}
			else
			{
				row[column] = GetLocalizedString("CUSTFLD_ASSIGNMENTTYPE");
			}
			switch ((CustomField.Type)row.MD_PROP_TYPE_ENUM)
			{
			case CustomField.Type.COST:
				row[column2] = GetLocalizedString("CUSTFLD_COSTTYPE");
				break;
			case CustomField.Type.DATE:
				row[column2] = GetLocalizedString("CUSTFLD_DATETYPE");
				break;
			case CustomField.Type.DURATION:
				row[column2] = GetLocalizedString("CUSTFLD_DURATIONTYPE");
				break;
			case CustomField.Type.FLAG:
				row[column2] = GetLocalizedString("CUSTFLD_FLAGTYPE");
				break;
			case CustomField.Type.NUMBER:
				row[column2] = GetLocalizedString("CUSTFLD_NUMBERTYPE");
				break;
			case CustomField.Type.TEXT:
				row[column2] = GetLocalizedString("CUSTFLD_TEXTTYPE");
				break;
			}
			if (!row.IsMD_PROP_FORMULANull())
			{
				row[column3] = true;
			}
			else
			{
				row[column3] = false;
			}
			if (!row.IsMD_PROP_GRAPHICAL_INDICATORNull() || !row.IsMD_PROP_SUMM_GRAPHICAL_INDICATORNull() || !row.IsMD_PROP_PROJ_SUMM_GRAPHICAL_INDICATORNull())
			{
				row[column4] = true;
			}
			else
			{
				row[column4] = false;
			}
			LookupTableDataSet.LookupTablesRow lookupTablesRow = null;
			if (!row.IsMD_LOOKUP_TABLE_UIDNull() && (lookupTablesRow = ltds.LookupTables.FindByLT_UID(row.MD_LOOKUP_TABLE_UID)) != null)
			{
				row[column5] = lookupTablesRow.LT_NAME;
			}
			else
			{
				row[column5] = "";
			}
			DepartmentsDataSet.DepartmentsRow departmentsRow = null;
			if (!row.IsMD_PROP_DEPARTMENT_UIDNull() && (departmentsRow = deptds.Departments.FindByDEPARTMENT_UID(row.MD_PROP_DEPARTMENT_UID)) != null)
			{
				row[column6] = departmentsRow.DEPARTMENT_NAME;
			}
			else
			{
				row[column6] = string.Empty;
			}
			if (!row.IsMD_PROP_IS_WORKFLOW_CONTROLLEDNull() && row.MD_PROP_IS_WORKFLOW_CONTROLLED)
			{
				if (!row.IsMD_PROP_IS_EDITABLE_IN_VISIBILITYNull() && row.MD_PROP_IS_EDITABLE_IN_VISIBILITY)
				{
					row[column7] = GetLocalizedString("CUSTFLD_BEHAVIOR_WORKFLOW_CONTROLLED_VISIBILTY_MODE");
				}
				else
				{
					row[column7] = GetLocalizedString("CUSTFLD_BEHAVIOR_WORKFLOW_CONTROLLED");
				}
			}
			else if (!row.IsMD_PROP_IS_EDITABLE_IN_VISIBILITYNull() && row.MD_PROP_IS_EDITABLE_IN_VISIBILITY)
			{
				if (!row.IsMD_PROP_IS_REQUIREDNull() && row.MD_PROP_IS_REQUIRED)
				{
					row[column7] = GetLocalizedString("CUSTFLD_BEHAVIOR_VISIBILITY_MODE_REQUIRED");
				}
				else
				{
					row[column7] = GetLocalizedString("CUSTFLD_BEHAVIOR_VISIBILITY_MODE");
				}
			}
			else if (!row.IsMD_PROP_IS_REQUIREDNull() && row.MD_PROP_IS_REQUIRED)
			{
				row[column7] = GetLocalizedString("CUSTFLD_REQUIRED");
			}
			else
			{
				row[column7] = GetLocalizedString("CUSTFLD_BEHAVIOR_NOT_REQUIRED");
			}
		}
	}

	private void AddUIColumnsToLookupTableDataSet(LookupTableDataSet ltds)
	{
		ltds.LookupTables.Columns.Add("LT_TYPE", typeof(string));
		ltds.LookupTables.Columns.Add("ContextMenuCol");
		DataColumn column = ltds.LookupTables.Columns["LT_TYPE"];
		foreach (LookupTableDataSet.LookupTablesRow row in ltds.LookupTables.Rows)
		{
			switch (CustomFieldUtil.GetCFType(row))
			{
			case CustomField.Type.COST:
				row[column] = GetLocalizedString("CUSTFLD_COSTTYPE");
				break;
			case CustomField.Type.DATE:
				row[column] = GetLocalizedString("CUSTFLD_DATETYPE");
				break;
			case CustomField.Type.DURATION:
				row[column] = GetLocalizedString("CUSTFLD_DURATIONTYPE");
				break;
			case CustomField.Type.NUMBER:
				row[column] = GetLocalizedString("CUSTFLD_NUMBERTYPE");
				break;
			case CustomField.Type.TEXT:
				row[column] = GetLocalizedString("CUSTFLD_TEXTTYPE");
				break;
			}
		}
	}

	private static void RemoveOptimizerCustomFieldsAndLookupTablesFromDataSet(CustomFieldDataSet cfds, LookupTableDataSet ltds)
	{
		for (int num = cfds.CustomFields.Rows.Count - 1; num >= 0; num--)
		{
			if (cfds.CustomFields[num].MD_PROP_UID.Equals(CustomField.PROJECT_IMPACT_MD_PROP_UID) || cfds.CustomFields[num].MD_PROP_UID.Equals(CustomField.RELATIVE_IMPORTANCE_MD_PROP_UID))
			{
				cfds.CustomFields.RemoveCustomFieldsRow(cfds.CustomFields[num]);
			}
		}
		for (int num2 = ltds.LookupTableMasks.Rows.Count - 1; num2 >= 0; num2--)
		{
			if (ltds.LookupTableMasks[num2].LT_UID.Equals(LookupTables.PROJECT_IMPACT_LT_UID) || ltds.LookupTableMasks[num2].LT_UID.Equals(LookupTables.RELATIVE_IMPORTANCE_LT_UID))
			{
				ltds.LookupTableMasks.RemoveLookupTableMasksRow(ltds.LookupTableMasks[num2]);
			}
		}
		for (int num3 = ltds.LookupTableTrees.Rows.Count - 1; num3 >= 0; num3--)
		{
			if (ltds.LookupTableTrees[num3].LT_UID.Equals(LookupTables.PROJECT_IMPACT_LT_UID) || ltds.LookupTableTrees[num3].LT_UID.Equals(LookupTables.RELATIVE_IMPORTANCE_LT_UID))
			{
				ltds.LookupTableTrees.RemoveLookupTableTreesRow(ltds.LookupTableTrees[num3]);
			}
		}
		LookupTableDataSet.LookupTablesRow lookupTablesRow = ltds.LookupTables.FindByLT_UID(LookupTables.PROJECT_IMPACT_LT_UID);
		if (lookupTablesRow != null)
		{
			ltds.LookupTables.RemoveLookupTablesRow(lookupTablesRow);
		}
		lookupTablesRow = ltds.LookupTables.FindByLT_UID(LookupTables.RELATIVE_IMPORTANCE_LT_UID);
		if (lookupTablesRow != null)
		{
			ltds.LookupTables.RemoveLookupTablesRow(lookupTablesRow);
		}
	}

	protected override string ProcessCallback(string arg)
	{
		PJServerCallBack pJServerCallBack = new CFLookupTableCallBack();
		return pJServerCallBack.ProcessCallBack(arg);
	}
}
