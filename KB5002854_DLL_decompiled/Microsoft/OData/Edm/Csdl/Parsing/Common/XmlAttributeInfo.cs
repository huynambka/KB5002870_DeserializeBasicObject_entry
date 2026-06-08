namespace Microsoft.OData.Edm.Csdl.Parsing.Common;

internal class XmlAttributeInfo
{
	internal static readonly XmlAttributeInfo Missing = new XmlAttributeInfo();

	private readonly string name;

	private readonly string attributeValue;

	private readonly CsdlLocation location;

	internal bool IsMissing => object.ReferenceEquals(Missing, this);

	internal bool IsUsed { get; set; }

	internal CsdlLocation Location => location;

	internal string Name => name;

	internal string Value => attributeValue;

	internal XmlAttributeInfo(string attrName, string attrValue, CsdlLocation attrLocation)
	{
		name = attrName;
		attributeValue = attrValue;
		location = attrLocation;
	}

	private XmlAttributeInfo()
	{
	}
}
