using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class ParameterObjectList
{
	[DataMember]
	[XmlElement("ParameterObject")]
	public List<ParameterObject> ParameterObjects { get; set; }

	public ParameterObjectList()
	{
	}

	public ParameterObjectList(List<ParameterObject> objects)
	{
		ParameterObjects = objects;
	}
}
