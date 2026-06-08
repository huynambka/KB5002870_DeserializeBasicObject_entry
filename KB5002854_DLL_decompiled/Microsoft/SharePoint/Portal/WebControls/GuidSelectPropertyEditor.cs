using System;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.Portal.WebControls;

internal abstract class GuidSelectPropertyEditor<WPType> : SelectPropertyEditor<WPType, Guid> where WPType : WebPart
{
	protected override Guid Value
	{
		get
		{
			string rawValue = RawValue;
			if (!string.IsNullOrEmpty(rawValue))
			{
				return new Guid(rawValue);
			}
			return Guid.Empty;
		}
		set
		{
			RawValue = value.ToString("D");
		}
	}

	protected GuidSelectPropertyEditor(string controlId, bool required)
		: base(controlId, required)
	{
	}
}
