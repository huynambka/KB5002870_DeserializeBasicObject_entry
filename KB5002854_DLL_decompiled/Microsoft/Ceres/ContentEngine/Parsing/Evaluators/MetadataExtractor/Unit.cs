using System.Xml.Linq;

namespace Microsoft.Ceres.ContentEngine.Parsing.Evaluators.MetadataExtractor;

internal class Unit : TextMetadata
{
	public Unit()
		: base(EMetadataType.EUnit)
	{
	}

	public XElement GetUnitXml(string text, int index)
	{
		XElement xElement = new XElement("MetaDataItem");
		xElement.SetAttributeValue("num", index);
		xElement.Add(new XElement("type", "eUnit"));
		xElement.Add(new XElement("offset", base.Offset));
		xElement.Add(new XElement("length", base.Length));
		xElement.Add(new XElement("index", index));
		xElement.Add(new XElement("RefText", new XCData(TextContent.FilterString(text.Substring(base.Offset, base.Length)))));
		return xElement;
	}

	public override object Clone()
	{
		Unit unit = new Unit();
		unit.Offset = base.Offset;
		unit.Length = base.Length;
		unit.Index = base.Index;
		return unit;
	}
}
