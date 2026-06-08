using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class AspxHtmlControl : AspxControl
{
	private bool _dontMatchCssByElementName;

	internal bool DontMatchCssByElementName
	{
		get
		{
			return _dontMatchCssByElementName;
		}
		set
		{
			_dontMatchCssByElementName = value;
		}
	}

	internal AspxHtmlControl(AspxControl parentControl, string name, ConverterLogLocation logLocation)
		: base(parentControl, AspxControlType.Html, name, logLocation)
	{
	}

	internal bool ShouldRenderShortTag()
	{
		switch (base.Name)
		{
		case "hr":
		case "br":
		case "col":
		case "input":
			return true;
		default:
			return false;
		}
	}

	internal override AspxControl Clone(AspxControl parentControl, AspxDocument ownerDocument, Browser browser)
	{
		AspxHtmlControl aspxHtmlControl = new AspxHtmlControl(parentControl, base.Name, base.LogLocation);
		CopyControlStateTo(aspxHtmlControl, ownerDocument, browser);
		return aspxHtmlControl;
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
	}

	internal override void Deserialize(EnhancedBinaryReader reader, Solution solution, View view)
	{
		base.Deserialize(reader, solution, view);
	}
}
