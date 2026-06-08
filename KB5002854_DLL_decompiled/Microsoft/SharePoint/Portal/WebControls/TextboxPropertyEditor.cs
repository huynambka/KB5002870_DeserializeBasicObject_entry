using System;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.Portal.WebControls;

internal abstract class TextboxPropertyEditor<WPType, LogicalValueType> : StringPropertyEditor<WPType, LogicalValueType, TextBox> where WPType : WebPart
{
	private int tbColumns;

	private int tbMaxLength;

	protected override string RawValue
	{
		get
		{
			if (base.Host != null)
			{
				return base.EditControl.Text;
			}
			return string.Empty;
		}
		set
		{
			string text = ((value != null) ? value : string.Empty);
			if (!string.Equals(text, base.EditControl.Text, StringComparison.Ordinal))
			{
				LogicalValueType value2 = Value;
				base.EditControl.Text = text;
				if (!object.Equals(value2, Value))
				{
					OnValueChanged();
				}
			}
		}
	}

	protected TextboxPropertyEditor(string controlId)
		: this(controlId, 0, 0, PropertyValidationType.None)
	{
	}

	protected TextboxPropertyEditor(string controlId, int numColumns)
		: this(controlId, numColumns, 0, PropertyValidationType.None)
	{
	}

	protected TextboxPropertyEditor(string controlId, int numColumns, int maxLength)
		: this(controlId, numColumns, maxLength, PropertyValidationType.None)
	{
	}

	protected TextboxPropertyEditor(string controlId, int numColumns, PropertyValidationType validation)
		: this(controlId, numColumns, 0, validation)
	{
	}

	protected TextboxPropertyEditor(string controlId, PropertyValidationType validation)
		: this(controlId, 0, 0, validation)
	{
	}

	protected TextboxPropertyEditor(string controlId, int numColumns, int maxLength, PropertyValidationType validation)
		: base(controlId, validation)
	{
		tbColumns = numColumns;
		tbMaxLength = maxLength;
	}

	protected override TextBox CreateEditControl()
	{
		TextBox textBox = new TextBox();
		textBox.MaxLength = tbMaxLength;
		textBox.CssClass = "UserInput";
		textBox.TextChanged += delegate
		{
			OnValueChanged();
		};
		if (tbColumns != 0)
		{
			textBox.Columns = tbColumns;
		}
		else
		{
			textBox.Style["width"] = "176px";
		}
		return textBox;
	}
}
