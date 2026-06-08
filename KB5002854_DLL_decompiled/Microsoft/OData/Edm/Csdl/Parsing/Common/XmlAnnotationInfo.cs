namespace Microsoft.OData.Edm.Csdl.Parsing.Common;

internal class XmlAnnotationInfo
{
	internal string NamespaceName { get; private set; }

	internal string Name { get; private set; }

	internal CsdlLocation Location { get; private set; }

	internal string Value { get; private set; }

	internal bool IsAttribute { get; private set; }

	internal XmlAnnotationInfo(CsdlLocation location, string namespaceName, string name, string value, bool isAttribute)
	{
		Location = location;
		NamespaceName = namespaceName;
		Name = name;
		Value = value;
		IsAttribute = isAttribute;
	}
}
