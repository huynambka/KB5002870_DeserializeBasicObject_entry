using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;
using Microsoft.Office.Access.Services.Database;

namespace Microsoft.Office.Access.Services.WebService;

[CLSCompliant(false)]
[DataContract]
public class CreateApplicationParameters : ServiceParameters
{
	[DataMember]
	[XmlAttribute]
	public string Name { get; set; }

	[DataMember]
	public CollationInfo Collation { get; set; }

	[DataMember]
	public ProtocolVersionList ProtocolVersionOptions { get; set; }

	[DataMember]
	public AppPropertiesList AppProperties { get; set; }
}
