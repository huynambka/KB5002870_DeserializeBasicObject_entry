using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Design;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class AccessObjectList
{
	[DataMember]
	[XmlElement("AccessObject")]
	public List<AccessObject> AccessObjects { get; set; }

	public AccessObjectList()
	{
		AccessObjects = new List<AccessObject>();
	}

	public AccessObjectList(List<AccessObject> accessObjects)
	{
		AccessObjects = accessObjects;
	}
}
