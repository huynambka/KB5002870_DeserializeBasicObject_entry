using System.Runtime.Serialization;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class ImportDataParameters : ServiceParameters
{
	[DataMember]
	[XmlAttribute]
	public string ProtocolVersion { get; set; }

	[DataMember]
	[XmlAttribute]
	public string Version { get; set; }

	[DataMember]
	[XmlAttribute]
	public int TargetObjectID { get; set; }

	public XmlNode Body { get; set; }

	[DataMember]
	private string BodyString
	{
		get
		{
			return XmlUtilities.GetStringFromXmlNode(Body);
		}
		set
		{
			Body = XmlUtilities.GetXmlNodeFromString(value);
		}
	}
}
