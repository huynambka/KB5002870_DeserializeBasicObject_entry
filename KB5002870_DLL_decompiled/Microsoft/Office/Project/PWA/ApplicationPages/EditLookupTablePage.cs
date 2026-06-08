using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.UI;
using System.Web.UI.HtmlControls;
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
public class EditLookupTablePage : PJWebPage
{
	private class MaskComparer : IComparer
	{
		public int Compare(object obj1, object obj2)
		{
			LookupTableDataSet.LookupTableMasksRow lookupTableMasksRow = (LookupTableDataSet.LookupTableMasksRow)obj1;
			LookupTableDataSet.LookupTableMasksRow lookupTableMasksRow2 = (LookupTableDataSet.LookupTableMasksRow)obj2;
			return lookupTableMasksRow.LT_MASK_STRUCT_LEVEL - lookupTableMasksRow2.LT_MASK_STRUCT_LEVEL;
		}
	}

	private class LookupTableComparer : IComparer
	{
		public int Compare(object obj1, object obj2)
		{
			LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow = (LookupTableDataSet.LookupTableTreesRow)obj1;
			LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow2 = (LookupTableDataSet.LookupTableTreesRow)obj2;
			if (!(lookupTableTreesRow.LT_VALUE_SORT_INDEX < lookupTableTreesRow2.LT_VALUE_SORT_INDEX))
			{
				if (!(lookupTableTreesRow.LT_VALUE_SORT_INDEX > lookupTableTreesRow2.LT_VALUE_SORT_INDEX))
				{
					return 0;
				}
				return 1;
			}
			return -1;
		}
	}

	private class EditLookupTableExportExcel : ExportExcel
	{
		private bool _isPhoneticsColumnVisible;

		public EditLookupTableExportExcel(string sheetname, bool IsPhoneticsColumnVisible)
			: base(sheetname)
		{
			_isPhoneticsColumnVisible = IsPhoneticsColumnVisible;
		}

		public override bool RenderCell(XmlGridRow row, XmlGridColumn col)
		{
			if (col.ID == "PhoneticsCol")
			{
				return _isPhoneticsColumnVisible;
			}
			return true;
		}
	}

	protected PageProperty idPageProperty;

	protected LookupTableInfo g_ltinfo;

	protected int versionId;

	protected XmlGrid CodeMaskGrid;

	protected XmlGrid LookupTblGrid;

	protected bool g_Adding;

	protected char ServerListSeparator;

	protected InputFormSection idFormSectionSystemID;

	protected HtmlInputHidden _Operation;

	protected CustomFieldImageButton btnOutdent;

	protected CustomFieldImageButton btnIndent;

	protected CustomFieldImageButton btnCut;

	protected CustomFieldImageButton btnCopy;

	protected CustomFieldImageButton btnPaste;

	protected CustomFieldImageButton btnInsertRow;

	protected CustomFieldImageButton btnDeleteRow;

	protected CustomFieldImageButton btnExpand;

	protected CustomFieldImageButton btnCollapse;

	protected CustomFieldImageButton btnExpandAll;

	protected CustomFieldImageButton ExcelBtn;

	protected CustomFieldImageButton PrintGridBtn;

	protected CustomFieldImageButton btnUp;

	protected CustomFieldImageButton btnDown;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.EditLookupTable;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_EDITLOOKUPTABLE");
		btnCut.ImageUrl = PJUtility.PWAImagePath("Cut.png");
		btnCopy.ImageUrl = PJUtility.PWAImagePath("Copy.png");
		btnPaste.ImageUrl = PJUtility.PWAImagePath("Paste.png");
		btnInsertRow.ImageUrl = PJUtility.PWAImagePath("insrow.png");
		btnDeleteRow.ImageUrl = PJUtility.PWAImagePath("delrow.png");
		btnExpand.ImageUrl = PJUtility.PWAImagePath("tpexp.png");
		btnCollapse.ImageUrl = PJUtility.PWAImagePath("tpcol.png");
		btnExpandAll.ImageUrl = PJUtility.PWAImagePath("expandall.png");
		ExcelBtn.ImageUrl = PJUtility.PWAImagePath("PWAExcel.gif");
		PrintGridBtn.ImageUrl = PJUtility.PWAImagePath("PWAPrint.gif");
		btnUp.ImageUrl = PJUtility.WSSImagePath("arrupa.gif");
		btnDown.ImageUrl = PJUtility.WSSImagePath("arrdowna.gif");
		string text = PJUtility.PWAImagePath("pprevon.png");
		string text2 = PJUtility.PWAImagePath("pnexton.png");
		btnOutdent.ImageUrl = (PJContext.Current.IsLanguageCultureRightToLeft ? text2 : text);
		btnIndent.ImageUrl = (PJContext.Current.IsLanguageCultureRightToLeft ? text : text2);
		Guid guid = ((base.PjContext.Request["_guid"] == null) ? Guid.Empty : new Guid(base.PjContext.Request["_guid"]));
		versionId = -1;
		string text3 = base.PjContext.Request["_version"];
		if (text3 != null && text3 != "")
		{
			int.TryParse(text3, out versionId);
		}
		g_ltinfo = new LookupTableInfo(guid);
		if (g_ltinfo.Guid != guid)
		{
			g_ltinfo.PSErrorCode = 10000;
		}
		if (!string.IsNullOrEmpty(base.PjContext.Request.Form["_dropType"]))
		{
			g_ltinfo.Type = (CustomField.Type)byte.Parse('0' + base.PjContext.Request.Form["_dropType"], Thread.CurrentThread.CurrentCulture);
		}
		if (!string.IsNullOrEmpty(base.PjContext.Request.Form["_txtName"]))
		{
			g_ltinfo.Name = base.PjContext.Request.Form["_txtName"].ToString().Trim();
		}
		if (g_ltinfo.Guid.Equals(Guid.Empty))
		{
			g_Adding = true;
			idPageProperty.Title = PJUtility.FormatString(GetLocalizedString("ADMIN_EDITLOOKUPTABLE_NEW_LT_PAGE_TITLE_TXT"));
		}
		else
		{
			g_Adding = false;
			idPageProperty.Title = PJUtility.FormatString(GetLocalizedString("ADMIN_EDITLOOKUPTABLE_EDIT_LT_PAGE_TITLE_TXT"), g_ltinfo.LookupTableRow.LT_NAME);
		}
		ServerListSeparator = base.PjContext.PSI.AdminWebService.ReadServerListSeparator();
		FillCodeMaskGrid(g_ltinfo.LookupTableRow);
		FillLookupTableGrid(g_ltinfo.LookupTableRow);
		AddClientIdReferences();
		if (((Control)(object)this).Page.IsPostBack)
		{
			HandleExportExcelAndPrintGrid();
		}
		LogUserEngagement("EditLookupTable");
	}

	private void HandleExportExcelAndPrintGrid()
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			if (_Operation.Value == Operation.PrintGrid)
			{
				LookupTblGrid.GridRendering = new PrintGrid(((Page)(object)this).Title, base.PjContext);
			}
			else if (_Operation.Value == Operation.ExportExcel)
			{
				LookupTblGrid.GridRendering = new EditLookupTableExportExcel(((Page)(object)this).Title, IsPhoneticsColVisible());
			}
		}
	}

	private void FillCodeMaskGrid(LookupTableDataSet.LookupTablesRow lt)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("RowUid", typeof(int)));
		dataTable.Columns.Add(new DataColumn("Level", typeof(int)));
		dataTable.Columns.Add(new DataColumn("Seq", typeof(int)));
		dataTable.Columns.Add(new DataColumn("Length", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Separator", typeof(string)));
		dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns["RowUid"] };
		LookupTableDataSet.LookupTableMasksRow[] lookupTableMasksRows = lt.GetLookupTableMasksRows();
		Array.Sort(lookupTableMasksRows, new MaskComparer());
		int i;
		for (i = 0; i < lookupTableMasksRows.Length; i++)
		{
			int num = ((lookupTableMasksRows[i].LT_MASK_STRUCT_TYPE_ENUM > 3) ? (-1) : lookupTableMasksRows[i].LT_MASK_STRUCT_TYPE_ENUM);
			dataTable.Rows.Add(i, lookupTableMasksRows[i].LT_MASK_STRUCT_LEVEL, num, lookupTableMasksRows[i].LT_MASK_STRUCT_LENGTH.ToString(CultureInfo.InvariantCulture), lookupTableMasksRows[i].LT_MASK_VALUE_SEPARATOR);
		}
		if (g_Adding && lookupTableMasksRows.Length == 0 && g_ltinfo.Type == CustomField.Type.TEXT)
		{
			int num2 = 3;
			dataTable.Rows.Add(i, 1, num2, "0", ".");
			i++;
		}
		while (dataTable.Rows.Count < 128)
		{
			dataTable.Rows.Add(i++, -1, -1, "", "");
		}
		CodeMaskGrid.HeaderStyle.Height = new Unit(22);
		CodeMaskGrid.PagerStyle.Mode = PagerMode.NumericPages;
		CodeMaskGrid.AllowSorting = false;
		CodeMaskGrid.AllowPaging = false;
		CodeMaskGrid.BackImageUrl = "";
		CodeMaskGrid.Height = 5;
		CodeMaskGrid.GridStructure = GetMaskGridStructure();
		CodeMaskGrid.DataSource = dataTable;
		CodeMaskGrid.DataBind();
	}

	private XmlGridStructure GetMaskGridStructure()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		XmlGridDropdownKey xmlGridDropdownKey = new XmlGridDropdownKey("Seqs");
		string[] array = GetLocalizedString("CUSTFLD_LOOKUPTBL_SEQUENCELIST").Split('\n');
		int num = -1;
		xmlGridDropdownKey.Add(string.Concat(num++), "");
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i].Trim()))
			{
				xmlGridDropdownKey.Add(string.Concat(num++), array[i].Trim());
			}
		}
		xmlGridStructure.AddDropdown(xmlGridDropdownKey);
		XmlGridDropdownColumn xmlGridDropdownColumn;
		xmlGridStructure.Columns.Add(xmlGridDropdownColumn = new XmlGridDropdownColumn("SeqCol", GetLocalizedString("CUSTFLD_LOOKUPTBL_SEQUENCE"), "Seq", editable: true, xmlGridDropdownKey, base.PjContext));
		xmlGridDropdownColumn.DefaultValue = "-1";
		xmlGridDropdownColumn.SortExpression = "DropdownText";
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("LengthCol", GetLocalizedString("CUSTFLD_LOOKUPTBL_LENGTH"), "Length", editable: true, base.PjContext);
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridTextColumn.OnBeforeInitCell += InitLengthColumn;
		XmlGridTextColumn xmlGridTextColumn2;
		xmlGridStructure.Columns.Add(xmlGridTextColumn2 = new XmlGridTextColumn("SepCol", GetLocalizedString("CUSTFLD_LOOKUPTBL_SEPARATOR"), "Separator", editable: true, base.PjContext));
		string text = ServerListSeparator.ToString();
		char[] anyOf = new char[11]
		{
			'[', '\\', '^', '$', '.', '|', '?', '*', '+', '(',
			')'
		};
		if (text.LastIndexOfAny(anyOf) != -1)
		{
			text = '\\' + text;
		}
		xmlGridTextColumn2.ValidationRules.ValidationRegEx = new Regex("^([^" + text + "\\w]|_){1,3}$");
		xmlGridTextColumn2.ValidationRules.ErrMsgRegEx = PJUtility.FormatString(GetLocalizedString("CUSTFLD_ERROR_SEPCOL"));
		xmlGridStructure.FixedLayout = false;
		xmlGridStructure.KeyColumn = "RowUid";
		xmlGridStructure.ClientValidation = true;
		xmlGridStructure.SelectionType = XmlGridSelection.RowCell;
		xmlGridStructure.AllowMultiSelect = true;
		xmlGridStructure.AllowRowInsert = true;
		xmlGridStructure.AllowRowDelete = true;
		return xmlGridStructure;
	}

	private static void InitLengthColumn(XmlGridColumn sender, XmlGridColumnEventArgs args)
	{
		if (args.DataValue == "0")
		{
			HtmlAnchor htmlAnchor = new HtmlAnchor();
			htmlAnchor.InnerText = PJUtility.GetLocalizedString("CUSTFLD_LOOKUPTBL_ANY");
			htmlAnchor.Attributes.Add("tabindex", "0");
			htmlAnchor.Attributes.Add("hidefocus", "true");
			htmlAnchor.Style.Add("width", "100%");
			if (!args.Row.ReadOnly)
			{
				htmlAnchor.Attributes.Add("contenteditable", "true");
			}
			args.Cell.Controls.Add(htmlAnchor);
			args.Cancel = true;
		}
	}

	private void FillLookupTableGrid(LookupTableDataSet.LookupTablesRow lt)
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("RowUid", typeof(int)));
		dataTable.Columns.Add(new DataColumn("Guid", typeof(Guid)));
		dataTable.Columns.Add(new DataColumn("SortOrder", typeof(decimal)));
		switch (g_ltinfo.Type)
		{
		case CustomField.Type.DURATION:
			dataTable.Columns.Add(new DataColumn("Value", typeof(string)));
			break;
		case CustomField.Type.NUMBER:
			dataTable.Columns.Add(new DataColumn("Value", typeof(double)));
			break;
		case CustomField.Type.COST:
			dataTable.Columns.Add(new DataColumn("Value", typeof(double)));
			break;
		case CustomField.Type.DATE:
			dataTable.Columns.Add(new DataColumn("Value", typeof(DateTime)));
			break;
		case CustomField.Type.TEXT:
			dataTable.Columns.Add(new DataColumn("OutlineLevel", typeof(int)));
			dataTable.Columns.Add(new DataColumn("Value", typeof(string)));
			break;
		}
		dataTable.Columns.Add(new DataColumn("Description", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Phonetics", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Indentation", typeof(int)));
		dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns["RowUid"] };
		LookupTableDataSet.LookupTableTreesRow[] lookupTableTreesRows = lt.GetLookupTableTreesRows();
		Array.Sort(lookupTableTreesRows, new LookupTableComparer());
		Hashtable hashtable = new Hashtable();
		int i;
		for (i = 0; i < lookupTableTreesRows.Length; i++)
		{
			int num = 0;
			Guid lT_STRUCT_UID = lookupTableTreesRows[i].LT_STRUCT_UID;
			if (!lookupTableTreesRows[i].IsLT_PARENT_STRUCT_UIDNull())
			{
				Guid lT_PARENT_STRUCT_UID = lookupTableTreesRows[i].LT_PARENT_STRUCT_UID;
				if (hashtable.ContainsKey(lT_PARENT_STRUCT_UID))
				{
					num = (int)hashtable[lT_PARENT_STRUCT_UID] + 1;
				}
			}
			hashtable.Add(lT_STRUCT_UID, num);
			TextConverter textConverter = new TextConverter(base.PjContext);
			switch (g_ltinfo.Type)
			{
			case CustomField.Type.DURATION:
				dataTable.Rows.Add(i, lookupTableTreesRows[i].LT_STRUCT_UID, lookupTableTreesRows[i].IsLT_VALUE_SORT_INDEXNull() ? ((decimal)i) : lookupTableTreesRows[i].LT_VALUE_SORT_INDEX, lookupTableTreesRows[i].IsLT_VALUE_DURNull() ? "" : (lookupTableTreesRows[i].IsLT_VALUE_DUR_FMTNull() ? textConverter.Duration.ToString(lookupTableTreesRows[i].LT_VALUE_DUR) : textConverter.Duration.ToString(lookupTableTreesRows[i].LT_VALUE_DUR, (DurationFormatType)lookupTableTreesRows[i].LT_VALUE_DUR_FMT)), lookupTableTreesRows[i].IsLT_VALUE_DESCNull() ? "" : textConverter.String.ToString(lookupTableTreesRows[i].LT_VALUE_DESC), lookupTableTreesRows[i].IsLT_VALUE_PHONETICNull() ? "" : textConverter.String.ToString(lookupTableTreesRows[i].LT_VALUE_PHONETIC), num);
				break;
			case CustomField.Type.COST:
			case CustomField.Type.NUMBER:
				dataTable.Rows.Add(i, lookupTableTreesRows[i].LT_STRUCT_UID, lookupTableTreesRows[i].IsLT_VALUE_SORT_INDEXNull() ? ((decimal)i) : lookupTableTreesRows[i].LT_VALUE_SORT_INDEX, lookupTableTreesRows[i].IsLT_VALUE_NUMNull() ? 0m : lookupTableTreesRows[i].LT_VALUE_NUM, lookupTableTreesRows[i].IsLT_VALUE_DESCNull() ? "" : textConverter.String.ToString(lookupTableTreesRows[i].LT_VALUE_DESC), lookupTableTreesRows[i].IsLT_VALUE_PHONETICNull() ? "" : textConverter.String.ToString(lookupTableTreesRows[i].LT_VALUE_PHONETIC), num);
				break;
			case CustomField.Type.DATE:
				dataTable.Rows.Add(i, lookupTableTreesRows[i].LT_STRUCT_UID, lookupTableTreesRows[i].IsLT_VALUE_SORT_INDEXNull() ? ((decimal)i) : lookupTableTreesRows[i].LT_VALUE_SORT_INDEX, lookupTableTreesRows[i].IsLT_VALUE_DATENull() ? PJUtility.GetTodaysLocalDate() : lookupTableTreesRows[i].LT_VALUE_DATE, lookupTableTreesRows[i].IsLT_VALUE_DESCNull() ? "" : textConverter.String.ToString(lookupTableTreesRows[i].LT_VALUE_DESC), lookupTableTreesRows[i].IsLT_VALUE_PHONETICNull() ? "" : textConverter.String.ToString(lookupTableTreesRows[i].LT_VALUE_PHONETIC), num);
				break;
			case CustomField.Type.TEXT:
				dataTable.Rows.Add(i, lookupTableTreesRows[i].LT_STRUCT_UID, lookupTableTreesRows[i].IsLT_VALUE_SORT_INDEXNull() ? ((decimal)i) : lookupTableTreesRows[i].LT_VALUE_SORT_INDEX, num + 1, lookupTableTreesRows[i].IsLT_VALUE_TEXTNull() ? "" : textConverter.String.ToString(lookupTableTreesRows[i].LT_VALUE_TEXT), lookupTableTreesRows[i].IsLT_VALUE_DESCNull() ? "" : textConverter.String.ToString(lookupTableTreesRows[i].LT_VALUE_DESC), lookupTableTreesRows[i].IsLT_VALUE_PHONETICNull() ? "" : textConverter.String.ToString(lookupTableTreesRows[i].LT_VALUE_PHONETIC), num);
				break;
			}
		}
		while (dataTable.Rows.Count < 10)
		{
			dataTable.Rows.Add(i++, Guid.Empty, -1, null, "", "");
		}
		LookupTblGrid.HeaderStyle.Height = new Unit(22);
		LookupTblGrid.PagerStyle.Mode = PagerMode.NumericPages;
		LookupTblGrid.AllowSorting = false;
		LookupTblGrid.AllowPaging = false;
		LookupTblGrid.BackImageUrl = "";
		LookupTblGrid.Height = 5;
		LookupTblGrid.GridStructure = GetLTGridStructure(lt);
		LookupTblGrid.DataSource = dataTable;
		LookupTblGrid.DataBind();
	}

	private bool IsPhoneticsColVisible()
	{
		if (g_ltinfo.Type == CustomField.Type.TEXT && (!g_Adding || PJContext.Current.PageLCID == 1041))
		{
			if (!g_Adding)
			{
				return g_ltinfo.LookupTableRow.LT_PRIMARY_LCID == 1041;
			}
			return true;
		}
		return false;
	}

	private XmlGridStructure GetLTGridStructure(LookupTableDataSet.LookupTablesRow lt)
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		if (g_ltinfo.Type == CustomField.Type.TEXT)
		{
			xmlGridStructure.Columns.Add(new XmlGridTextColumn("OutlineLevelCol", GetLocalizedString("CUSTFLD_LOOKUPTBL_LEVEL"), "OutlineLevel", editable: false, base.PjContext));
		}
		XmlGridColumn value = null;
		switch (g_ltinfo.Type)
		{
		case CustomField.Type.NUMBER:
			value = new XmlGridNumericColumn("ValueCol", GetLocalizedString("CUSTFLD_LOOKUPTBL_VALUE"), "Value", editable: true, base.PjContext);
			break;
		case CustomField.Type.COST:
			value = new XmlGridNumericColumn("ValueCol", GetLocalizedString("CUSTFLD_LOOKUPTBL_VALUE"), "Value", editable: true, ConversionType.Cost, base.PjContext);
			break;
		case CustomField.Type.DATE:
			value = new XmlGridDateColumn("ValueCol", GetLocalizedString("CUSTFLD_LOOKUPTBL_VALUE"), "Value", editable: true, DateFormatType.ShortDateTime, base.PjContext);
			break;
		case CustomField.Type.DURATION:
		case CustomField.Type.TEXT:
			value = new XmlGridTextColumn("ValueCol", GetLocalizedString("CUSTFLD_LOOKUPTBL_VALUE"), "Value", editable: true, base.PjContext);
			break;
		}
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(new XmlGridTextColumn("DescCol", GetLocalizedString("CUSTFLD_LOOKUPTBL_DESCRIPTION"), "Description", editable: true, base.PjContext));
		XmlGridColumn xmlGridColumn = new XmlGridTextColumn("PhoneticsCol", GetLocalizedString("CUSTFLD_LOOKUPTBL_PHONETICS"), "Phonetics", editable: true, base.PjContext);
		xmlGridColumn.Visible = IsPhoneticsColVisible();
		xmlGridStructure.Columns.Add(xmlGridColumn);
		xmlGridStructure.ChangelistProps.Add("Guid", "Guid");
		xmlGridStructure.ChangelistProps.Add("Indentation", "Indentation");
		xmlGridStructure.FixedLayout = false;
		xmlGridStructure.KeyColumn = "RowUid";
		xmlGridStructure.ClientValidation = true;
		xmlGridStructure.SelectionType = XmlGridSelection.RowCell;
		xmlGridStructure.AllowMultiSelect = true;
		xmlGridStructure.AllowRowInsert = true;
		xmlGridStructure.AllowRowDelete = true;
		xmlGridStructure.GroupDisplayColumn = "ValueCol";
		return xmlGridStructure;
	}

	private void AddClientIdReferences()
	{
		AddClientIDReference((Control)(object)idFormSectionSystemID);
		AddClientIDReference(_Operation);
	}

	protected override string ProcessCallback(string arg)
	{
		PJServerCallBack pJServerCallBack = new CFLookupTableCallBack();
		return pJServerCallBack.ProcessCallBack(arg);
	}
}
