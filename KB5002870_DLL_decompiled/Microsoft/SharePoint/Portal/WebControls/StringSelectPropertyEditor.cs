using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.Portal.WebControls;

internal abstract class StringSelectPropertyEditor<WPType> : SelectPropertyEditor<WPType, string> where WPType : WebPart
{
	protected override string Value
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

	protected StringSelectPropertyEditor(string controlId)
		: base(controlId)
	{
	}

	protected StringSelectPropertyEditor(string controlId, bool required)
		: base(controlId, required)
	{
	}
}
