using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Security.Permissions;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class LineClassPage : PJWebPage
{
	protected TimesheetLineClassDataSet _ds;

	protected XmlGrid idGrid;

	protected Label idError;

	protected Toolbar idToolbar;

	protected ToolbarButton idbtnInsert;

	protected ToolbarButton idBtnDelete;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.LineClass;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		idToolbar.PjContext = base.PjContext;
		idbtnInsert.Toolbar = idToolbar;
		idBtnDelete.Toolbar = idToolbar;
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_LINECLASS");
		LoadData();
		idGrid.GridStructure = GetGridStruct();
		idGrid.HeaderStyle.Height = new Unit(22);
		idGrid.AllowSorting = true;
		idGrid.AllowPaging = false;
		idGrid.DataSource = _ds;
		idGrid.ValidateChangeList();
		idbtnInsert.AccessKey = "N";
		idBtnDelete.AccessKey = "I";
		idbtnInsert.Image = PJUtility.PWAImagePath("InsertA.gif");
		idBtnDelete.Image = PJUtility.PWAImagePath("Delete.gif");
		LogUserEngagement("LineClass");
		AddClientIDReference(idError);
	}

	protected void LoadData()
	{
		base.PjContext.TryPSITag(914521u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			_ds = psi.AdminWebService.ReadLineClasses(TimesheetEnum.LineClassType.Regular, TimesheetEnum.LineClassState.All);
			_ds.LineClasses.Columns["TS_LINE_CLASS_TYPE"].DefaultValue = TimesheetEnum.LineClassType.Regular;
			_ds.LineClasses.Columns["TS_LINE_CLASS_NEED_APPROVAL"].DefaultValue = false;
			DataColumn dataColumn = _ds.LineClasses.Columns["TS_LINE_CLASS_DESC"];
			DataColumn dataColumn2 = _ds.LineClasses.Columns["TS_LINE_CLASS_NAME"];
			object obj = (_ds.LineClasses.Columns["TS_LINE_CLASS_ORGANIZATION"].DefaultValue = "");
			object defaultValue = (dataColumn2.DefaultValue = obj);
			dataColumn.DefaultValue = defaultValue;
			_ds.LineClasses.Columns["TS_LINE_CLASS_ALWAYS_DISPLAY"].DefaultValue = false;
			PostProcessData();
		}, delegate
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			throw new SPException(PJUtility.GetLocalizedString("SHARED_ERRMSG_GENERALPSIERROR"));
		}, () => false);
	}

	protected void PostProcessData()
	{
		_ds.LineClasses.Columns.Add(new DataColumn("TReadOnly", Type.GetType("System.Int32")));
		for (int i = 0; i < _ds.LineClasses.Count; i++)
		{
			_ds.LineClasses[i]["TReadOnly"] = 1;
		}
		_ds.LineClasses.Columns["TS_LINE_CLASS_IS_DISABLED"].DefaultValue = false;
		_ds.LineClasses.Columns["TS_LINE_CLASS_IS_EDITABLE"].DefaultValue = true;
		_ds.AcceptChanges();
	}

	protected void OnClickSave(object sender, CommandEventArgs e)
	{
		if (!idGrid.HasErrors)
		{
			base.PjContext.TryPSITag(914522u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
			{
				TimesheetLineClassDataSet timesheetLineClassDataSet = (TimesheetLineClassDataSet)_ds.GetChanges();
				if (timesheetLineClassDataSet != null && timesheetLineClassDataSet.LineClasses != null)
				{
					psi.AdminWebService.UpdateLineClasses((TimesheetLineClassDataSet)_ds.GetChanges());
				}
				base.CallbackScript.Add(new RedirectPWAPageAction("Admin/Admin.aspx")
				{
					ExitScript = "g_SkipBeforeUnload = true;"
				});
			}, delegate(PSI psi, PSClientError errors)
			{
				if (errors.HasDataSetErrors)
				{
					List<PSErrorInfo[]> errInfoList = new List<PSErrorInfo[]>();
					DataSet errorDataSet = errors.GetErrorDataSet("TimesheetLineClassDataSet", out errInfoList);
					{
						foreach (DataRow row in errorDataSet.Tables[0].Rows)
						{
							PSErrorInfo[] array = errInfoList[(int)row["ErrorIndex"]];
							for (int i = 0; i < array.Length; i++)
							{
								AddPageError(LookupPageErrorForDataSetError(array[i], row, _ds.LineClasses));
							}
						}
						return;
					}
				}
				AddPageError(GetLocalizedString("ADMIN_LINECLASS_ERROR_SAVE"));
			}, () => false);
		}
		else
		{
			AddPageError(GetLocalizedString("ADMIN_LINECLASS_ERROR_SAVE"));
		}
	}

	private string LookupPageErrorForDataSetError(PSErrorInfo error, DataRow row, TimesheetLineClassDataSet.LineClassesDataTable lineClassesDataTable)
	{
		Guid tS_LINE_CLASS_UID = (Guid)row[0];
		TimesheetLineClassDataSet.LineClassesRow lineClassesRow = lineClassesDataTable.FindByTS_LINE_CLASS_UID(tS_LINE_CLASS_UID);
		switch (error.ErrId)
		{
		case PSErrorID.GeneralDuplicatedNames:
			if (lineClassesRow != null && lineClassesRow.RowState != DataRowState.Deleted)
			{
				return PJUtility.FormatString(GetLocalizedString("ADMIN_LINECLASS_ERROR_DUP"), lineClassesRow.TS_LINE_CLASS_NAME);
			}
			break;
		case PSErrorID.GeneralReadOnlyRow:
			return GetLocalizedString("ADMIN_LINECLASS_ERROR_STD");
		case PSErrorID.GeneralNotNullColumn:
			if (lineClassesRow != null && lineClassesRow.RowState != DataRowState.Deleted)
			{
				if (lineClassesRow.IsTS_LINE_CLASS_NAMENull())
				{
					return GetLocalizedString("ADMIN_LINECLASS_ERROR_EMPTY_NAME");
				}
				if (lineClassesRow.IsTS_LINE_CLASS_DESCNull())
				{
					return PJUtility.FormatString(GetLocalizedString("ADMIN_LINECLASS_ERROR_EMPTY_DESCRIPTION"), lineClassesRow.TS_LINE_CLASS_NAME);
				}
			}
			break;
		}
		return GetLocalizedString("ADMIN_LINECLASS_ERROR_SAVE");
	}

	protected bool ValidateGridData()
	{
		if (idGrid.HasErrors)
		{
			return false;
		}
		TimesheetLineClassDataSet.LineClassesDataTable lineClasses = _ds.LineClasses;
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		for (int i = 0; i < lineClasses.Rows.Count; i++)
		{
			string text = lineClasses.Rows[i]["TS_LINE_CLASS_NAME"].ToString().Trim();
			if (dictionary.ContainsKey(text))
			{
				AddPageError(GetLocalizedString("ADMIN_LINECLASS_ERROR_DUPLICATE_NAME") + text);
				return false;
			}
			dictionary.Add(text, 1);
		}
		return true;
	}

	private XmlGridStructure GetGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		xmlGridStructure.Width = "500px";
		XmlGridDropdownKey xmlGridDropdownKey = new XmlGridDropdownKey("State");
		xmlGridDropdownKey.Add(false.ToString(), GetLocalizedString("ADMIN_LINECLASS_GRID_STATUS_ACTIVE"));
		xmlGridDropdownKey.Add(true.ToString(), GetLocalizedString("ADMIN_LINECLASS_GRID_STATUS_DEACTIVE"));
		xmlGridStructure.AddDropdown(xmlGridDropdownKey);
		xmlGridStructure.KeyColumn = "TS_LINE_CLASS_UID";
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("TS_LINE_CLASS_NAME", GetLocalizedString("ADMIN_LINECLASS_GRID_NAME"), "TS_LINE_CLASS_NAME", editable: true, base.PjContext);
		XmlGridTextColumn xmlGridTextColumn2 = new XmlGridTextColumn("TS_LINE_CLASS_DESC", GetLocalizedString("ADMIN_LINECLASS_GRID_DESC"), "TS_LINE_CLASS_DESC", editable: true, base.PjContext);
		XmlGridDropdownColumn xmlGridDropdownColumn = new XmlGridDropdownColumn("TS_LINE_CLASS_IS_DISABLED", GetLocalizedString("ADMIN_LINECLASS_GRID_STATUS"), "TS_LINE_CLASS_IS_DISABLED", editable: true, xmlGridDropdownKey, base.PjContext);
		xmlGridTextColumn.DefaultValue = GetLocalizedString("ADMIN_LINECLASS_GRID_DEFAULT_NAME");
		xmlGridTextColumn2.DefaultValue = GetLocalizedString("ADMIN_LINECLASS_GRID_DEFAULT_DESC");
		xmlGridDropdownColumn.SuperEditable = true;
		xmlGridTextColumn.SuperEditable = true;
		xmlGridTextColumn2.SuperEditable = true;
		xmlGridTextColumn.OnBeforeInitCell += ColClassNameInitCell;
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridStructure.Columns.Add(xmlGridTextColumn2);
		xmlGridStructure.Columns.Add(xmlGridDropdownColumn);
		xmlGridStructure.ClientValidation = true;
		xmlGridStructure.SelectionType = XmlGridSelection.RowCell;
		xmlGridStructure.AllowRowInsert = true;
		xmlGridStructure.AllowRowDelete = true;
		xmlGridStructure.AllowMultiSelect = true;
		xmlGridStructure.AddSortColumn("TS_LINE_CLASS_NAME", ListSortDirection.Ascending);
		xmlGridTextColumn.ValidationRules.AllowNull = false;
		xmlGridStructure.ReadOnlyColumn = "TReadOnly";
		xmlGridStructure.ReadOnlyValue = 1;
		return xmlGridStructure;
	}

	private static void ColClassNameInitCell(XmlGridColumn sender, XmlGridColumnEventArgs args)
	{
		args.Cell.Attributes.Add("TReadOnly", args.Row.ReadOnly ? "1" : "0");
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (idGrid != null && idGrid.DataSource != null)
		{
			idGrid.DataBind();
		}
	}
}
