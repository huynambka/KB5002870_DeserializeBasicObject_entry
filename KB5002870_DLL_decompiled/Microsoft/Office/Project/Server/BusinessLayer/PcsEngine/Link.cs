using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class Link
{
	[DataMember]
	public Guid linkGuid { get; internal set; }

	[DataMember]
	public int linkType { get; internal set; }

	[DataMember]
	public Guid predGuid { get; internal set; }

	[DataMember]
	public Guid succGuid { get; internal set; }

	[DataMember]
	public int lag { get; internal set; }

	[DataMember]
	public int lagFormat { get; internal set; }
}
