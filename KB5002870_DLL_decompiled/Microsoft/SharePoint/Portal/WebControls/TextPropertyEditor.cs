using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class TextPropertyEditor<WPType> : TextboxPropertyEditor<WPType, string> where WPType : WebPart
{
	private bool trimValue = true;

	public bool Trimmed
	{
		get
		{
			return trimValue;
		}
		set
		{
			if (trimValue != value)
			{
				string value2 = Value;
				trimValue = value;
				string value3 = Value;
				if (!string.Equals(value2, value3, StringComparison.Ordinal))
				{
					OnValueChanged();
				}
			}
		}
	}

	protected override string Value
	{
		get
		{
			if (!Trimmed)
			{
				return RawValue;
			}
			return RawValue.Trim();
		}
		set
		{
			RawValue = value;
		}
	}

	public TextPropertyEditor(string controlId)
		: base(controlId)
	{
	}

	public TextPropertyEditor(string controlId, int numColumns)
		: base(controlId, numColumns)
	{
	}

	public TextPropertyEditor(string controlId, int numColumns, int maxLength)
		: base(controlId, numColumns, maxLength)
	{
	}

	public TextPropertyEditor(string controlId, int numColumns, PropertyValidationType validation)
		: base(controlId, numColumns, validation)
	{
	}

	public TextPropertyEditor(string controlId, PropertyValidationType validation)
		: base(controlId, validation)
	{
	}

	public TextPropertyEditor(string controlId, int numColumns, int maxLength, PropertyValidationType validation)
		: base(controlId, numColumns, maxLength, validation)
	{
	}

	public TextPropertyEditor(string propertyName, string controlId)
		: this(propertyName, controlId, 0, 0, PropertyValidationType.None)
	{
	}

	public TextPropertyEditor(string propertyName, string controlId, int numColumns)
		: this(propertyName, controlId, numColumns, 0, PropertyValidationType.None)
	{
	}

	public TextPropertyEditor(string propertyName, string controlId, int numColumns, int maxLength)
		: this(propertyName, controlId, numColumns, maxLength, PropertyValidationType.None)
	{
	}

	public TextPropertyEditor(string propertyName, string controlId, int numColumns, PropertyValidationType validation)
		: this(propertyName, controlId, numColumns, 0, validation)
	{
	}

	public TextPropertyEditor(string propertyName, string controlId, PropertyValidationType validation)
		: this(propertyName, controlId, 0, 0, validation)
	{
	}

	public TextPropertyEditor(string propertyName, string controlId, int numColumns, int maxLength, PropertyValidationType validation)
		: base(controlId, numColumns, maxLength, validation)
	{
		base.WebPartProperty = propertyName;
	}
}
