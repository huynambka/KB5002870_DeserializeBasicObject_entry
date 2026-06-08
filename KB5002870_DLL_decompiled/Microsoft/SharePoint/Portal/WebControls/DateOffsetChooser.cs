using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Resources;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class DateOffsetChooser : WebControl, INamingContainer
{
	private enum DateOffsetDirection
	{
		Before = 1,
		After
	}

	private DropDownList offsetDirectiontList;

	private TextBox offsetDaysTextBox;

	private CustomValidator textBoxValidator;

	public bool HasValue
	{
		get
		{
			int result = 0;
			if (!string.IsNullOrEmpty(offsetDaysTextBox.Text))
			{
				return int.TryParse(offsetDaysTextBox.Text, out result);
			}
			return false;
		}
	}

	public int OffsetDays
	{
		get
		{
			EnsureChildControls();
			int result = 0;
			if (int.TryParse(offsetDaysTextBox.Text, out result))
			{
				result = Math.Abs(result);
				DateOffsetDirection dateOffsetDirection = (DateOffsetDirection)Enum.Parse(typeof(DateOffsetDirection), offsetDirectiontList.SelectedValue);
				if (dateOffsetDirection == DateOffsetDirection.Before)
				{
					result = checked(-result);
				}
			}
			return result;
		}
		set
		{
			EnsureChildControls();
			offsetDaysTextBox.Text = Math.Abs(value).ToString(CultureInfo.CurrentUICulture);
			DateOffsetDirection dateOffsetDirection = ((value < 0) ? DateOffsetDirection.Before : DateOffsetDirection.After);
			offsetDirectiontList.SelectedValue = Enum.Format(typeof(DateOffsetDirection), dateOffsetDirection, "d");
		}
	}

	public bool EnableValidation
	{
		get
		{
			EnsureChildControls();
			return textBoxValidator.Enabled;
		}
		set
		{
			EnsureChildControls();
			textBoxValidator.Enabled = value;
		}
	}

	protected override void CreateChildControls()
	{
		DropDownList dropDownList = new DropDownList();
		dropDownList.ID = "OffsetDirection";
		dropDownList.Items.Add(new ListItem(StringResourceManager.GetString(LocStringId.DateOffsetChooser_Before), Enum.Format(typeof(DateOffsetDirection), DateOffsetDirection.Before, "d")));
		dropDownList.Items.Add(new ListItem(StringResourceManager.GetString(LocStringId.DateOffsetChooser_After), Enum.Format(typeof(DateOffsetDirection), DateOffsetDirection.After, "d")));
		TextBox textBox = new TextBox();
		textBox.MaxLength = 3;
		textBox.Columns = 3;
		textBox.Text = 0.ToString(CultureInfo.CurrentCulture);
		textBox.ID = "OffsetDays";
		textBox.CssClass = "UserInput";
		CustomValidator customValidator = new CustomValidator();
		customValidator.ValidationGroup = "ToolPaneValidators";
		customValidator.ControlToValidate = textBox.ClientID;
		customValidator.Display = ValidatorDisplay.Dynamic;
		customValidator.ErrorMessage = StringResourceManager.GetString(LocStringId.DateOffsetChooser_EnterValidOffset);
		customValidator.ValidateEmptyText = true;
		customValidator.ServerValidate += rangeValidator_ServerValidate;
		offsetDirectiontList = dropDownList;
		offsetDaysTextBox = textBox;
		textBoxValidator = customValidator;
		Controls.Add(offsetDirectiontList);
		Controls.Add(offsetDaysTextBox);
		Controls.Add(textBoxValidator);
		base.CreateChildControls();
	}

	protected override void RenderContents(HtmlTextWriter writer)
	{
		string format = StringResourceManager.GetString(LocStringId.DateOffsetChooser_DaysOffsetFormat);
		writer.Write(string.Format(CultureInfo.CurrentCulture, format, RenderControlToString(offsetDaysTextBox, writer.FormatProvider), RenderControlToString(offsetDirectiontList, writer.FormatProvider), StringResourceManager.GetString(LocStringId.DateOffsetChooser_Offset), StringResourceManager.GetString(LocStringId.DateOffsetChooser_days)));
		writer.Write("<br />");
		textBoxValidator.RenderControl(writer);
	}

	private static string RenderControlToString(Control c, IFormatProvider formatProvider)
	{
		StringBuilder stringBuilder = new StringBuilder();
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder, formatProvider));
		c.RenderControl(htmlTextWriter);
		htmlTextWriter.Flush();
		return stringBuilder.ToString();
	}

	private void rangeValidator_ServerValidate(object source, ServerValidateEventArgs e)
	{
		e.IsValid = false;
		if (source is BaseValidator baseValidator)
		{
			int result = -1;
			if (!baseValidator.Enabled)
			{
				e.IsValid = true;
			}
			else if (!string.IsNullOrEmpty(e.Value) && int.TryParse(e.Value, out result) && result >= 0 && result <= 999)
			{
				e.IsValid = true;
			}
		}
	}
}
