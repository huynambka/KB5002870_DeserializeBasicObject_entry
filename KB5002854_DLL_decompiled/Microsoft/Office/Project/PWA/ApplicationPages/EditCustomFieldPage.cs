using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.ClientOM;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class EditCustomFieldPage : PJWebPage
{
	private class DropDownListItemComparer : IComparer
	{
		int IComparer.Compare(object item1, object item2)
		{
			string text = ((ListItem)item1).Text;
			string text2 = ((ListItem)item2).Text;
			return text.CompareTo(text2);
		}
	}

	protected PageProperty idPageProperty;

	protected InputFormSection idFormSectionSummaryRowCalc;

	protected InputFormSection idFormSectionRolldownToAssignment;

	protected InputFormSection idFormSectionBehavior;

	protected InputFormSection idFormSectionCustomAttributes;

	protected InputFormSection idFormSectionSystemID;

	protected XmlGrid GraphGrid;

	protected XmlGrid GraphGridSummary;

	protected XmlGrid GraphGridProject;

	protected TreePickerDropper DefaultValueTreePicker;

	protected TreePickerDropper FormulaResourceFieldsTreePicker;

	protected TreePickerDropper FormulaTaskFieldsTreePicker;

	protected TreePickerDropper FormulaProjectFieldsTreePicker;

	protected TreePickerDropper FormulaFunctionTreePicker;

	protected TreePickerDropper FormulaOperatorTreePicker;

	protected TreePickerDropper DepartmentTreePicker;

	protected HtmlSelect costDropLookupTable;

	protected HtmlSelect dateDropLookupTable;

	protected HtmlSelect durDropLookupTable;

	protected HtmlSelect numDropLookupTable;

	protected HtmlSelect textDropLookupTable;

	protected CustomFieldImageButton btnInsertRow;

	protected CustomFieldImageButton btnDeleteRow;

	protected CustomFieldImageButton btnUp;

	protected CustomFieldImageButton btnDown;

	protected int costCount;

	protected int dateCount;

	protected int durCount;

	protected int numCount;

	protected int textCount;

	protected bool g_isBuiltInCF;

	protected bool g_isBuiltInDepartmentCF;

	protected CustomFieldInfo g_cfinfo;

	protected bool g_Adding;

	protected string currency;

	protected string skipBootingWinProjAlert;

	protected Guid projectEntityUid = new Guid(EntityCollection.Entities.ProjectEntity.UniqueId);

	protected Guid taskEntityUid = new Guid(EntityCollection.Entities.TaskEntity.UniqueId);

	protected Guid resourceEntityUid = new Guid(EntityCollection.Entities.ResourceEntity.UniqueId);

	internal override ClientApi? JsApiType => ClientApi.EditCustomField;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.EditCustomField;
		}
	}

	protected XmlGridStructure GraphGridStructure
	{
		get
		{
			XmlGridStructure xmlGridStructure = new XmlGridStructure();
			XmlGridDropdownKey xmlGridDropdownKey = new XmlGridDropdownKey("Tests");
			string[] array = GetLocalizedString("CUSTFLD_GRAPH_TESTS").Split('\n');
			int num = 0;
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
			xmlGridStructure.Columns.Add(xmlGridDropdownColumn = new XmlGridDropdownColumn("TestCol", GetLocalizedString("CUSTFLD_TEST"), "Test", editable: true, xmlGridDropdownKey, base.PjContext));
			xmlGridDropdownColumn.SortExpression = "DropdownText";
			XmlGridTextColumn xmlGridTextColumn;
			xmlGridStructure.Columns.Add(xmlGridTextColumn = new XmlGridTextColumn("ValueCol", GetLocalizedString("CUSTFLD_VALUES"), "Value", editable: true, base.PjContext));
			xmlGridTextColumn.DefaultValue = "";
			xmlGridStructure.Columns.Add(new XmlGridImageColumn("ImageCol", GetLocalizedString("CUSTFLD_IMAGE"), "Image", base.PjContext));
			xmlGridStructure.KeyColumn = "RowUid";
			xmlGridStructure.ClientValidation = true;
			xmlGridStructure.SelectionType = XmlGridSelection.RowCell;
			xmlGridStructure.AllowMultiSelect = false;
			xmlGridStructure.AllowRowInsert = true;
			xmlGridStructure.AllowRowDelete = true;
			return xmlGridStructure;
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		btnInsertRow.ImageUrl = PJUtility.WSSImagePath("insrow.gif");
		btnDeleteRow.ImageUrl = PJUtility.WSSImagePath("delrow.gif");
		btnUp.ImageUrl = PJUtility.WSSImagePath("arrupa.gif");
		btnDown.ImageUrl = PJUtility.WSSImagePath("arrdowna.gif");
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_EDITCUSTOMFIELD");
		g_Adding = false;
		Guid guid = ((base.PjContext.Request["_guid"] == null) ? Guid.Empty : new Guid(base.PjContext.Request["_guid"]));
		int result = -1;
		string text = base.PjContext.Request["_version"];
		if (!string.IsNullOrEmpty(text))
		{
			int.TryParse(text, out result);
		}
		if (CustomField.IsBuiltInCustomField(guid))
		{
			g_isBuiltInCF = true;
			g_isBuiltInDepartmentCF = IsBuiltInDepartmentCustomField(guid);
		}
		else
		{
			g_isBuiltInCF = false;
			g_isBuiltInDepartmentCF = false;
			if (guid.Equals(Guid.Empty))
			{
				g_Adding = true;
			}
		}
		g_cfinfo = new CustomFieldInfo(guid);
		if (g_cfinfo.Guid.Equals(CustomField.TEAM_MD_PROP_UID) && result == 1)
		{
			CustomFieldDataSet customFieldDataSet = PJContext.Current.PSI.CustomFieldsWebService.ReadCustomFieldsByMdPropUids2(new Guid[1] { g_cfinfo.Guid }, autoCheckOut: false);
			if (customFieldDataSet.CustomFields.Count > 0 && !customFieldDataSet.CustomFields[0].IsMD_LOOKUP_TABLE_UIDNull())
			{
				g_cfinfo.LookupTableGuid = customFieldDataSet.CustomFields[0].MD_LOOKUP_TABLE_UID;
			}
		}
		if (g_Adding)
		{
			idPageProperty.Title = PJUtility.FormatString(GetLocalizedString("ADMIN_EDITCUSTOMFIELD_NEW_CF_PAGE_TITLE_TXT"));
		}
		else
		{
			idPageProperty.Title = PJUtility.FormatString(GetLocalizedString("ADMIN_EDITCUSTOMFIELD_EDIT_CF_PAGE_TITLE_TXT"), g_cfinfo.Name);
		}
		currency = base.PjContext.ServerCurrency;
		skipBootingWinProjAlert = GetUserProperty("PWAUserProp_SkipBootWinProjAlert") as string;
		InitializeTreePickers();
		XmlGrid[] array = new XmlGrid[3] { GraphGrid, GraphGridSummary, GraphGridProject };
		for (int i = 0; i < array.Length; i++)
		{
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Columns.Add(new DataColumn("RowUid", typeof(int)));
			dataTable.Columns.Add(new DataColumn("Test", typeof(int)));
			dataTable.Columns.Add(new DataColumn("Value", typeof(string)));
			dataTable.Columns.Add(new DataColumn("Image", typeof(int)));
			dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns["RowUid"] };
			array[i].PagerStyle.Mode = PagerMode.NumericPages;
			array[i].AllowSorting = false;
			array[i].AllowPaging = false;
			array[i].BackImageUrl = "";
			array[i].GridStructure = GraphGridStructure;
			array[i].DataSource = dataTable;
			array[i].DataBind();
		}
		AddClientIdReferences();
		InitLookupTableDropDowns();
		LogUserEngagement("EditCustomField");
	}

	private void InitializeTreePickers()
	{
		ScriptLink.RegisterOnDemand((Page)(object)this, PJUtility.PWALibraryPath("ps.core.js"), false);
		InitLookupTableTreePickerDropper(DefaultValueTreePicker, PJUtility.GetLocalizedString("CUSTFLD_DEFAULTVALUE"), "idDivDefaultValueTree", new TreePickerLookupTableModelDropper("idDivDefaultValueTree", g_cfinfo.LookupTableGuid), g_cfinfo.IsLeafOnly, (g_cfinfo.DefaultValue != Guid.Empty) ? g_cfinfo.DefaultValue.ToString(null, CultureInfo.InvariantCulture) : null, "handleDefaultTPSelection");
		InitFormulaTreePickerDropper(FormulaFunctionTreePicker, PJUtility.GetLocalizedString("CUSTFLD_DEFAULTVALUE"), "dropFuncTree", CreateFunctionModel());
		InitFormulaTreePickerDropper(FormulaOperatorTreePicker, "Operators", "dropOpTree", CreateOperatorModel());
		InitFormulaTreePickerDropper(FormulaResourceFieldsTreePicker, "ResourceFields", "resDropCFTree", CreateFormulaFieldsTreePickerModel(new Guid(EntityCollection.Entities.ResourceEntity.UniqueId)));
		InitFormulaTreePickerDropper(FormulaTaskFieldsTreePicker, "TaskFields", "taskDropCFTree", CreateFormulaFieldsTreePickerModel(new Guid(EntityCollection.Entities.TaskEntity.UniqueId)));
		InitFormulaTreePickerDropper(FormulaProjectFieldsTreePicker, "ProjectFields", "projDropCFTree", CreateFormulaFieldsTreePickerModel(new Guid(EntityCollection.Entities.ProjectEntity.UniqueId)));
		InitLookupTableTreePickerDropper(DepartmentTreePicker, PJUtility.GetLocalizedString("CUSTFLD_DEPARTMENTCOL"), "idDivDepartmentTree", new TreePickerLookupTableModelDropper("idDivDepartmentTree", LookupTables.DEPARTMENTS_LT_UID), leafOnly: false, g_cfinfo.DepartmentUid, "handleDepartmentTPSelection");
	}

	private void InitLookupTableTreePickerDropper(TreePickerDropper treePicker, string fieldName, string targetDivId, TreePickerDataModel model, bool leafOnly, string preselectedValue, string callbackFunction)
	{
		treePicker.TargetDivID = targetDivId;
		treePicker.FieldName = fieldName;
		treePicker.Model = model;
		treePicker.SelectionMode = SelectionModel.SingleSelect;
		treePicker.SelectionOptions = ((!leafOnly) ? SelectionOptions.AllNodes : SelectionOptions.LeafOnly);
		if (!string.IsNullOrEmpty(preselectedValue))
		{
			treePicker.Preselected = new ArrayList();
			treePicker.Preselected.Add(preselectedValue);
		}
		treePicker.SearchOptions = SearchMode.Enabled;
		treePicker.CallbackFunction = callbackFunction;
	}

	private void InitFormulaTreePickerDropper(TreePickerDropper treePicker, string fieldName, string targetDivId, string modelData)
	{
		TreePickerDataModel treePickerDataModel = new TreePickerDataModel(targetDivId);
		treePickerDataModel.Data = modelData;
		treePicker.TargetDivID = targetDivId;
		treePicker.FieldName = fieldName;
		treePicker.Model = treePickerDataModel;
		treePicker.SelectionMode = SelectionModel.SelectAndForget;
		treePicker.SelectionOptions = SelectionOptions.LeafOnly;
		treePicker.SearchOptions = SearchMode.Disabled;
		treePicker.CallbackFunction = "formulaCallback";
		treePicker.Width = 350;
		treePicker.Height = 120;
	}

	private void InitLookupTableDropDowns()
	{
		GetLookupTableListItemsByType(out var costList, out costCount, out var dateList, out dateCount, out var durList, out durCount, out var numList, out numCount, out var textList, out textCount, !g_Adding);
		FillDropDownData(costDropLookupTable, costCount, costList);
		FillDropDownData(dateDropLookupTable, dateCount, dateList);
		FillDropDownData(durDropLookupTable, durCount, durList);
		FillDropDownData(numDropLookupTable, numCount, numList);
		FillDropDownData(textDropLookupTable, textCount, textList);
	}

	private void FillDropDownData(HtmlSelect cbo, int itemsCount, ListItem[] listItems)
	{
		if (cbo != null && itemsCount != 0)
		{
			for (int i = 0; i < itemsCount; i++)
			{
				cbo.Items.Add(listItems[i]);
			}
			if ((!g_isBuiltInCF && !g_Adding) || (g_isBuiltInCF && g_cfinfo.LookupTableGuid != Guid.Empty))
			{
				cbo.Disabled = true;
			}
			ListItem listItem = cbo.Items.FindByValue(g_cfinfo.LookupTableGuid.ToString());
			if (listItem != null)
			{
				listItem.Selected = true;
			}
			else
			{
				cbo.SelectedIndex = itemsCount - 1;
			}
		}
	}

	private void GetLookupTableListItemsByType(out ListItem[] costList, out int costCount, out ListItem[] dateList, out int dateCount, out ListItem[] durList, out int durCount, out ListItem[] numList, out int numCount, out ListItem[] textList, out int textCount, bool addEmptyRow)
	{
		LookupTableDataSet lookupTableDataSet = CFHelpers.GetInstance(base.PjContext).ReadLookupTables();
		costList = (addEmptyRow ? new ListItem[lookupTableDataSet.LookupTables.Count + 1] : new ListItem[lookupTableDataSet.LookupTables.Count]);
		dateList = (addEmptyRow ? new ListItem[lookupTableDataSet.LookupTables.Count + 1] : new ListItem[lookupTableDataSet.LookupTables.Count]);
		durList = (addEmptyRow ? new ListItem[lookupTableDataSet.LookupTables.Count + 1] : new ListItem[lookupTableDataSet.LookupTables.Count]);
		numList = (addEmptyRow ? new ListItem[lookupTableDataSet.LookupTables.Count + 1] : new ListItem[lookupTableDataSet.LookupTables.Count]);
		textList = (addEmptyRow ? new ListItem[lookupTableDataSet.LookupTables.Count + 1] : new ListItem[lookupTableDataSet.LookupTables.Count]);
		costCount = 0;
		dateCount = 0;
		durCount = 0;
		numCount = 0;
		textCount = 0;
		foreach (LookupTableDataSet.LookupTablesRow lookupTable in lookupTableDataSet.LookupTables)
		{
			if (!lookupTable.LT_UID.Equals(LookupTables.PROJECT_IMPACT_LT_UID) && !lookupTable.LT_UID.Equals(LookupTables.RELATIVE_IMPORTANCE_LT_UID))
			{
				switch (CustomFieldUtil.GetCFType(lookupTable))
				{
				case CustomField.Type.COST:
					costList[costCount++] = new ListItem(lookupTable.LT_NAME, lookupTable.LT_UID.ToString(null, CultureInfo.InvariantCulture));
					break;
				case CustomField.Type.DATE:
					dateList[dateCount++] = new ListItem(lookupTable.LT_NAME, lookupTable.LT_UID.ToString(null, CultureInfo.InvariantCulture));
					break;
				case CustomField.Type.DURATION:
					durList[durCount++] = new ListItem(lookupTable.LT_NAME, lookupTable.LT_UID.ToString(null, CultureInfo.InvariantCulture));
					break;
				case CustomField.Type.NUMBER:
					numList[numCount++] = new ListItem(lookupTable.LT_NAME, lookupTable.LT_UID.ToString(null, CultureInfo.InvariantCulture));
					break;
				case CustomField.Type.TEXT:
					textList[textCount++] = new ListItem(lookupTable.LT_NAME, lookupTable.LT_UID.ToString(null, CultureInfo.InvariantCulture));
					break;
				}
			}
		}
		string value = Guid.Empty.ToString(null, CultureInfo.InvariantCulture);
		if (addEmptyRow)
		{
			if (costCount > 0)
			{
				costList[costCount++] = new ListItem(string.Empty, value);
			}
			if (dateCount > 0)
			{
				dateList[dateCount++] = new ListItem(string.Empty, value);
			}
			if (durCount > 0)
			{
				durList[durCount++] = new ListItem(string.Empty, value);
			}
			if (numCount > 0)
			{
				numList[numCount++] = new ListItem(string.Empty, value);
			}
			if (textCount > 0)
			{
				textList[textCount++] = new ListItem(string.Empty, value);
			}
		}
		costList = SortDropDownList(costList);
		durList = SortDropDownList(durList);
		dateList = SortDropDownList(dateList);
		numList = SortDropDownList(numList);
		textList = SortDropDownList(textList);
	}

	private static ListItem[] SortDropDownList(ListItem[] items)
	{
		ArrayList arrayList = new ArrayList();
		foreach (ListItem listItem in items)
		{
			if (listItem != null)
			{
				arrayList.Add(listItem);
			}
		}
		arrayList.Sort(new DropDownListItemComparer());
		return (ListItem[])arrayList.ToArray(typeof(ListItem));
	}

	private string CreateFunctionModel()
	{
		TPModelProducer tPModelProducer = new TPModelProducer();
		string[] array = PJUtility.GetLocalizedString("CUSTFLD_FUNCTIONTREE").Split('\n');
		string text = null;
		int num = 0;
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (text2.Trim().Length != 0)
			{
				if (text2[0] == '.')
				{
					num++;
					string text3 = text2.Substring(1).Trim();
					tPModelProducer.Insert(text3, text3 + " ", num.ToString(), text);
				}
				else
				{
					num++;
					string text4 = text2.Trim();
					text = num.ToString();
					tPModelProducer.Insert(text4, text4 + " ", text, null);
				}
			}
		}
		return tPModelProducer.SerializeModel();
	}

	private string CreateOperatorModel()
	{
		TPModelProducer tPModelProducer = new TPModelProducer();
		string[] array = new string[17]
		{
			"+", "-", "*", "/", "&", "MOD", "\\", "^", "(", ")",
			"=", "<>", "<", ">", "AND", "OR", "NOT"
		};
		int num = 0;
		string[] array2 = array;
		foreach (string text in array2)
		{
			tPModelProducer.Insert(text, text + " ", num++.ToString(), null);
		}
		return tPModelProducer.SerializeModel();
	}

	private string CreateFormulaFieldsTreePickerModel(Guid entityUid)
	{
		TPModelProducer tPModelProducer = new TPModelProducer();
		Dictionary<CustomField.Type, string> dictionary = new Dictionary<CustomField.Type, string>();
		dictionary[CustomField.Type.COST] = "1";
		dictionary[CustomField.Type.DATE] = "2";
		dictionary[CustomField.Type.DURATION] = "3";
		dictionary[CustomField.Type.FLAG] = "4";
		dictionary[CustomField.Type.NUMBER] = "5";
		dictionary[CustomField.Type.TEXT] = "6";
		tPModelProducer.Insert(PJUtility.GetLocalizedString("CUSTFLD_COSTTYPE").ToString(), "", "1", null);
		tPModelProducer.Insert(PJUtility.GetLocalizedString("CUSTFLD_DATETYPE").ToString(), "", "2", null);
		tPModelProducer.Insert(PJUtility.GetLocalizedString("CUSTFLD_DURATIONTYPE").ToString(), "", "3", null);
		tPModelProducer.Insert(PJUtility.GetLocalizedString("CUSTFLD_FLAGTYPE").ToString(), "", "4", null);
		tPModelProducer.Insert(PJUtility.GetLocalizedString("CUSTFLD_NUMBERTYPE").ToString(), "", "5", null);
		tPModelProducer.Insert(PJUtility.GetLocalizedString("CUSTFLD_TEXTTYPE").ToString(), "", "6", null);
		int num = 7;
		ViewFieldList viewFieldList = null;
		CFHelpers instance = CFHelpers.GetInstance(base.PjContext);
		if (entityUid.Equals(new Guid(EntityCollection.Entities.ResourceEntity.UniqueId)))
		{
			viewFieldList = instance.ViewGetAllResRegFieldsAndTypesTyped();
		}
		else if (entityUid.Equals(new Guid(EntityCollection.Entities.ProjectEntity.UniqueId)))
		{
			viewFieldList = instance.ViewGetAllProjectFieldsAndTypesTyped(new Guid("{EBAD93E7-2149-410D-9A39-A8680738329D}"));
		}
		else if (entityUid.Equals(new Guid(EntityCollection.Entities.TaskEntity.UniqueId)))
		{
			viewFieldList = instance.ViewGetAllProjectFieldsAndTypesTyped(new Guid("{EBAD93E7-2149-410D-9A39-A8680738329D}"));
		}
		if (viewFieldList != null)
		{
			foreach (ViewField item in viewFieldList)
			{
				if (item.ConvString != null && item.FieldType != ViewConstants.FieldType.LocalCustomField)
				{
					tPModelProducer.Insert(item.ConvString, "[" + item.ConvString + "] ", num++.ToString(), dictionary[GetCustomFieldTypeFromTextConvType((int)item.ConvType.Value)]);
				}
			}
		}
		return tPModelProducer.SerializeModel();
	}

	private CustomField.Type GetCustomFieldTypeFromTextConvType(int TextConvType)
	{
		switch (TextConvType)
		{
		case 1:
		case 2:
		case 3:
		case 5:
		case 8:
		case 10:
		case 12:
		case 13:
		case 14:
		case 15:
		case 18:
		case 20:
		case 24:
		case 25:
		case 29:
		case 37:
		case 41:
			return CustomField.Type.NUMBER;
		case 9:
		case 11:
			return CustomField.Type.COST;
		case 4:
		case 23:
		case 27:
			return CustomField.Type.DATE;
		case 6:
		case 7:
		case 28:
			return CustomField.Type.DURATION;
		case 16:
		case 17:
		case 58:
			return CustomField.Type.FLAG;
		case 21:
		case 22:
		case 30:
		case 31:
		case 32:
		case 33:
		case 38:
			return CustomField.Type.TEXT;
		default:
			return CustomField.Type.TEXT;
		}
	}

	protected override string ProcessCallback(string arg)
	{
		PJServerCallBack pJServerCallBack = new CFLookupTableCallBack();
		return pJServerCallBack.ProcessCallBack(arg);
	}

	protected void AddClientIdReferences()
	{
		AddClientIDReference((Control)(object)idFormSectionSummaryRowCalc);
		AddClientIDReference((Control)(object)idFormSectionRolldownToAssignment);
		AddClientIDReference((Control)(object)idFormSectionBehavior);
		AddClientIDReference((Control)(object)idFormSectionCustomAttributes);
		AddClientIDReference((Control)(object)idFormSectionSystemID);
		AddClientIDReference(costDropLookupTable);
		AddClientIDReference(dateDropLookupTable);
		AddClientIDReference(durDropLookupTable);
		AddClientIDReference(numDropLookupTable);
		AddClientIDReference(textDropLookupTable);
	}

	private static bool IsBuiltInDepartmentCustomField(Guid guid)
	{
		if (!guid.Equals(CustomField.PROJECT_DEPARTMENT_MD_PROP_UID))
		{
			return guid.Equals(CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID);
		}
		return true;
	}
}
