using System;
using System.Globalization;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebPartPages;

internal class DimensionPropertyRow : PropertySheetRow, INamingContainer
{
	private const string RadioGroupNameBase = "DimensionEditorGroup";

	private TextBox _fixedEditBox;

	private Table valueEdit;

	private RadioButton _yesButton;

	private RadioButton _noButton;

	private DropDownList _measureDropdown;

	private string _queryCaption;

	private string _noCaption;

	private SPEditorPartStringProperty m_SPEditorPartStringProperty;

	private static string UnitTypeToUnitAbbrev(UnitType unitType)
	{
		return unitType switch
		{
			UnitType.Cm => "cm", 
			UnitType.Mm => "mm", 
			UnitType.Inch => "in", 
			UnitType.Pixel => "px", 
			UnitType.Pica => "pc", 
			UnitType.Point => "pt", 
			UnitType.Em => "em", 
			UnitType.Ex => "ex", 
			UnitType.Percentage => "%", 
			_ => "", 
		};
	}

	private DropDownList CreateMeasureDropdown()
	{
		DropDownList dropDownList = new DropDownList();
		ListItem[] array = new ListItem[6]
		{
			new ListItem(WebPartPageResource.GetString("CssUnitCm"), UnitType.Cm.ToString()),
			new ListItem(WebPartPageResource.GetString("CssUnitIn"), UnitType.Inch.ToString()),
			new ListItem(WebPartPageResource.GetString("CssUnitMm"), UnitType.Mm.ToString()),
			new ListItem(WebPartPageResource.GetString("CssUnitPt"), UnitType.Point.ToString()),
			new ListItem(WebPartPageResource.GetString("CssUnitPc"), UnitType.Pica.ToString()),
			new ListItem(WebPartPageResource.GetString("CssUnitPx"), UnitType.Pixel.ToString())
		};
		array[5].Selected = true;
		dropDownList.Items.AddRange(array);
		dropDownList.ID = "UnitsDropdown";
		return dropDownList;
	}

	public DimensionPropertyRow(SPEditorPartStringProperty psp, string queryCaption, string noCaption)
		: base(psp)
	{
		_queryCaption = queryCaption;
		_noCaption = noCaption;
		m_SPEditorPartStringProperty = psp;
	}

	protected override WebControl CreateEditor()
	{
		valueEdit = new Table();
		valueEdit.CellPadding = 2;
		valueEdit.CellSpacing = 0;
		valueEdit.Style["border-collapse"] = "collapse";
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.ColumnSpan = 2;
		Label label = new Label();
		label.Text = _queryCaption;
		tableCell.Controls.Add(label);
		tableRow.Cells.Add(tableCell);
		valueEdit.Rows.Add(tableRow);
		TableRow tableRow2 = new TableRow();
		TableCell tableCell2 = new TableCell();
		_yesButton = new RadioButton();
		_yesButton.Text = WebPartPageResource.GetString("Yes");
		_yesButton.GroupName = "DimensionEditorGroup";
		_yesButton.ID = "YesOption";
		tableCell2.Controls.Add(_yesButton);
		tableRow2.Cells.Add(tableCell2);
		TableCell tableCell3 = new TableCell();
		_fixedEditBox = new TextBox();
		_fixedEditBox.Columns = 5;
		_fixedEditBox.CssClass = "UserInput";
		_fixedEditBox.ID = "SizeTextBox";
		_fixedEditBox.ToolTip = WebPartPageResource.GetString("UnitValue", base.LabelText);
		_fixedEditBox.Style["text-align"] = "right";
		tableCell3.Controls.Add(_fixedEditBox);
		tableCell3.Controls.Add(new LiteralControl("&nbsp;"));
		_measureDropdown = CreateMeasureDropdown();
		if (Utility.BrowserIsIE(Context.Request.Browser))
		{
			LabelTagControl labelTagControl = new LabelTagControl(_measureDropdown, WebPartPageResource.GetString("UnitOfMeasure"));
			labelTagControl.Display = false;
			labelTagControl.RenderFor = true;
			tableCell3.Controls.Add(labelTagControl);
		}
		tableCell3.Controls.Add(_measureDropdown);
		tableRow2.Cells.Add(tableCell3);
		valueEdit.Rows.Add(tableRow2);
		TableRow tableRow3 = new TableRow();
		TableCell tableCell4 = new TableCell();
		tableCell4.ColumnSpan = 2;
		_noButton = new RadioButton();
		_noButton.Text = _noCaption;
		_noButton.ID = "NoOption";
		_noButton.GroupName = "DimensionEditorGroup";
		tableCell4.Controls.Add(_noButton);
		tableRow3.Cells.Add(tableCell4);
		valueEdit.Rows.Add(tableRow3);
		return valueEdit;
	}

	protected override SPEditorPartPropertyApplyChangesEventArgs ControlToProperty()
	{
		if (_yesButton.Checked)
		{
			string text;
			try
			{
				text = UnitTypeToUnitAbbrev((UnitType)Enum.Parse(typeof(UnitType), _measureDropdown.SelectedItem.Value));
			}
			catch (Exception)
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyUnitFormatException"));
			}
			try
			{
				string text2 = double.Parse(_fixedEditBox.Text, NumberStyles.Float | NumberStyles.AllowThousands, Thread.CurrentThread.CurrentCulture.NumberFormat).ToString(CultureInfo.InvariantCulture);
				return new SPEditorPartStringPropertyApplyChangesEventArgs(text2 + text);
			}
			catch
			{
				throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyDimensionFormatException"));
			}
		}
		return new SPEditorPartStringPropertyApplyChangesEventArgs(string.Empty);
	}

	protected override void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs)
	{
		bool flag = SPEditorPartPropertySyncChangesEventArgs.Value == null || SPEditorPartPropertySyncChangesEventArgs.Value.ToString().Length == 0;
		if (flag)
		{
			_fixedEditBox.Text = "";
		}
		else
		{
			try
			{
				string text = SPEditorPartPropertySyncChangesEventArgs.Value.ToString();
				Unit unit = Unit.Parse(text, CultureInfo.InvariantCulture);
				ListItem listItem = _measureDropdown.Items.FindByValue(unit.Type.ToString());
				if (listItem == null)
				{
					throw new Exception();
				}
				_measureDropdown.SelectedIndex = _measureDropdown.Items.IndexOf(listItem);
				int num = text.Length - 1;
				while (num > 0 && !char.IsNumber(text, num))
				{
					num--;
				}
				num++;
				if (num < text.Length)
				{
					text = text.Substring(0, num);
				}
				text = double.Parse(text, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture.NumberFormat).ToString(Thread.CurrentThread.CurrentCulture);
				_fixedEditBox.Text = text;
			}
			catch (Exception)
			{
				flag = true;
				_fixedEditBox.Text = "";
			}
		}
		_noButton.Checked = flag;
		_yesButton.Checked = !flag;
	}
}
