using System;
using System.ComponentModel;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.WebControls;

internal abstract class ChartToolPartBase : EditorPart
{
	protected const string inputCssClass = "UserInput";

	protected ChartWebPart ChartWebPart => base.WebPartToEdit as ChartWebPart;

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
	}

	public static string GetStyleSheetFileName()
	{
		return ChartWebPart.LayoutsUrl + "/" + CultureInfo.CurrentCulture.LCID.ToString(CultureInfo.InvariantCulture) + "/styles/core.css";
	}

	public static string GetResourcePath()
	{
		return ChartWebPart.WebUIUrl;
	}

	public static string GetControlsResourcePath()
	{
		return ChartWebPart.WebControlResourcesUrl;
	}

	protected static void AddProperty(Table table, string label, Control control)
	{
		AddLabel(table, label);
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Controls.Add(control);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
	}

	protected static void AddPropertyCheckBox(Table table, string label, CheckBox checkBox)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Style[HtmlTextWriterStyle.Width] = "173";
		checkBox.Text = SPHttpUtility.HtmlEncode(label);
		checkBox.CssClass = "UserInput";
		tableCell.Controls.Add(checkBox);
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
	}

	protected static void AddLabel(Table table, string label)
	{
		TableRow tableRow = new TableRow();
		TableCell tableCell = new TableCell();
		tableCell.Text = SPHttpUtility.HtmlEncode(label + ":");
		tableCell.CssClass = "UserInput";
		tableRow.Cells.Add(tableCell);
		table.Rows.Add(tableRow);
	}

	protected static string PressRadioButtonScript(string radioButtonID)
	{
		return "document.getElementById('" + radioButtonID + "').checked = true;";
	}

	protected static string ToggleCheckBoxScript(string checkBoxID)
	{
		return "document.getElementById('" + checkBoxID + "').checked = ! document.getElementById('" + checkBoxID + "').checked;";
	}

	internal static void SetDefaultValue(object obj, string propertyName, TextBox textBox)
	{
		PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(obj)[propertyName];
		if (propertyDescriptor != null)
		{
			DefaultValueAttribute defaultValueAttribute = (DefaultValueAttribute)propertyDescriptor.Attributes[typeof(DefaultValueAttribute)];
			if (defaultValueAttribute != null)
			{
				propertyDescriptor.SetValue(obj, defaultValueAttribute.Value);
				textBox.Text = defaultValueAttribute.Value.ToString();
			}
		}
	}
}
