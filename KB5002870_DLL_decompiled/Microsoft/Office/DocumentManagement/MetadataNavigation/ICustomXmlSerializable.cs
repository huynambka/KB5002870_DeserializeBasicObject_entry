using System.Xml;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

internal interface ICustomXmlSerializable
{
	bool IsSupportedType { get; }

	void PopulateFromXmlNode(XmlNode xmlNodeData);

	void WriteStorageXml(XmlWriter xmlWriter);
}
