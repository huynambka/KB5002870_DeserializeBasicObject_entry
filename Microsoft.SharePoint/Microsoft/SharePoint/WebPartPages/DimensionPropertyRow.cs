using System;
using System.Globalization;
using System.Threading;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DDA RID: 11738
	internal class DimensionPropertyRow : PropertySheetRow, INamingContainer
	{
		// Token: 0x0601C791 RID: 116625 RVA: 0x009BA660 File Offset: 0x009B8860
		private static string UnitTypeToUnitAbbrev(UnitType unitType)
		{
			switch (unitType)
			{
			case UnitType.Pixel:
				return "px";
			case UnitType.Point:
				return "pt";
			case UnitType.Pica:
				return "pc";
			case UnitType.Inch:
				return "in";
			case UnitType.Mm:
				return "mm";
			case UnitType.Cm:
				return "cm";
			case UnitType.Percentage:
				return "%";
			case UnitType.Em:
				return "em";
			case UnitType.Ex:
				return "ex";
			default:
				return "";
			}
		}

		// Token: 0x0601C792 RID: 116626 RVA: 0x009BA6D8 File Offset: 0x009B88D8
		private DropDownList CreateMeasureDropdown()
		{
			DropDownList dropDownList = new DropDownList();
			ListItem[] array = new ListItem[]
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

		// Token: 0x0601C793 RID: 116627 RVA: 0x009BA7C1 File Offset: 0x009B89C1
		public DimensionPropertyRow(SPEditorPartStringProperty psp, string queryCaption, string noCaption)
			: base(psp)
		{
			this._queryCaption = queryCaption;
			this._noCaption = noCaption;
			this.m_SPEditorPartStringProperty = psp;
		}

		// Token: 0x0601C794 RID: 116628 RVA: 0x009BA7E0 File Offset: 0x009B89E0
		protected override WebControl CreateEditor()
		{
			this.valueEdit = new Table();
			this.valueEdit.CellPadding = 2;
			this.valueEdit.CellSpacing = 0;
			this.valueEdit.Style["border-collapse"] = "collapse";
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			tableCell.ColumnSpan = 2;
			Label label = new Label();
			label.Text = this._queryCaption;
			tableCell.Controls.Add(label);
			tableRow.Cells.Add(tableCell);
			this.valueEdit.Rows.Add(tableRow);
			TableRow tableRow2 = new TableRow();
			TableCell tableCell2 = new TableCell();
			this._yesButton = new RadioButton();
			this._yesButton.Text = WebPartPageResource.GetString("Yes");
			this._yesButton.GroupName = "DimensionEditorGroup";
			this._yesButton.ID = "YesOption";
			tableCell2.Controls.Add(this._yesButton);
			tableRow2.Cells.Add(tableCell2);
			TableCell tableCell3 = new TableCell();
			this._fixedEditBox = new TextBox();
			this._fixedEditBox.Columns = 5;
			this._fixedEditBox.CssClass = "UserInput";
			this._fixedEditBox.ID = "SizeTextBox";
			this._fixedEditBox.ToolTip = WebPartPageResource.GetString("UnitValue", new object[] { base.LabelText });
			this._fixedEditBox.Style["text-align"] = "right";
			tableCell3.Controls.Add(this._fixedEditBox);
			tableCell3.Controls.Add(new LiteralControl("&nbsp;"));
			this._measureDropdown = this.CreateMeasureDropdown();
			if (Utility.BrowserIsIE(this.Context.Request.Browser))
			{
				LabelTagControl labelTagControl = new LabelTagControl(this._measureDropdown, WebPartPageResource.GetString("UnitOfMeasure"));
				labelTagControl.Display = false;
				labelTagControl.RenderFor = true;
				tableCell3.Controls.Add(labelTagControl);
			}
			tableCell3.Controls.Add(this._measureDropdown);
			tableRow2.Cells.Add(tableCell3);
			this.valueEdit.Rows.Add(tableRow2);
			TableRow tableRow3 = new TableRow();
			TableCell tableCell4 = new TableCell();
			tableCell4.ColumnSpan = 2;
			this._noButton = new RadioButton();
			this._noButton.Text = this._noCaption;
			this._noButton.ID = "NoOption";
			this._noButton.GroupName = "DimensionEditorGroup";
			tableCell4.Controls.Add(this._noButton);
			tableRow3.Cells.Add(tableCell4);
			this.valueEdit.Rows.Add(tableRow3);
			return this.valueEdit;
		}

		// Token: 0x0601C795 RID: 116629 RVA: 0x009BAAA8 File Offset: 0x009B8CA8
		protected override SPEditorPartPropertyApplyChangesEventArgs ControlToProperty()
		{
			if (this._yesButton.Checked)
			{
				string text;
				try
				{
					text = DimensionPropertyRow.UnitTypeToUnitAbbrev((UnitType)Enum.Parse(typeof(UnitType), this._measureDropdown.SelectedItem.Value));
				}
				catch (Exception)
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyUnitFormatException"));
				}
				try
				{
					string text2 = double.Parse(this._fixedEditBox.Text, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent, Thread.CurrentThread.CurrentCulture.NumberFormat).ToString(CultureInfo.InvariantCulture);
					return new SPEditorPartStringPropertyApplyChangesEventArgs(text2 + text);
				}
				catch
				{
					throw new WebPartPageUserException(WebPartPageResource.GetString("FriendlyDimensionFormatException"));
				}
			}
			return new SPEditorPartStringPropertyApplyChangesEventArgs(string.Empty);
		}

		// Token: 0x0601C796 RID: 116630 RVA: 0x009BAB7C File Offset: 0x009B8D7C
		protected override void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs)
		{
			bool flag = SPEditorPartPropertySyncChangesEventArgs.Value == null || SPEditorPartPropertySyncChangesEventArgs.Value.ToString().Length == 0;
			if (flag)
			{
				this._fixedEditBox.Text = "";
			}
			else
			{
				try
				{
					string text = SPEditorPartPropertySyncChangesEventArgs.Value.ToString();
					Unit unit = Unit.Parse(text, CultureInfo.InvariantCulture);
					ListItem listItem = this._measureDropdown.Items.FindByValue(unit.Type.ToString());
					if (listItem == null)
					{
						throw new Exception();
					}
					this._measureDropdown.SelectedIndex = this._measureDropdown.Items.IndexOf(listItem);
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
					text = double.Parse(text, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands | NumberStyles.AllowExponent, CultureInfo.InvariantCulture.NumberFormat).ToString(Thread.CurrentThread.CurrentCulture);
					this._fixedEditBox.Text = text;
				}
				catch (Exception)
				{
					flag = true;
					this._fixedEditBox.Text = "";
				}
			}
			this._noButton.Checked = flag;
			this._yesButton.Checked = !flag;
		}

		// Token: 0x04017ACE RID: 96974
		private const string RadioGroupNameBase = "DimensionEditorGroup";

		// Token: 0x04017ACF RID: 96975
		private TextBox _fixedEditBox;

		// Token: 0x04017AD0 RID: 96976
		private Table valueEdit;

		// Token: 0x04017AD1 RID: 96977
		private RadioButton _yesButton;

		// Token: 0x04017AD2 RID: 96978
		private RadioButton _noButton;

		// Token: 0x04017AD3 RID: 96979
		private DropDownList _measureDropdown;

		// Token: 0x04017AD4 RID: 96980
		private string _queryCaption;

		// Token: 0x04017AD5 RID: 96981
		private string _noCaption;

		// Token: 0x04017AD6 RID: 96982
		private SPEditorPartStringProperty m_SPEditorPartStringProperty;
	}
}
