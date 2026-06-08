using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;

[DataContract]
public class CalendarDescription
{
	[DataMember]
	public string name { get; internal set; }

	[DataMember]
	public Guid guid { get; internal set; }

	[DataMember]
	public Guid baseCalGuid { get; internal set; }

	[DataMember]
	public ICollection<byte> calInfo { get; internal set; }

	[DataMember]
	public bool isStandard { get; internal set; }
}
