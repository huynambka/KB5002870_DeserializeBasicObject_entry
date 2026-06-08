using System.Web.UI;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.Portal.WebControls;

internal abstract class StringPropertyEditor<WPType, LogicalValueType, ControlType> : SimplePropertyEditor<WPType, string, LogicalValueType, ControlType> where WPType : WebPart where ControlType : Control
{
	protected override bool ValueProvided => !string.IsNullOrEmpty(RawValue);

	protected StringPropertyEditor(string controlId)
		: base(controlId)
	{
	}

	protected StringPropertyEditor(string controlId, PropertyValidationType validation)
		: base(controlId, validation)
	{
	}
}
