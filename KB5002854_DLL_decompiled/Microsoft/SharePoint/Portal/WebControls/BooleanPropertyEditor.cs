using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.Office.Server.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class BooleanPropertyEditor<WPType> : SimplePropertyEditor<WPType, bool, bool, CheckBox> where WPType : WebPart
{
	private string cbText;

	protected override bool RawValue
	{
		get
		{
			if (base.Host != null)
			{
				return base.EditControl.Checked;
			}
			return false;
		}
		set
		{
			if (base.EditControl.Checked != value)
			{
				base.EditControl.Checked = value;
				OnValueChanged();
			}
		}
	}

	protected override bool Value
	{
		get
		{
			return RawValue;
		}
		set
		{
			RawValue = value;
		}
	}

	public BooleanPropertyEditor(LocStringId textId)
		: this(textId, (string)null)
	{
	}

	public BooleanPropertyEditor(LocStringId textId, string controlId)
		: base(controlId)
	{
		cbText = WCUtil.Text(textId);
	}

	public BooleanPropertyEditor(LocStringId textId, string propertyName, string controlId)
		: this(textId, controlId)
	{
		base.WebPartProperty = propertyName;
	}

	public BooleanPropertyEditor(string text, string propertyName, string controlId)
		: base(controlId)
	{
		base.WebPartProperty = propertyName;
		cbText = text;
	}

	protected override CheckBox CreateEditControl()
	{
		CheckBox checkBox = new CheckBox();
		checkBox.CheckedChanged += delegate
		{
			OnValueChanged();
		};
		checkBox.Text = cbText;
		return checkBox;
	}
}
