using System;
using System.Linq;
using System.Xml.Linq;

namespace Microsoft.Office.Access.Services.UI;

internal class AppHomeFormXmlParser : FormXmlParser
{
	private const string TileSourceAttribute = "data-moa-tilesource";

	private const string SourceNounAttribute = "data-moa-sourcenoun";

	private const string TargetFormAttribute = "data-moa-targetform";

	internal AppHomeFormXmlParser(XElement root)
		: base(root)
	{
	}

	internal string GetDefaultView()
	{
		string firstTileSource = GetAttributeValue("data-moa-tilesource");
		if (!string.IsNullOrEmpty(firstTileSource))
		{
			XElement xElement = base.FormRoot.Descendants(GetElementXName("div")).FirstOrDefault((XElement node) => node.Attribute("data-moa-type") != null && "access.pivotelement".Equals(node.Attribute("data-moa-type").Value, StringComparison.OrdinalIgnoreCase) && firstTileSource.Equals(node.Attribute("data-moa-sourcenoun").Value, StringComparison.OrdinalIgnoreCase));
			if (xElement != null)
			{
				return xElement.Attribute("data-moa-targetform").Value;
			}
		}
		return null;
	}
}
