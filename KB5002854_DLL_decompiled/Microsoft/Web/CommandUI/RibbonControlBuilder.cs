using System;
using System.Collections;
using System.Web.UI;

namespace Microsoft.Web.CommandUI;

internal class RibbonControlBuilder : ControlBuilder
{
	public override Type GetChildControlType(string tagName, IDictionary attribs)
	{
		if (tagName == "RibbonPeripheralContent")
		{
			return typeof(RibbonPeripheralContent);
		}
		return null;
	}

	public override void AppendLiteralString(string s)
	{
	}
}
