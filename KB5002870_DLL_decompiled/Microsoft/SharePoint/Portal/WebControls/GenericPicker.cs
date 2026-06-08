using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class GenericPicker : LayoutsPageBase
{
	private const string Position = "Position";

	private const string FieldName = "FieldName";

	private const string ActionType = "ActionType";

	private const string IsDisplayed = "IsDisplayed";

	private const string Referrer = "Referrer";

	private const string SelectedNames = "SelectedNames";

	public const string ToolpartQualifier = "BdcToolPart";

	public const string SelectedObjectsField = "BdcToolPartSelectedObjects";

	private string[] actionNames;

	private string[] fieldNames;

	private IEntity entity;

	private List<string> selectedNames;

	private IMetadataCatalog metadataCatalog;

	protected Table pickerTable;

	protected Literal dialogTitle;

	protected Literal dialogDescription;

	protected string mode;

	private IMetadataCatalog MetadataCatalog
	{
		get
		{
			if (metadataCatalog == null)
			{
				metadataCatalog = BdcUtility.GetMetadataCatalog();
			}
			return metadataCatalog;
		}
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		if (SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "EntityNamespace") == null || SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "EntityName") == null)
		{
			return;
		}
		try
		{
			string text = SPHttpUtility.UrlPathDecode(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "EntityNamespace"), false);
			string text2 = SPHttpUtility.UrlPathDecode(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "EntityName"), false);
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
			{
				return;
			}
			entity = BdcUtility.GetEntity(MetadataCatalog, text, text2);
		}
		catch (MetadataObjectNotFoundException)
		{
			return;
		}
		mode = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "Mode");
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		((DialogMaster)((Control)(object)this).Page.Master).OkButton.Click += BtnOk_Click;
		((DialogMaster)((Control)(object)this).Page.Master).OkButton.Attributes.Add("AccessKey", "O");
		SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "BdcToolPartSelectedObjects", "");
		selectedNames = (List<string>)((Control)(object)this).ViewState["SelectedNames"];
		if (selectedNames == null && !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "BdcToolPartSelectedObjects", (SPRequestParameterSource)1)))
		{
			StringReader input = new StringReader(SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "BdcToolPartSelectedObjects", (SPRequestParameterSource)1));
			using (XmlReader xmlReader = XmlReader.Create(input, new XmlReaderSettings
			{
				XmlResolver = null
			}))
			{
				selectedNames = (List<string>)new XmlSerializer(typeof(List<string>)).Deserialize(xmlReader);
			}
			((Control)(object)this).ViewState["SelectedNames"] = selectedNames;
		}
		if (selectedNames != null)
		{
			AddTableHeader();
			if (mode == "Action")
			{
				PopulateActionList();
			}
			else
			{
				PopulateFieldList();
			}
		}
	}

	protected override void CreateChildControls()
	{
		((UnsecuredLayoutsPageBase)this).CreateChildControls();
	}

	protected void BtnOk_Click(object sender, EventArgs e)
	{
		int num = ((mode == "Action") ? actionNames.Length : fieldNames.Length);
		Hashtable hashtable = new Hashtable();
		checked
		{
			for (int i = 0; i < num; i++)
			{
				CheckBox checkBox = (CheckBox)pickerTable.FindControl("IsDisplayed" + i);
				if (checkBox.Checked)
				{
					DropDownList dropDownList = (DropDownList)pickerTable.FindControl("Position" + i);
					hashtable[dropDownList.SelectedIndex] = ((mode == "Action") ? actionNames[i] : fieldNames[i]);
				}
			}
			selectedNames.Clear();
			for (int j = 0; j < num; j++)
			{
				if (hashtable[j] != null)
				{
					selectedNames.Add((string)hashtable[j]);
				}
			}
			XmlSerializer xmlSerializer = new XmlSerializer(selectedNames.GetType());
			StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
			xmlSerializer.Serialize(stringWriter, selectedNames);
			SPPageContentManager.RegisterHiddenField(((Control)(object)this).Page, "bdwpReturnValue", stringWriter.ToString());
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		FillTableHeaderPointers();
	}

	private void AddTableHeader()
	{
		TableHeaderRow tableHeaderRow = new TableHeaderRow();
		TableHeaderCell tableHeaderCell = new TableHeaderCell();
		tableHeaderCell.HorizontalAlign = HorizontalAlign.Center;
		tableHeaderCell.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6231));
		tableHeaderCell.ID = "IsDisplayed";
		tableHeaderRow.Cells.Add(tableHeaderCell);
		TableHeaderCell tableHeaderCell2 = new TableHeaderCell();
		tableHeaderCell2.HorizontalAlign = HorizontalAlign.Left;
		tableHeaderCell2.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6232));
		tableHeaderCell2.ID = "FieldName";
		tableHeaderRow.Cells.Add(tableHeaderCell2);
		if (mode == "Action")
		{
			TableHeaderCell tableHeaderCell3 = new TableHeaderCell();
			tableHeaderCell3.HorizontalAlign = HorizontalAlign.Left;
			tableHeaderCell3.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6228));
			tableHeaderCell3.ID = "ActionType";
			tableHeaderRow.Cells.Add(tableHeaderCell3);
		}
		TableHeaderCell tableHeaderCell4 = new TableHeaderCell();
		tableHeaderCell4.HorizontalAlign = HorizontalAlign.Center;
		tableHeaderCell4.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6233));
		tableHeaderCell4.ID = "Position";
		tableHeaderRow.Cells.Add(tableHeaderCell4);
		pickerTable.Rows.Add(tableHeaderRow);
	}

	private static int AddRowToTable(Table pickerTable, int rowCount, int totalCount, string localizedName, bool isSelected, bool isTypeCellRequired, bool isItem)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Width = new Unit(20.0, UnitType.Percentage);
		tableCell.HorizontalAlign = HorizontalAlign.Center;
		CheckBox checkBox = new CheckBox();
		checkBox.ID = "IsDisplayed" + rowCount;
		checkBox.Checked = isSelected;
		tableCell.Controls.Add(checkBox);
		tableRow.Cells.Add(tableCell);
		TableCell tableCell2 = new TableCell();
		tableCell2.Text = SPHttpUtility.HtmlEncode(localizedName);
		tableCell2.HorizontalAlign = HorizontalAlign.Left;
		tableRow.Cells.Add(tableCell2);
		if (isTypeCellRequired)
		{
			TableCell tableCell3 = new TableCell();
			tableCell3.Text = SPHttpUtility.HtmlEncode(isItem ? StringResourceManager.GetString((LocStringId)6230) : StringResourceManager.GetString((LocStringId)6229));
			tableCell3.HorizontalAlign = HorizontalAlign.Left;
			tableRow.Cells.Add(tableCell3);
		}
		TableCell tableCell4 = new TableCell();
		tableCell4.Width = new Unit(20.0, UnitType.Percentage);
		tableCell4.HorizontalAlign = HorizontalAlign.Center;
		DropDownList dropDownList = new DropDownList();
		dropDownList.Attributes.Add("onchange", "Reorder(this," + rowCount + "," + totalCount + ")");
		dropDownList.ID = "Position" + rowCount;
		checked
		{
			for (int i = 1; i <= totalCount; i++)
			{
				dropDownList.Items.Add(new ListItem(i.ToString(NumberFormatInfo.CurrentInfo)));
			}
			dropDownList.SelectedIndex = rowCount++;
			tableCell4.Controls.Add(dropDownList);
			tableRow.Cells.Add(tableCell4);
			pickerTable.Rows.Add(tableRow);
			return rowCount;
		}
	}

	private void PopulateActionList()
	{
		dialogTitle.Text = StringResourceManager.GetString((LocStringId)6669);
		dialogDescription.Text = StringResourceManager.GetString((LocStringId)6670);
		INamedActionDictionary actions = ((IDataClass)entity).GetActions();
		List<IAction> list = new List<IAction>();
		int count = ((IReadOnlyCollection<KeyValuePair<string, IAction>>)(object)actions).Count;
		actionNames = new string[count];
		int num = 0;
		foreach (string selectedName in selectedNames)
		{
			if (((IReadOnlyDictionary<string, IAction>)(object)actions).ContainsKey(selectedName))
			{
				IAction val = ((IReadOnlyDictionary<string, IAction>)(object)actions)[selectedName];
				actionNames[num] = ((IMetadataStruct)val).Name;
				num = AddRowToTable(pickerTable, num, count, BdcUtility.GetLocalizedName((IMetadataObject)(object)val), isSelected: true, isTypeCellRequired: true, ((IReadOnlyCollection<KeyValuePair<string, IActionParameter>>)(object)val.GetActionParameters()).Count > 0);
			}
		}
		foreach (IAction value in ((IReadOnlyDictionary<string, IAction>)(object)actions).Values)
		{
			if (!selectedNames.Contains(((IMetadataStruct)value).Name))
			{
				list.Add(value);
			}
		}
		list.Sort(new ActionComparer());
		foreach (IAction item in list)
		{
			actionNames[num] = ((IMetadataStruct)item).Name;
			num = AddRowToTable(pickerTable, num, count, BdcUtility.GetLocalizedName((IMetadataObject)(object)item), isSelected: false, isTypeCellRequired: true, ((IReadOnlyCollection<KeyValuePair<string, IActionParameter>>)(object)item.GetActionParameters()).Count > 0);
		}
		if (num == 0)
		{
			dialogDescription.Text = StringResourceManager.GetString((LocStringId)6671);
		}
	}

	private void PopulateFieldList()
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		dialogTitle.Text = StringResourceManager.GetString((LocStringId)6672);
		dialogDescription.Text = StringResourceManager.GetString((LocStringId)6673);
		string value = SPRequestParameterUtility.GetValue<string>(((Control)(object)this).Page.Request, "View");
		IFieldCollection val = ((!string.IsNullOrEmpty(value)) ? entity.GetSpecificFinderView(value).Fields : entity.GetDefaultSpecificFinderView().Fields);
		Hashtable hashtable = new Hashtable();
		foreach (IField item in (IEnumerable<IField>)val)
		{
			hashtable[item.Name] = item;
		}
		fieldNames = new string[hashtable.Count];
		int num = 0;
		int totalCount = fieldNames.Length;
		foreach (string selectedName in selectedNames)
		{
			IField val2 = (IField)hashtable[selectedName];
			if (val2 != null)
			{
				hashtable.Remove(selectedName);
				fieldNames[num] = val2.Name;
				num = AddRowToTable(pickerTable, num, totalCount, BdcUtility.GetLocalizedName(val2), isSelected: true, isTypeCellRequired: false, isItem: false);
			}
		}
		IField[] array = (IField[])(object)new IField[hashtable.Count];
		hashtable.Values.CopyTo(array, 0);
		Array.Sort(array, new FieldComparer());
		IField[] array2 = array;
		foreach (IField val3 in array2)
		{
			fieldNames[num] = val3.Name;
			num = AddRowToTable(pickerTable, num, totalCount, BdcUtility.GetLocalizedName(val3), isSelected: false, isTypeCellRequired: false, isItem: false);
		}
		if (num == 0)
		{
			dialogDescription.Text = StringResourceManager.GetString((LocStringId)6674);
		}
	}

	private void FillTableHeaderPointers()
	{
		if (pickerTable.Rows.Count == 0)
		{
			return;
		}
		TableRow tableRow = pickerTable.Rows[0];
		checked
		{
			for (int i = 1; i < pickerTable.Rows.Count; i++)
			{
				TableRow tableRow2 = pickerTable.Rows[i];
				for (int j = 0; j < tableRow2.Cells.Count; j++)
				{
					tableRow2.Cells[j].Attributes.Add("headers", tableRow.Cells[j].ClientID);
				}
			}
		}
	}
}
