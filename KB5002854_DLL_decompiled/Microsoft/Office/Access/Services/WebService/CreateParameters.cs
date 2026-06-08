using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class CreateParameters : ServiceParameters
{
	[DataMember]
	[XmlAttribute]
	public string ProtocolVersion { get; set; }

	[DataMember]
	public ParameterObjectList ParameterObjects { get; set; }

	public CreateParameters()
	{
	}

	internal CreateParameters(string protocolVersion, List<ParameterObject> objects)
	{
		ProtocolVersion = protocolVersion;
		ParameterObjects = new ParameterObjectList(objects);
	}
}
