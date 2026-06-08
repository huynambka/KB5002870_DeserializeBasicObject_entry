using System;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.SoapServer;

[XmlType(TypeName = "FieldInformation")]
public class FieldInformation
{
	[XmlAttribute]
	public FieldType Type;

	[XmlAttribute]
	public string DisplayName;

	[XmlAttribute]
	public string InternalName;

	[XmlAttribute]
	public Guid Id;

	[XmlAttribute]
	public string Value;
}
