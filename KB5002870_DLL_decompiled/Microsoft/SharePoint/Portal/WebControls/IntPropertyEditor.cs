using System.Globalization;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class IntPropertyEditor<WPType> : TextboxPropertyEditor<WPType, int> where WPType : WebPart
{
	private int minValue;

	private int maxValue;

	protected override string RawValue
	{
		get
		{
			return base.RawValue.Trim();
		}
		set
		{
			base.RawValue = value;
		}
	}

	protected override int Value
	{
		get
		{
			if (!int.TryParse(RawValue, NumberStyles.Any, CultureInfo.CurrentCulture, out var result))
			{
				if (result < minValue)
				{
					return minValue;
				}
				if (result > maxValue)
				{
					return maxValue;
				}
			}
			return result;
		}
		set
		{
			RawValue = value.ToString(CultureInfo.CurrentCulture);
		}
	}

	protected override bool ValueProvided => RawValue.Length != 0;

	public IntPropertyEditor(string controlId)
		: this((string)null, controlId, int.MinValue, int.MaxValue, required: false)
	{
	}

	public IntPropertyEditor(string controlId, bool required)
		: this((string)null, controlId, int.MinValue, int.MaxValue, required)
	{
	}

	public IntPropertyEditor(string controlId, int minValue, int maxValue)
		: this((string)null, controlId, minValue, maxValue, required: true)
	{
	}

	public IntPropertyEditor(string controlId, int minValue, int maxValue, bool required)
		: this((string)null, controlId, minValue, maxValue, required)
	{
	}

	public IntPropertyEditor(string propertyName, string controlId)
		: this(propertyName, controlId, int.MinValue, int.MaxValue, required: false)
	{
	}

	public IntPropertyEditor(string propertyName, string controlId, bool required)
		: this(propertyName, controlId, int.MinValue, int.MaxValue, required)
	{
	}

	public IntPropertyEditor(string propertyName, string controlId, int minValue, int maxValue)
		: this(propertyName, controlId, minValue, maxValue, required: true)
	{
	}

	public IntPropertyEditor(string propertyName, string controlId, int minValue, int maxValue, bool required)
		: base(controlId, 5, 0, required ? PropertyValidationType.CustomRequired : PropertyValidationType.Custom)
	{
		this.minValue = minValue;
		this.maxValue = maxValue;
		base.WebPartProperty = propertyName;
	}

	protected override string Validate()
	{
		if (!int.TryParse(RawValue, NumberStyles.Any, CultureInfo.CurrentCulture, out var result) || result < minValue || result > maxValue)
		{
			string text = ((maxValue == int.MaxValue) ? WCUtil.Text(false, LocStringId.Toolpane_GreaterThanOrEqualToValue, minValue) : WCUtil.Text(false, LocStringId.Toolpane_ValueRange, minValue, maxValue));
			return WCUtil.Text(false, base.ValueRequired ? LocStringId.Toolpane_InvalidRequiredIntegerValue : LocStringId.Toolpane_InvalidIntegerValue, text);
		}
		return null;
	}
}
