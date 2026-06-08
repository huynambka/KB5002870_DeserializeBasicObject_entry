using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Administration;

[DataContract]
public struct PROPERTY
{
	[DataMember]
	public string Name;

	[DataMember]
	[XmlElement("DT", typeof(DateTime))]
	[XmlElement("I32", typeof(int))]
	[XmlElement("S", typeof(string))]
	public object Value;
}
