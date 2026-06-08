using System;
using System.Collections;
using System.Web.UI;

namespace Microsoft.Office.Server.Internal.Charting.UI.WebControls;

internal class ImageListControlBuilder : ControlBuilder
{
	public override Type GetChildControlType(string tagName, IDictionary attribs)
	{
		if (tagName.EndsWith("imagelistitem", StringComparison.OrdinalIgnoreCase))
		{
			return typeof(ImageListItem);
		}
		return base.GetChildControlType(tagName, attribs);
	}
}
